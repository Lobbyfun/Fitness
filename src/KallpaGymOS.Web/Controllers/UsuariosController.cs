using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Infrastructure.Persistence;
using KallpaGymOS.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Web.Controllers;

[Authorize(Roles = IdentitySeeder.RolAdmin)]
public class UsuariosController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IAuditoriaService _auditoria;

    public UsuariosController(UserManager<IdentityUser> userManager, IAuditoriaService auditoria)
    {
        _userManager = userManager;
        _auditoria = auditoria;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var lista = new List<UsuarioListadoViewModel>();

        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            lista.Add(new UsuarioListadoViewModel
            {
                Id = u.Id,
                Email = u.Email ?? u.UserName ?? "",
                Rol = roles.FirstOrDefault() ?? "Sin rol",
                Bloqueado = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow
            });
        }

        return View(lista);
    }

    public IActionResult Create() => View(new CrearUsuarioViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearUsuarioViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (model.Rol != IdentitySeeder.RolAdmin && model.Rol != IdentitySeeder.RolRecepcionista)
        {
            ModelState.AddModelError(nameof(model.Rol), "Rol no válido.");
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var nuevo = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };

        var resultado = await _userManager.CreateAsync(nuevo, model.Password);
        if (!resultado.Succeeded)
        {
            foreach (var err in resultado.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(nuevo, model.Rol);
        await _auditoria.RegistrarAsync(User.Identity?.Name ?? "Admin", "USUARIO_CREADO", "Usuario", null, $"Se creó la cuenta {email} con rol {model.Rol}.");

        TempData["Success"] = $"Usuario {email} ({model.Rol}) creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetearClave(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        return View(new ResetearClaveViewModel
        {
            UserId = usuario.Id,
            Email = usuario.Email ?? ""
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetearClave(ResetearClaveViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var usuario = await _userManager.FindByIdAsync(model.UserId);
        if (usuario is null) return NotFound();

        var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
        var resultado = await _userManager.ResetPasswordAsync(usuario, token, model.NuevaClave);
        if (!resultado.Succeeded)
        {
            foreach (var err in resultado.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            model.Email = usuario.Email ?? "";
            return View(model);
        }

        // Desbloquear también si estaba bloqueado por intentos fallidos
        await _userManager.SetLockoutEndDateAsync(usuario, null);
        await _userManager.ResetAccessFailedCountAsync(usuario);
        await _auditoria.RegistrarAsync(User.Identity?.Name ?? "Admin", "RESET_CLAVE", "Usuario", null, $"El administrador restableció la contraseña de {usuario.Email}.");

        TempData["Success"] = $"Contraseña de {usuario.Email} restablecida correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBloqueo(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        if (usuario.Email?.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase) == true)
        {
            TempData["Error"] = "No puedes deshabilitar tu propia cuenta activa.";
            return RedirectToAction(nameof(Index));
        }

        var estaBloqueado = usuario.LockoutEnd.HasValue && usuario.LockoutEnd > DateTimeOffset.UtcNow;
        await _userManager.SetLockoutEnabledAsync(usuario, true);
        await _userManager.SetLockoutEndDateAsync(usuario, estaBloqueado ? null : DateTimeOffset.UtcNow.AddYears(100));

        await _auditoria.RegistrarAsync(
            User.Identity?.Name ?? "Admin",
            estaBloqueado ? "USUARIO_REACTIVADO" : "USUARIO_DESHABILITADO",
            "Usuario",
            null,
            $"Cuenta afectada: {usuario.Email}");

        TempData["Success"] = estaBloqueado
            ? $"Cuenta {usuario.Email} reactivada."
            : $"Cuenta {usuario.Email} deshabilitada.";

        return RedirectToAction(nameof(Index));
    }
}
