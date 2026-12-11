using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class PlanService : IPlanService
{
    private readonly KallpaGymDbContext _context;

    public PlanService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlanDto>> GetAllAsync()
    {
        return await _context.Planes
            .AsNoTracking()
            .OrderByDescending(p => p.Activo)
            .ThenBy(p => p.Precio)
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                DuracionDias = p.DuracionDias,
                Precio = p.Precio,
                Activo = p.Activo
            })
            .ToListAsync();
    }

    public async Task<PlanFormDto?> GetByIdAsync(int id)
    {
        var plan = await _context.Planes.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (plan is null) return null;

        return new PlanFormDto
        {
            Id = plan.Id,
            Nombre = plan.Nombre,
            Descripcion = plan.Descripcion,
            DuracionDias = plan.DuracionDias,
            Precio = plan.Precio,
            Activo = plan.Activo
        };
    }

    public async Task CreateAsync(PlanFormDto dto)
    {
        var plan = new Plan
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion?.Trim(),
            DuracionDias = dto.DuracionDias,
            Precio = dto.Precio,
            Activo = dto.Activo
        };

        _context.Planes.Add(plan);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(PlanFormDto dto)
    {
        var plan = await _context.Planes.FindAsync(dto.Id);
        if (plan is null) return false;

        plan.Nombre = dto.Nombre.Trim();
        plan.Descripcion = dto.Descripcion?.Trim();
        plan.DuracionDias = dto.DuracionDias;
        plan.Precio = dto.Precio;
        plan.Activo = dto.Activo;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActivoAsync(int id)
    {
        var plan = await _context.Planes.FindAsync(id);
        if (plan is null) return false;

        plan.Activo = !plan.Activo;
        await _context.SaveChangesAsync();
        return true;
    }
}
