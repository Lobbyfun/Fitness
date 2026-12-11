using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KallpaGymOS.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IAuditoriaService _auditoria;

    public AccountController(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        IAuditoriaService auditoria)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _auditoria = auditoria;
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        var resultado = await _signInManager.PasswordSignInAsync(
            email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        if (resultado.IsLockedOut)
        {
            await _auditoria.RegistrarAsync(email, "LOGIN_BLOQUEADO", "Usuario", null, "Cuenta bloqueada temporalmente por intentos fallidos o deshabilitación.");
            ModelState.AddModelError(string.Empty, "Cuenta bloqueada temporalmente por seguridad (demasiados intentos fallidos o cuenta deshabilitada). Espera 15 minutos o contacta al Administrador.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
        return View(model);
    }

    [Authorize]
    public IActionResult CambiarClave()
    {
        return View(new CambiarClaveViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarClave(CambiarClaveViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null) return RedirectToAction(nameof(Login));

        var resultado = await _userManager.ChangePasswordAsync(usuario, model.ClaveActual, model.NuevaClave);
        if (!resultado.Succeeded)
        {
            foreach (var err in resultado.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(usuario);
        await _auditoria.RegistrarAsync(usuario.Email ?? "Usuario", "CAMBIO_CLAVE", "Usuario", null, "El usuario actualizó su propia contraseña.");

        TempData["Success"] = "Tu contraseña se actualizó correctamente.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    public IActionResult AccessDenied() => View();
}
