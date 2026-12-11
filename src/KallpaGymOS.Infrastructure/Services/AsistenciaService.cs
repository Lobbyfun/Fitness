using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class AsistenciaService : IAsistenciaService
{
    private readonly KallpaGymDbContext _context;

    public AsistenciaService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task<AsistenciaResumenDiaDto> GetResumenDiaAsync(DateOnly fecha)
    {
        var inicio = fecha.ToDateTime(TimeOnly.MinValue);
        var fin = fecha.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var registros = await _context.Asistencias
            .AsNoTracking()
            .Include(a => a.Socio)
            .Include(a => a.Membresia!)
                .ThenInclude(m => m.Plan)
            .Where(a => a.FechaHoraIngreso >= inicio && a.FechaHoraIngreso < fin)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .Select(a => new AsistenciaDto
            {
                Id = a.Id,
                SocioId = a.SocioId,
                SocioNombre = a.Socio.Nombres + " " + a.Socio.Apellidos,
                SocioDni = a.Socio.Dni,
                SocioCodigoQr = a.Socio.CodigoQr,
                PlanNombre = a.Membresia != null ? a.Membresia.Plan.Nombre : null,
                FechaHoraIngreso = a.FechaHoraIngreso,
                FechaHoraSalida = a.FechaHoraSalida,
                AccesoPermitido = a.AccesoPermitido,
                MotivoRechazo = a.MotivoRechazo
            })
            .ToListAsync();

        return new AsistenciaResumenDiaDto
        {
            Fecha = fecha,
            IngresosPermitidos = registros.Count(r => r.AccesoPermitido),
            EnGimnasioAhora = registros.Count(r => r.AccesoPermitido && r.FechaHoraSalida is null),
            AccesosRechazados = registros.Count(r => !r.AccesoPermitido),
            Registros = registros
        };
    }

    public async Task<CheckInResultadoDto> RegistrarIngresoAsync(string dniOCodigoQr, string? usuarioEmail = null)
    {
        var codigo = dniOCodigoQr?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return new CheckInResultadoDto
            {
                NivelAlerta = "danger",
                Titulo = "CÓDIGO VACÍO",
                Mensaje = "Ingresa un DNI o escanea un código QR para validar el acceso."
            };
        }

        var codigoUpper = codigo.ToUpperInvariant().Replace("'", "-").Replace("/", "-").Replace("?", "-").Replace("¡", "-");
        var socio = await _context.Socios
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(s => s.Dni == codigoUpper || s.CodigoQr == codigoUpper);

        if (socio is null)
        {
            return new CheckInResultadoDto
            {
                NivelAlerta = "danger",
                Titulo = "SOCIO NO ENCONTRADO",
                Mensaje = $"No existe ningún socio registrado con DNI o QR \"{codigo}\"."
            };
        }

        var nombreCompleto = $"{socio.Nombres} {socio.Apellidos}";
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var inicioHoy = DateTime.Today;

        if (!socio.Activo)
        {
            await GuardarAsistenciaAsync(socio.Id, null, false, "Socio inactivo o bloqueado", usuarioEmail);
            return new CheckInResultadoDto
            {
                NivelAlerta = "danger",
                Titulo = "ACCESO DENEGADO",
                Mensaje = "La cuenta de este socio se encuentra inactiva o bloqueada.",
                SocioId = socio.Id,
                SocioNombre = nombreCompleto,
                SocioDni = socio.Dni,
                SocioFotoUrl = socio.FotoUrl
            };
        }

        var asistenciaAbierta = await _context.Asistencias
            .AsNoTracking()
            .Include(a => a.Membresia!)
                .ThenInclude(m => m.Plan)
            .Where(a => a.SocioId == socio.Id &&
                        a.AccesoPermitido &&
                        a.FechaHoraIngreso >= inicioHoy &&
                        a.FechaHoraSalida == null)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .FirstOrDefaultAsync();

        if (asistenciaAbierta is not null)
        {
            return new CheckInResultadoDto
            {
                NivelAlerta = "info",
                Titulo = "SOCIO YA ESTÁ DENTRO",
                Mensaje = $"Ingresó hoy a las {asistenciaAbierta.FechaHoraIngreso:HH:mm}. ¿Deseas registrar su salida?",
                SocioId = socio.Id,
                SocioNombre = nombreCompleto,
                SocioDni = socio.Dni,
                SocioFotoUrl = socio.FotoUrl,
                PlanNombre = asistenciaAbierta.Membresia?.Plan.Nombre,
                AsistenciaAbiertaId = asistenciaAbierta.Id
            };
        }

        var membresiaVigente = socio.Membresias
            .Where(m => m.Estado == EstadoMembresia.Activa && m.FechaInicio <= hoy && m.FechaFin >= hoy)
            .OrderByDescending(m => m.FechaFin)
            .FirstOrDefault();

        if (membresiaVigente is not null)
        {
            var diasRestantes = membresiaVigente.FechaFin.DayNumber - hoy.DayNumber;
            await GuardarAsistenciaAsync(socio.Id, membresiaVigente.Id, true, null, usuarioEmail);

            if (diasRestantes <= 5)
            {
                var textoVence = diasRestantes == 0
                    ? "¡Su membresía vence HOY!"
                    : $"Atención: su membresía vence en {diasRestantes} día(s) ({membresiaVigente.FechaFin:dd/MM/yyyy}).";

                return new CheckInResultadoDto
                {
                    NivelAlerta = "warning",
                    Titulo = "ACCESO PERMITIDO — POR VENCER",
                    Mensaje = textoVence,
                    SocioId = socio.Id,
                    SocioNombre = nombreCompleto,
                    SocioDni = socio.Dni,
                    SocioFotoUrl = socio.FotoUrl,
                    PlanNombre = membresiaVigente.Plan.Nombre,
                    FechaFinMembresia = membresiaVigente.FechaFin,
                    DiasRestantes = diasRestantes
                };
            }

            return new CheckInResultadoDto
            {
                NivelAlerta = "success",
                Titulo = "ACCESO PERMITIDO",
                Mensaje = $"¡Bienvenido! Membresía vigente hasta el {membresiaVigente.FechaFin:dd/MM/yyyy} ({diasRestantes} días restantes).",
                SocioId = socio.Id,
                SocioNombre = nombreCompleto,
                SocioDni = socio.Dni,
                SocioFotoUrl = socio.FotoUrl,
                PlanNombre = membresiaVigente.Plan.Nombre,
                FechaFinMembresia = membresiaVigente.FechaFin,
                DiasRestantes = diasRestantes
            };
        }

        var congelada = socio.Membresias
            .Where(m => m.Estado == EstadoMembresia.Congelada)
            .OrderByDescending(m => m.FechaFin)
            .FirstOrDefault();

        var futura = socio.Membresias
            .Where(m => m.Estado == EstadoMembresia.Activa && m.FechaInicio > hoy)
            .OrderBy(m => m.FechaInicio)
            .FirstOrDefault();

        var ultimaVencida = socio.Membresias
            .Where(m => m.Estado != EstadoMembresia.Cancelada)
            .OrderByDescending(m => m.FechaFin)
            .FirstOrDefault();

        string motivo;
        int? membresiaRefId = null;

        if (congelada is not null)
        {
            motivo = $"Membresía congelada ({congelada.Plan.Nombre}) desde {congelada.FechaCongelacion?.ToString("dd/MM/yyyy") ?? "fecha previa"}.";
            membresiaRefId = congelada.Id;
        }
        else if (futura is not null)
        {
            motivo = $"Su plan ({futura.Plan.Nombre}) inicia recién el {futura.FechaInicio:dd/MM/yyyy}.";
            membresiaRefId = futura.Id;
        }
        else if (ultimaVencida is not null)
        {
            motivo = $"Membresía vencida el {ultimaVencida.FechaFin:dd/MM/yyyy} ({ultimaVencida.Plan.Nombre}).";
            membresiaRefId = ultimaVencida.Id;
        }
        else
        {
            motivo = "El socio no tiene ninguna membresía registrada.";
        }

        await GuardarAsistenciaAsync(socio.Id, membresiaRefId, false, motivo, usuarioEmail);

        return new CheckInResultadoDto
        {
            NivelAlerta = "danger",
            Titulo = "ACCESO DENEGADO",
            Mensaje = motivo,
            SocioId = socio.Id,
            SocioNombre = nombreCompleto,
            SocioDni = socio.Dni,
            SocioFotoUrl = socio.FotoUrl,
            PlanNombre = ultimaVencida?.Plan.Nombre ?? congelada?.Plan.Nombre ?? futura?.Plan.Nombre,
            FechaFinMembresia = ultimaVencida?.FechaFin
        };
    }

    public async Task<bool> RegistrarSalidaAsync(int asistenciaId)
    {
        var asistencia = await _context.Asistencias.FindAsync(asistenciaId);
        if (asistencia is null || !asistencia.AccesoPermitido || asistencia.FechaHoraSalida is not null)
            return false;

        asistencia.FechaHoraSalida = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task GuardarAsistenciaAsync(
        int socioId,
        int? membresiaId,
        bool permitido,
        string? motivoRechazo,
        string? usuarioEmail)
    {
        _context.Asistencias.Add(new Asistencia
        {
            SocioId = socioId,
            MembresiaId = membresiaId,
            FechaHoraIngreso = DateTime.Now,
            AccesoPermitido = permitido,
            MotivoRechazo = motivoRechazo,
            RegistradoPor = usuarioEmail
        });

        await _context.SaveChangesAsync();
    }
}

