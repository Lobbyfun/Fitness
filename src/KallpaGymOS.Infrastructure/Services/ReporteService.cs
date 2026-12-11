using System.Globalization;
using System.Text;
using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class ReporteService : IReporteService
{
    private readonly KallpaGymDbContext _context;

    public ReporteService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task<ReporteCajaDto> GetReporteCajaAsync(DateOnly desde, DateOnly hasta)
    {
        if (hasta < desde) (desde, hasta) = (hasta, desde);

        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Membresia)
                .ThenInclude(m => m.Socio)
            .Include(p => p.Membresia)
                .ThenInclude(m => m.Plan)
            .Where(p => p.FechaPago >= inicio && p.FechaPago < fin)
            .OrderByDescending(p => p.FechaPago)
            .Select(p => new PagoDetalleReporteDto
            {
                PagoId = p.Id,
                MembresiaId = p.MembresiaId,
                FechaPago = p.FechaPago,
                SocioNombre = p.Membresia.Socio.Nombres + " " + p.Membresia.Socio.Apellidos,
                SocioDni = p.Membresia.Socio.Dni,
                PlanNombre = p.Membresia.Plan.Nombre,
                MetodoPago = p.MetodoPago,
                ReferenciaOperacion = p.ReferenciaOperacion,
                RegistradoPor = p.RegistradoPor,
                Monto = p.Monto
            })
            .ToListAsync();

        var desglose = Enum.GetValues<MetodoPago>()
            .Select(metodo => new ResumenMetodoPagoDto
            {
                Metodo = metodo,
                Cantidad = pagos.Count(p => p.MetodoPago == metodo),
                Total = pagos.Where(p => p.MetodoPago == metodo).Sum(p => p.Monto)
            })
            .ToList();

        var asistenciasPermitidas = await _context.Asistencias.CountAsync(a =>
            a.AccesoPermitido && a.FechaHoraIngreso >= inicio && a.FechaHoraIngreso < fin);

        var asistenciasRechazadas = await _context.Asistencias.CountAsync(a =>
            !a.AccesoPermitido && a.FechaHoraIngreso >= inicio && a.FechaHoraIngreso < fin);

        var sociosNuevos = await _context.Socios.CountAsync(s =>
            s.FechaRegistro >= inicio && s.FechaRegistro < fin);

        return new ReporteCajaDto
        {
            Desde = desde,
            Hasta = hasta,
            TotalRecaudado = pagos.Sum(p => p.Monto),
            CantidadPagos = pagos.Count,
            AsistenciasPermitidas = asistenciasPermitidas,
            AsistenciasRechazadas = asistenciasRechazadas,
            SociosNuevos = sociosNuevos,
            DesgloseMetodos = desglose,
            Pagos = pagos
        };
    }

    public async Task<byte[]> ExportarPagosCsvAsync(DateOnly desde, DateOnly hasta)
    {
        var reporte = await GetReporteCajaAsync(desde, hasta);
        var sb = new StringBuilder();

        sb.AppendLine("ID Pago,ID Membresia,Fecha y Hora,DNI,Socio,Plan,Metodo Pago,Referencia,Cajero,Monto (S/)");
        foreach (var p in reporte.Pagos)
        {
            sb.AppendLine(string.Join(",",
                p.PagoId,
                p.MembresiaId,
                EscaparCsv(p.FechaPago.ToString("dd/MM/yyyy HH:mm")),
                EscaparCsv(p.SocioDni),
                EscaparCsv(p.SocioNombre),
                EscaparCsv(p.PlanNombre),
                EscaparCsv(p.MetodoPago.ToString()),
                EscaparCsv(p.ReferenciaOperacion ?? ""),
                EscaparCsv(p.RegistradoPor ?? "—"),
                p.Monto.ToString("F2", CultureInfo.InvariantCulture)
            ));
        }

        return ConstruirCsvConBom(sb.ToString());
    }

    public async Task<byte[]> ExportarAsistenciasCsvAsync(DateOnly desde, DateOnly hasta)
    {
        if (hasta < desde) (desde, hasta) = (hasta, desde);

        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var registros = await _context.Asistencias
            .AsNoTracking()
            .Include(a => a.Socio)
            .Include(a => a.Membresia!)
                .ThenInclude(m => m.Plan)
            .Where(a => a.FechaHoraIngreso >= inicio && a.FechaHoraIngreso < fin)
            .OrderByDescending(a => a.FechaHoraIngreso)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("ID,Fecha Ingreso,Hora Ingreso,Hora Salida,DNI,Socio,Plan,Resultado,Motivo Rechazo,Registrado Por");

        foreach (var a in registros)
        {
            sb.AppendLine(string.Join(",",
                a.Id,
                a.FechaHoraIngreso.ToString("dd/MM/yyyy"),
                a.FechaHoraIngreso.ToString("HH:mm:ss"),
                a.FechaHoraSalida?.ToString("HH:mm:ss") ?? "",
                EscaparCsv(a.Socio.Dni),
                EscaparCsv($"{a.Socio.Nombres} {a.Socio.Apellidos}"),
                EscaparCsv(a.Membresia?.Plan.Nombre ?? "Sin plan"),
                a.AccesoPermitido ? "Permitido" : "Rechazado",
                EscaparCsv(a.MotivoRechazo ?? ""),
                EscaparCsv(a.RegistradoPor ?? "—")
            ));
        }

        return ConstruirCsvConBom(sb.ToString());
    }

    private static string EscaparCsv(string valor) => $"\"{valor.Replace("\"", "\"\"")}\"";

    private static byte[] ConstruirCsvConBom(string contenido)
    {
        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(contenido);
        var resultado = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, resultado, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, resultado, preamble.Length, body.Length);
        return resultado;
    }
}
