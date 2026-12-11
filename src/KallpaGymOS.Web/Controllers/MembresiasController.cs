using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class MembresiasController : Controller
{
    private readonly IMembresiaService _membresiaService;
    private readonly ISocioService _socioService;
    private readonly IPlanService _planService;

    public MembresiasController(
        IMembresiaService membresiaService,
        ISocioService socioService,
        IPlanService planService)
    {
        _membresiaService = membresiaService;
        _socioService = socioService;
        _planService = planService;
    }

    public async Task<IActionResult> Index(string? estado, string? q)
    {
        var membresias = await _membresiaService.GetAllAsync(estado, q);
        ViewData["EstadoFiltro"] = estado ?? "todas";
        ViewData["Busqueda"] = q;
        ViewData["IngresosMes"] = await _membresiaService.GetIngresosMesActualAsync();
        return View(membresias);
    }

    public async Task<IActionResult> Create(int? socioId)
    {
        await CargarCombosAsync();
        return View(new MembresiaCreateDto
        {
            SocioId = socioId ?? 0,
            FechaInicio = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MembresiaCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync();
            return View(dto);
        }

        var usuario = User.Identity?.Name ?? "Sistema";
        var esAdmin = User.IsInRole(IdentitySeeder.RolAdmin);

        var (ok, error, membresiaId) = await _membresiaService.CreateConPagoAsync(dto, usuario, esAdmin);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await CargarCombosAsync();
            return View(dto);
        }

        TempData["Success"] = "Membresía y pago registrados correctamente.";
        return RedirectToAction(nameof(Comprobante), new { id = membresiaId });
    }

    public async Task<IActionResult> Comprobante(int id)
    {
        var membresia = await _membresiaService.GetByIdAsync(id);
        if (membresia is null) return NotFound();

        return View(membresia);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, EstadoMembresia estado)
    {
        var usuario = User.Identity?.Name ?? "Sistema";
        var esAdmin = User.IsInRole(IdentitySeeder.RolAdmin);

        var (ok, mensaje) = await _membresiaService.CambiarEstadoAsync(id, estado, usuario, esAdmin);
        if (!ok)
            TempData["Error"] = mensaje;
        else
            TempData["Success"] = mensaje ?? $"Estado de la membresía actualizado a {estado}.";

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync()
    {
        var socios = await _socioService.GetAllAsync();
        var planes = await _planService.GetAllAsync();

        ViewBag.Socios = socios.Where(s => s.Activo).ToList();
        ViewBag.Planes = planes.Where(p => p.Activo).ToList();
    }
}
