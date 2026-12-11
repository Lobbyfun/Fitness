using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface IPlanService
{
    Task<List<PlanDto>> GetAllAsync();
    Task<PlanFormDto?> GetByIdAsync(int id);
    Task CreateAsync(PlanFormDto dto);
    Task<bool> UpdateAsync(PlanFormDto dto);
    Task<bool> ToggleActivoAsync(int id);
}
