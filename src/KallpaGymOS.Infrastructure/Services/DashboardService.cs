using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly KallpaGymDbContext _context;

    public DashboardService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetResumenAsync()
    {
        var hoyDate = DateOnly.FromDateTime(DateTime.Today);
        var inicioHoy = DateTime.Today;
        var finHoy = inicioHoy.AddDays(1);
        var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var hace6Dias = inicioHoy.AddDays(-6);
        var hace5Meses = inicioMes.AddMonths(-5);
        var limiteVencimiento = hoyDate.AddDays(7);

        var sociosActivos = await _context.Socios.CountAsync(s => s.Activo);

        var membresiasVigentes = await _context.Membresias.CountAsync(m =>
            m.Estado == EstadoMembresia.Activa && m.FechaInicio <= hoyDate && m.FechaFin >= hoyDate);

        var porVencer5Dias = await _context.Membresias.CountAsync(m =>
            m.Estado == EstadoMembresia.Activa && m.FechaFin >= hoyDate && m.FechaFin <= hoyDate.AddDays(5));

        var asistenciasHoy = await _context.Asistencias.CountAsync(a =>
            a.AccesoPermitido && a.FechaHoraIngreso >= inicioHoy && a.FechaHoraIngreso < finHoy);

        var enGimnasioAhora = await _context.Asistencias.CountAsync(a =>
            a.AccesoPermitido && a.FechaHoraIngreso >= inicioHoy && a.FechaHoraIngreso < finHoy && a.FechaHoraSalida == null);

        var ingresosHoy = await _context.Pagos
            .Where(p => p.FechaPago >= inicioHoy && p.FechaPago < finHoy)
            .SumAsync(p => (decimal?)p.Monto) ?? 0m;

        var ingresosMes = await _context.Pagos
            .Where(p => p.FechaPago >= inicioMes)
            .SumAsync(p => (decimal?)p.Monto) ?? 0m;

        var fechasAsistencias = await _context.Asistencias
            .AsNoTracking()
            .Where(a => a.AccesoPermitido && a.FechaHoraIngreso >= hace6Dias && a.FechaHoraIngreso < finHoy)
            .Select(a => a.FechaHoraIngreso)
            .ToListAsync();

        var serieAsistencias = Enumerable.Range(0, 7)
            .Select(offset => inicioHoy.AddDays(-6 + offset))
            .Select(dia => new SerieConteoDto
            {
                Etiqueta = dia.ToString("dd/MM"),
                Valor = fechasAsistencias.Count(f => f.Date == dia.Date)
            })
            .ToList();

        var pagosMes = await _context.Pagos
            .AsNoTracking()
            .Where(p => p.FechaPago >= inicioMes)
            .Select(p => new { p.MetodoPago, p.Monto })
            .ToListAsync();

        var serieMetodos = pagosMes
            .GroupBy(p => p.MetodoPago)
            .Select(g => new SerieMontoDto
            {
                Etiqueta = g.Key.ToString(),
                Monto = g.Sum(x => x.Monto)
            })
            .OrderByDescending(x => x.Monto)
            .ToList();

        var pagos6Meses = await _context.Pagos
            .AsNoTracking()
            .Where(p => p.FechaPago >= hace5Meses)
            .Select(p => new { p.FechaPago.Year, p.FechaPago.Month, p.Monto })
            .ToListAsync();

        string[] nombresMes = { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        var serie6Meses = Enumerable.Range(0, 6)
            .Select(i => hace5Meses.AddMonths(i))
            .Select(mes => new SerieMontoDto
            {
                Etiqueta = $"{nombresMes[mes.Month - 1]} {mes.Year % 100:D2}",
                Monto = pagos6Meses
                    .Where(p => p.Year == mes.Year && p.Month == mes.Month)
                    .Sum(p => p.Monto)
            })
            .ToList();

        var proximos = await _context.Membresias
            .AsNoTracking()
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .Where(m => m.Estado == EstadoMembresia.Activa && m.FechaFin >= hoyDate && m.FechaFin <= limiteVencimiento)
            .OrderBy(m => m.FechaFin)
            .Take(8)
            .ToListAsync();

        var proximosDto = proximos.Select(m => new MembresiaDto
        {
            Id = m.Id,
            SocioId = m.SocioId,
            SocioNombre = $"{m.Socio.Nombres} {m.Socio.Apellidos}",
            SocioDni = m.Socio.Dni,
            SocioTelefono = m.Socio.Telefono,
            PlanNombre = m.Plan.Nombre,
            FechaFin = m.FechaFin,
            DiasRestantes = m.FechaFin.DayNumber - hoyDate.DayNumber,
            EstadoEfectivo = EstadoMembresia.Activa
        }).ToList();

        var ultimas = await _context.Asistencias
            .AsNoTracking()
            .Include(a => a.Socio)
            .Include(a => a.Membresia!)
                .ThenInclude(m => m.Plan)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .Take(6)
            .Select(a => new AsistenciaDto
            {
                Id = a.Id,
                SocioId = a.SocioId,
                SocioNombre = a.Socio.Nombres + " " + a.Socio.Apellidos,
                SocioDni = a.Socio.Dni,
                PlanNombre = a.Membresia != null ? a.Membresia.Plan.Nombre : "Sin plan",
                FechaHoraIngreso = a.FechaHoraIngreso,
                AccesoPermitido = a.AccesoPermitido,
                MotivoRechazo = a.MotivoRechazo
            })
            .ToListAsync();

        return new DashboardDto
        {
            SociosActivos = sociosActivos,
            MembresiasVigentes = membresiasVigentes,
            PorVencerProximos5Dias = porVencer5Dias,
            EnGimnasioAhora = enGimnasioAhora,
            AsistenciasHoy = asistenciasHoy,
            IngresosHoy = ingresosHoy,
            IngresosMesActual = ingresosMes,
            AsistenciasUltimos7Dias = serieAsistencias,
            IngresosPorMetodoMes = serieMetodos,
            IngresosUltimos6Meses = serie6Meses,
            ProximosVencimientos = proximosDto,
            UltimasAsistencias = ultimas
        };
    }
}
