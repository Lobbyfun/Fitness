using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class SociosController : Controller
{
    private readonly ISocioService _socioService;
    private readonly ImagenStorageService _imagenes;

    public SociosController(ISocioService socioService, ImagenStorageService imagenes)
    {
        _socioService = socioService;
        _imagenes = imagenes;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewData["Busqueda"] = q;
        var socios = await _socioService.GetAllAsync(q);
        return View(socios);
    }

    public async Task<IActionResult> Perfil(int id)
    {
        var perfil = await _socioService.GetPerfilDetalleAsync(id);
        if (perfil is null) return NotFound();

        return View(perfil);
    }

    public IActionResult Create() => View(new SocioFormDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SocioFormDto dto, IFormFile? fotoArchivo)
    {
        if (!ModelState.IsValid) return View(dto);

        if (fotoArchivo is not null && fotoArchivo.Length > 0)
        {
            var (imgOk, url, imgError) = await _imagenes.GuardarAsync(fotoArchivo, "socios");
            if (!imgOk)
            {
                ModelState.AddModelError(string.Empty, imgError!);
                return View(dto);
            }
            dto.FotoUrl = url;
        }

        var (ok, error) = await _socioService.CreateAsync(dto);
        if (!ok)
        {
            _imagenes.EliminarSiExiste(dto.FotoUrl);
            ModelState.AddModelError(nameof(dto.Dni), error!);
            return View(dto);
        }

        TempData["Success"] = $"Socio \"{dto.Nombres} {dto.Apellidos}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var socio = await _socioService.GetForEditAsync(id);
        if (socio is null) return NotFound();

        return View(socio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SocioFormDto dto, IFormFile? fotoArchivo, bool quitarFoto = false)
    {
        if (!ModelState.IsValid) return View(dto);

        string? fotoAnterior = dto.FotoUrl;
        string? fotoNueva = null;

        if (quitarFoto)
        {
            dto.FotoUrl = null;
        }
        else if (fotoArchivo is not null && fotoArchivo.Length > 0)
        {
            var (imgOk, url, imgError) = await _imagenes.GuardarAsync(fotoArchivo, "socios");
            if (!imgOk)
            {
                ModelState.AddModelError(string.Empty, imgError!);
                return View(dto);
            }
            fotoNueva = url;
            dto.FotoUrl = url;
        }

        var (ok, error) = await _socioService.UpdateAsync(dto);
        if (!ok)
        {
            _imagenes.EliminarSiExiste(fotoNueva);
            ModelState.AddModelError(nameof(dto.Dni), error!);
            return View(dto);
        }

        if (quitarFoto || fotoNueva is not null)
            _imagenes.EliminarSiExiste(fotoAnterior);

        TempData["Success"] = $"Datos de \"{dto.Nombres} {dto.Apellidos}\" actualizados.";
        return RedirectToAction(nameof(Perfil), new { id = dto.Id });
    }

    public async Task<IActionResult> Carnet(int id)
    {
        var socio = await _socioService.GetByIdAsync(id);
        if (socio is null) return NotFound();

        return View(socio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        await _socioService.ToggleActivoAsync(id);
        TempData["Success"] = "Estado del socio actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
