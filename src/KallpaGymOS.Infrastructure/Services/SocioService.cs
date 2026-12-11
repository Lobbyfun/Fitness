using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class SocioService : ISocioService
{
    private readonly KallpaGymDbContext _context;

    public SocioService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task<List<SocioDto>> GetAllAsync(string? busqueda = null)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var query = _context.Socios.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var term = busqueda.Trim();
            query = query.Where(s =>
                s.Dni.Contains(term) ||
                s.Nombres.Contains(term) ||
                s.Apellidos.Contains(term) ||
                s.CodigoQr.Contains(term));
        }

        return await query
            .OrderByDescending(s => s.Activo)
            .ThenByDescending(s => s.FechaRegistro)
            .Select(s => new SocioDto
            {
                Id = s.Id,
                Dni = s.Dni,
                Nombres = s.Nombres,
                Apellidos = s.Apellidos,
                Telefono = s.Telefono,
                Email = s.Email,
                FechaNacimiento = s.FechaNacimiento,
                FotoUrl = s.FotoUrl,
                CodigoQr = s.CodigoQr,
                Activo = s.Activo,
                FechaRegistro = s.FechaRegistro,
                TieneMembresiaVigente = s.Membresias.Any(m =>
                    m.Estado == EstadoMembresia.Activa && m.FechaFin >= hoy)
            })
            .ToListAsync();
    }

    public async Task<SocioFormDto?> GetForEditAsync(int id)
    {
        var socio = await _context.Socios.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (socio is null) return null;

        return new SocioFormDto
        {
            Id = socio.Id,
            Dni = socio.Dni,
            Nombres = socio.Nombres,
            Apellidos = socio.Apellidos,
            Telefono = socio.Telefono,
            Email = socio.Email,
            FechaNacimiento = socio.FechaNacimiento,
            FotoUrl = socio.FotoUrl,
            Activo = socio.Activo
        };
    }

    public async Task<SocioDto?> GetByIdAsync(int id)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Socios
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SocioDto
            {
                Id = s.Id,
                Dni = s.Dni,
                Nombres = s.Nombres,
                Apellidos = s.Apellidos,
                Telefono = s.Telefono,
                Email = s.Email,
                FechaNacimiento = s.FechaNacimiento,
                FotoUrl = s.FotoUrl,
                CodigoQr = s.CodigoQr,
                Activo = s.Activo,
                FechaRegistro = s.FechaRegistro,
                TieneMembresiaVigente = s.Membresias.Any(m =>
                    m.Estado == EstadoMembresia.Activa && m.FechaFin >= hoy)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SocioPerfilDto?> GetPerfilDetalleAsync(int id)
    {
        var socio = await _context.Socios
            .AsNoTracking()
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Pagos)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (socio is null) return null;

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        var membresiasDto = socio.Membresias
            .OrderByDescending(m => m.FechaFin)
            .ThenByDescending(m => m.Id)
            .Select(m =>
            {
                var pagoPrincipal = m.Pagos.OrderByDescending(p => p.FechaPago).FirstOrDefault();
                var estadoEfectivo = (m.Estado == EstadoMembresia.Activa && m.FechaFin < hoy)
                    ? EstadoMembresia.Vencida
                    : m.Estado;

                return new MembresiaDto
                {
                    Id = m.Id,
                    SocioId = socio.Id,
                    SocioNombre = $"{socio.Nombres} {socio.Apellidos}",
                    SocioDni = socio.Dni,
                    SocioTelefono = socio.Telefono,
                    SocioCodigoQr = socio.CodigoQr,
                    PlanId = m.PlanId,
                    PlanNombre = m.Plan.Nombre,
                    DuracionDias = m.Plan.DuracionDias,
                    FechaInicio = m.FechaInicio,
                    FechaFin = m.FechaFin,
                    EstadoOriginal = m.Estado,
                    EstadoEfectivo = estadoEfectivo,
                    FechaCongelacion = m.FechaCongelacion,
                    DiasCongeladosAcumulados = m.DiasCongeladosAcumulados,
                    DiasRestantes = m.FechaFin.DayNumber - hoy.DayNumber,
                    Observaciones = m.Observaciones,
                    RegistradoPor = m.RegistradoPor,
                    MontoPagado = m.Pagos.Sum(p => p.Monto),
                    MetodoPago = pagoPrincipal?.MetodoPago,
                    ReferenciaOperacion = pagoPrincipal?.ReferenciaOperacion,
                    FechaPago = pagoPrincipal?.FechaPago
                };
            })
            .ToList();

        var membresiaActual = membresiasDto
            .FirstOrDefault(m => m.EstadoEfectivo == EstadoMembresia.Activa && m.FechaInicio <= hoy && m.FechaFin >= hoy)
            ?? membresiasDto.FirstOrDefault(m => m.EstadoEfectivo == EstadoMembresia.Activa || m.EstadoEfectivo == EstadoMembresia.Congelada);

        var historialPagos = socio.Membresias
            .SelectMany(m => m.Pagos.Select(p => new PagoSocioDto
            {
                PagoId = p.Id,
                MembresiaId = m.Id,
                PlanNombre = m.Plan.Nombre,
                Monto = p.Monto,
                MetodoPago = p.MetodoPago,
                ReferenciaOperacion = p.ReferenciaOperacion,
                FechaPago = p.FechaPago
            }))
            .OrderByDescending(p => p.FechaPago)
            .ToList();

        var fechasPermitidas = await _context.Asistencias
            .AsNoTracking()
            .Where(a => a.SocioId == id && a.AccesoPermitido)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .Select(a => a.FechaHoraIngreso)
            .ToListAsync();

        var historialAsistencias = await _context.Asistencias
            .AsNoTracking()
            .Include(a => a.Membresia!)
                .ThenInclude(m => m.Plan)
            .Where(a => a.SocioId == id)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .Take(30)
            .Select(a => new AsistenciaDto
            {
                Id = a.Id,
                SocioId = a.SocioId,
                SocioNombre = $"{socio.Nombres} {socio.Apellidos}",
                SocioDni = socio.Dni,
                SocioCodigoQr = socio.CodigoQr,
                PlanNombre = a.Membresia != null ? a.Membresia.Plan.Nombre : "Sin plan",
                FechaHoraIngreso = a.FechaHoraIngreso,
                FechaHoraSalida = a.FechaHoraSalida,
                AccesoPermitido = a.AccesoPermitido,
                MotivoRechazo = a.MotivoRechazo
            })
            .ToListAsync();

        var socioDto = new SocioDto
        {
            Id = socio.Id,
            Dni = socio.Dni,
            Nombres = socio.Nombres,
            Apellidos = socio.Apellidos,
            Telefono = socio.Telefono,
            Email = socio.Email,
            FechaNacimiento = socio.FechaNacimiento,
            FotoUrl = socio.FotoUrl,
            CodigoQr = socio.CodigoQr,
            Activo = socio.Activo,
            FechaRegistro = socio.FechaRegistro,
            TieneMembresiaVigente = membresiasDto.Any(m => m.EstadoEfectivo == EstadoMembresia.Activa && m.FechaFin >= hoy)
        };

        return new SocioPerfilDto
        {
            Socio = socioDto,
            MembresiaActual = membresiaActual,
            TotalGastado = historialPagos.Sum(p => p.Monto),
            TotalPagos = historialPagos.Count,
            TotalAsistencias = fechasPermitidas.Count,
            AsistenciasMesActual = fechasPermitidas.Count(f => f >= inicioMes),
            RachaDiasConsecutivos = CalcularRachaDias(fechasPermitidas, hoy),
            UltimaAsistencia = fechasPermitidas.FirstOrDefault() == default ? null : fechasPermitidas.First(),
            HistorialMembresias = membresiasDto,
            HistorialPagos = historialPagos,
            HistorialAsistencias = historialAsistencias
        };
    }

    public async Task<(bool Ok, string? Error)> CreateAsync(SocioFormDto dto)
    {
        var dniLimpio = dto.Dni.Trim().ToUpperInvariant();
        var existeDni = await _context.Socios.AnyAsync(s => s.Dni == dniLimpio);
        if (existeDni)
            return (false, $"Ya existe un socio registrado con el DNI {dniLimpio}.");

        var socio = new Socio
        {
            Dni = dniLimpio,
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Telefono = dto.Telefono?.Trim(),
            Email = dto.Email?.Trim(),
            FechaNacimiento = dto.FechaNacimiento,
            FotoUrl = dto.FotoUrl,
            CodigoQr = $"KLP-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            Activo = dto.Activo,
            FechaRegistro = DateTime.Now
        };

        _context.Socios.Add(socio);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(SocioFormDto dto)
    {
        var socio = await _context.Socios.FindAsync(dto.Id);
        if (socio is null) return (false, "El socio no existe.");

        var dniLimpio = dto.Dni.Trim().ToUpperInvariant();
        var dniEnUso = await _context.Socios.AnyAsync(s => s.Dni == dniLimpio && s.Id != dto.Id);
        if (dniEnUso)
            return (false, $"El DNI {dniLimpio} ya pertenece a otro socio.");

        socio.Dni = dniLimpio;
        socio.Nombres = dto.Nombres.Trim();
        socio.Apellidos = dto.Apellidos.Trim();
        socio.Telefono = dto.Telefono?.Trim();
        socio.Email = dto.Email?.Trim();
        socio.FechaNacimiento = dto.FechaNacimiento;
        socio.FotoUrl = dto.FotoUrl;
        socio.Activo = dto.Activo;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> ToggleActivoAsync(int id)
    {
        var socio = await _context.Socios.FindAsync(id);
        if (socio is null) return false;

        socio.Activo = !socio.Activo;
        await _context.SaveChangesAsync();
        return true;
    }

    private static int CalcularRachaDias(List<DateTime> fechasPermitidas, DateOnly hoy)
    {
        if (fechasPermitidas.Count == 0) return 0;

        var diasUnicos = fechasPermitidas
            .Select(DateOnly.FromDateTime)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        if (diasUnicos[0] < hoy.AddDays(-1)) return 0;

        var racha = 1;
        for (var i = 1; i < diasUnicos.Count; i++)
        {
            if (diasUnicos[i] == diasUnicos[i - 1].AddDays(-1))
                racha++;
            else
                break;
        }

        return racha;
    }
}
