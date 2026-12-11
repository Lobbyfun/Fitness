using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize(Roles = IdentitySeeder.RolAdmin)]
public class PlanesController : Controller
{
    private readonly IPlanService _planService;

    public PlanesController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var planes = await _planService.GetAllAsync();
        return View(planes);
    }

    public IActionResult Create()
    {
        return View(new PlanFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PlanFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        await _planService.CreateAsync(dto);
        TempData["Success"] = $"Plan \"{dto.Nombre}\" creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _planService.GetByIdAsync(id);
        if (plan is null) return NotFound();

        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PlanFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var actualizado = await _planService.UpdateAsync(dto);
        if (!actualizado) return NotFound();

        TempData["Success"] = $"Plan \"{dto.Nombre}\" actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        await _planService.ToggleActivoAsync(id);
        TempData["Success"] = "Estado del plan actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
