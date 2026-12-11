using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.Interfaces;

public interface IConfiguracionService
{
    Task<ConfiguracionDto> GetAsync();
    Task UpdateAsync(ConfiguracionDto dto, string usuarioEmail);
    Task CambiarSuscripcionAsync(TipoSuscripcion plan, int diasVigencia, string usuarioEmail);
}
