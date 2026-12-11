using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.Interfaces;

public interface IMembresiaService
{
    Task<List<MembresiaDto>> GetAllAsync(string? filtroEstado = null, string? busqueda = null);
    Task<MembresiaDto?> GetByIdAsync(int id);
    Task<(bool Ok, string? Error, int? MembresiaId)> CreateConPagoAsync(MembresiaCreateDto dto, string usuarioEmail, bool esAdmin);
    Task<(bool Ok, string? Error)> CambiarEstadoAsync(int id, EstadoMembresia nuevoEstado, string usuarioEmail, bool esAdmin);
    Task<decimal> GetIngresosMesActualAsync();
}
