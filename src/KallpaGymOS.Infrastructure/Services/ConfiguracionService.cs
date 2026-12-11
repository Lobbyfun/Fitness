using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class ConfiguracionService : IConfiguracionService
{
    private readonly KallpaGymDbContext _context;
    private readonly IAuditoriaService _auditoria;

    public ConfiguracionService(KallpaGymDbContext context, IAuditoriaService auditoria)
    {
        _context = context;
        _auditoria = auditoria;
    }

    public async Task<ConfiguracionDto> GetAsync()
    {
        var config = await _context.ConfiguracionesGimnasio.FirstOrDefaultAsync();
        var requiereGuardar = false;

        if (config is null)
        {
            config = new ConfiguracionGimnasio
            {
                TipoSuscripcion = TipoSuscripcion.Basico,
                FechaInicioLicencia = DateOnly.FromDateTime(DateTime.Today.AddDays(-9)),
                FechaFinLicencia = DateOnly.FromDateTime(DateTime.Today.AddDays(21))
            };
            _context.ConfiguracionesGimnasio.Add(config);
            requiereGuardar = true;
        }
        else if (!Enum.IsDefined(typeof(TipoSuscripcion), config.TipoSuscripcion) || config.FechaFinLicencia == default)
        {
            config.TipoSuscripcion = TipoSuscripcion.Basico;
            config.FechaInicioLicencia = DateOnly.FromDateTime(DateTime.Today.AddDays(-9));
            config.FechaFinLicencia = DateOnly.FromDateTime(DateTime.Today.AddDays(21));
            requiereGuardar = true;
        }

        if (requiereGuardar)
            await _context.SaveChangesAsync();

        return new ConfiguracionDto
        {
            Id = config.Id,
            NombreGimnasio = config.NombreGimnasio,
            Ruc = config.Ruc,
            Direccion = config.Direccion,
            Telefono = config.Telefono,
            LogoUrl = config.LogoUrl,
            MaxDiasCongelamiento = config.MaxDiasCongelamiento,
            PlantillaWhatsApp = config.PlantillaWhatsApp,
            MensajePieRecibo = config.MensajePieRecibo,
            TipoSuscripcion = config.TipoSuscripcion,
            FechaInicioLicencia = config.FechaInicioLicencia,
            FechaFinLicencia = config.FechaFinLicencia
        };
    }

    public async Task UpdateAsync(ConfiguracionDto dto, string usuarioEmail)
    {
        var config = await _context.ConfiguracionesGimnasio.FirstOrDefaultAsync();
        if (config is null)
        {
            config = new ConfiguracionGimnasio();
            _context.ConfiguracionesGimnasio.Add(config);
        }

        config.NombreGimnasio = dto.NombreGimnasio.Trim();
        config.Ruc = dto.Ruc?.Trim();
        config.Direccion = dto.Direccion?.Trim();
        config.Telefono = dto.Telefono?.Trim();
        config.LogoUrl = dto.LogoUrl;
        config.MaxDiasCongelamiento = dto.MaxDiasCongelamiento;
        config.PlantillaWhatsApp = dto.PlantillaWhatsApp.Trim();
        config.MensajePieRecibo = string.IsNullOrWhiteSpace(dto.MensajePieRecibo)
            ? "¡Gracias por entrenar con nosotros!"
            : dto.MensajePieRecibo.Trim();

        if (Enum.IsDefined(typeof(TipoSuscripcion), dto.TipoSuscripcion))
            config.TipoSuscripcion = dto.TipoSuscripcion;
        if (dto.FechaInicioLicencia != default)
            config.FechaInicioLicencia = dto.FechaInicioLicencia;
        if (dto.FechaFinLicencia != default && dto.FechaFinLicencia >= config.FechaInicioLicencia)
            config.FechaFinLicencia = dto.FechaFinLicencia;

        await _context.SaveChangesAsync();

        await _auditoria.RegistrarAsync(
            usuarioEmail,
            "CONFIG_ACTUALIZADA",
            "ConfiguracionGimnasio",
            config.Id,
            $"Marca: {config.NombreGimnasio} | Plan: {config.TipoSuscripcion} (vence {config.FechaFinLicencia:dd/MM/yyyy}).");
    }

    public async Task CambiarSuscripcionAsync(TipoSuscripcion plan, int diasVigencia, string usuarioEmail)
    {
        var config = await _context.ConfiguracionesGimnasio.FirstOrDefaultAsync();
        if (config is null)
        {
            config = new ConfiguracionGimnasio();
            _context.ConfiguracionesGimnasio.Add(config);
        }

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var dias = Math.Clamp(diasVigencia, 1, 3650);

        config.TipoSuscripcion = plan;
        config.FechaInicioLicencia = hoy;
        config.FechaFinLicencia = hoy.AddDays(dias);

        await _context.SaveChangesAsync();

        await _auditoria.RegistrarAsync(
            usuarioEmail,
            "LICENCIA_ACTUALIZADA",
            "ConfiguracionGimnasio",
            config.Id,
            $"Suscripción cambiada a {plan} por {dias} días (vence {config.FechaFinLicencia:dd/MM/yyyy}).");
    }
}
