using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Infrastructure.Persistence;
using KallpaGymOS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize(Roles = IdentitySeeder.RolAdmin)]
public class ConfiguracionController : Controller
{
    private readonly IConfiguracionService _configService;
    private readonly ImagenStorageService _imagenes;

    public ConfiguracionController(IConfiguracionService configService, ImagenStorageService imagenes)
    {
        _configService = configService;
        _imagenes = imagenes;
    }

    public async Task<IActionResult> Index()
    {
        var dto = await _configService.GetAsync();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ConfiguracionDto dto, IFormFile? logoArchivo, bool quitarLogo = false)
    {
        if (!ModelState.IsValid) return View(dto);

        if (quitarLogo)
        {
            _imagenes.EliminarSiExiste(dto.LogoUrl);
            dto.LogoUrl = null;
        }
        else if (logoArchivo is not null && logoArchivo.Length > 0)
        {
            var (ok, url, error) = await _imagenes.GuardarAsync(logoArchivo, "branding");
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(dto);
            }

            _imagenes.EliminarSiExiste(dto.LogoUrl);
            dto.LogoUrl = url;
        }

        await _configService.UpdateAsync(dto, User.Identity?.Name ?? "Admin");
        TempData["Success"] = "Configuración de marca guardada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
