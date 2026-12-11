using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface IAuditoriaService
{
    Task RegistrarAsync(string usuarioEmail, string accion, string entidad, int? entidadId, string detalle);
    Task<List<AuditoriaDto>> GetRecientesAsync(string? filtroAccion = null, int limite = 150);
}
