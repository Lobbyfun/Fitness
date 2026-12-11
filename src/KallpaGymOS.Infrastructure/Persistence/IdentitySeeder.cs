using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace KallpaGymOS.Infrastructure.Persistence;

public static class IdentitySeeder
{
    public const string RolAdmin = "Admin";
    public const string RolRecepcionista = "Recepcionista";

    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        string? adminEmail = null,
        string? adminPassword = null,
        string? recepEmail = null,
        string? recepPassword = null)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { RolAdmin, RolRecepcionista };
        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // Si ya existe al menos un Admin en la BD, no vuelve a crear cuentas por defecto
        var adminsExistentes = await userManager.GetUsersInRoleAsync(RolAdmin);
        if (adminsExistentes.Count == 0)
        {
            await CrearUsuarioSiNoExisteAsync(
                userManager,
                string.IsNullOrWhiteSpace(adminEmail) ? "admin@kallpagym.com" : adminEmail,
                string.IsNullOrWhiteSpace(adminPassword) ? "Admin123*" : adminPassword,
                RolAdmin);
        }

        var recepExistentes = await userManager.GetUsersInRoleAsync(RolRecepcionista);
        if (recepExistentes.Count == 0 && !string.IsNullOrWhiteSpace(recepEmail))
        {
            await CrearUsuarioSiNoExisteAsync(
                userManager,
                recepEmail,
                string.IsNullOrWhiteSpace(recepPassword) ? "Recep123*" : recepPassword,
                RolRecepcionista);
        }
    }

    private static async Task CrearUsuarioSiNoExisteAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string password,
        string rol)
    {
        var usuario = await userManager.FindByEmailAsync(email);
        if (usuario is null)
        {
            usuario = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var resultado = await userManager.CreateAsync(usuario, password);
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(usuario, rol);
        }
        else if (!await userManager.IsInRoleAsync(usuario, rol))
        {
            await userManager.AddToRoleAsync(usuario, rol);
        }
    }
}
