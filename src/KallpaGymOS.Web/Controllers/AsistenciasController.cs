using System.Text.Json;
using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class AsistenciasController : Controller
{
    private readonly IAsistenciaService _asistenciaService;

    public AsistenciasController(IAsistenciaService asistenciaService)
    {
        _asistenciaService = asistenciaService;
    }

    public async Task<IActionResult> Index(DateOnly? fecha)
    {
        var fechaConsulta = fecha ?? DateOnly.FromDateTime(DateTime.Today);
        var resumen = await _asistenciaService.GetResumenDiaAsync(fechaConsulta);

        if (TempData["CheckInJson"] is string json)
        {
            ViewBag.ResultadoCheckIn = JsonSerializer.Deserialize<CheckInResultadoDto>(json);
        }

        return View(resumen);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarIngreso(string codigo)
    {
        var usuario = User.Identity?.Name ?? "Sistema";
        var resultado = await _asistenciaService.RegistrarIngresoAsync(codigo, usuario);
        TempData["CheckInJson"] = JsonSerializer.Serialize(resultado);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarSalida(int id, DateOnly? fecha)
    {
        var ok = await _asistenciaService.RegistrarSalidaAsync(id);
        if (ok)
            TempData["Success"] = "Salida (Check-out) registrada correctamente.";
        else
            TempData["Error"] = "No se pudo registrar la salida.";

        return RedirectToAction(nameof(Index), new { fecha = fecha?.ToString("yyyy-MM-dd") });
    }
}
