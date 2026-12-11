using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetResumenAsync();
}
