using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class SuscripcionController : Controller
{
    private readonly IConfiguracionService _configService;

    public SuscripcionController(IConfiguracionService configService)
    {
        _configService = configService;
    }

    public async Task<IActionResult> Index()
    {
        var config = await _configService.GetAsync();
        return View(config);
    }

    [HttpPost]
    [Authorize(Roles = IdentitySeeder.RolAdmin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivarPlan(TipoSuscripcion plan, int dias = 30)
    {
        await _configService.CambiarSuscripcionAsync(plan, dias, User.Identity?.Name ?? "Admin");
        TempData["Success"] = $"Licencia actualizada al plan {plan} por {dias} días.";
        return RedirectToAction(nameof(Index));
    }
}
