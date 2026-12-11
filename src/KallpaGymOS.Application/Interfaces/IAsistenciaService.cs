using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface IAsistenciaService
{
    Task<AsistenciaResumenDiaDto> GetResumenDiaAsync(DateOnly fecha);
    Task<CheckInResultadoDto> RegistrarIngresoAsync(string dniOCodigoQr, string? usuarioEmail = null);
    Task<bool> RegistrarSalidaAsync(int asistenciaId);
}
