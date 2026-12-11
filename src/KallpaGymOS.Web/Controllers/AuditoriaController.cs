using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize(Roles = IdentitySeeder.RolAdmin)]
public class AuditoriaController : Controller
{
    private readonly IAuditoriaService _auditoria;

    public AuditoriaController(IAuditoriaService auditoria)
    {
        _auditoria = auditoria;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewData["Filtro"] = q;
        var logs = await _auditoria.GetRecientesAsync(q);
        return View(logs);
    }
}
