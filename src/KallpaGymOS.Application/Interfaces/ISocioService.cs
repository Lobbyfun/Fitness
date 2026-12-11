using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface ISocioService
{
    Task<List<SocioDto>> GetAllAsync(string? busqueda = null);
    Task<SocioFormDto?> GetForEditAsync(int id);
    Task<SocioDto?> GetByIdAsync(int id);
    Task<SocioPerfilDto?> GetPerfilDetalleAsync(int id);
    Task<(bool Ok, string? Error)> CreateAsync(SocioFormDto dto);
    Task<(bool Ok, string? Error)> UpdateAsync(SocioFormDto dto);
    Task<bool> ToggleActivoAsync(int id);
}
