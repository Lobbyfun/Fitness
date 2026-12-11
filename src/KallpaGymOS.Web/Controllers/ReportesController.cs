using KallpaGymOS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class ReportesController : Controller
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    public async Task<IActionResult> Index(DateOnly? desde, DateOnly? hasta)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var fDesde = desde ?? hoy;
        var fHasta = hasta ?? hoy;

        var reporte = await _reporteService.GetReporteCajaAsync(fDesde, fHasta);
        return View(reporte);
    }

    public async Task<IActionResult> ExportarPagos(DateOnly desde, DateOnly hasta)
    {
        var bytes = await _reporteService.ExportarPagosCsvAsync(desde, hasta);
        var archivo = $"KallpaGym_Pagos_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv";
        return File(bytes, "text/csv; charset=utf-8", archivo);
    }

    public async Task<IActionResult> ExportarAsistencias(DateOnly desde, DateOnly hasta)
    {
        var bytes = await _reporteService.ExportarAsistenciasCsvAsync(desde, hasta);
        var archivo = $"KallpaGym_Asistencias_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv";
        return File(bytes, "text/csv; charset=utf-8", archivo);
    }
}
