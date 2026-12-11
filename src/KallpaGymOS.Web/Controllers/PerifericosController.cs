using KallpaGymOS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KallpaGymOS.Web.Controllers;

[Authorize]
public class PerifericosController : Controller
{
    private readonly IConfiguracionService _configService;

    public PerifericosController(IConfiguracionService configService)
    {
        _configService = configService;
    }

    public async Task<IActionResult> Index()
    {
        var config = await _configService.GetAsync();
        return View(config);
    }
}
