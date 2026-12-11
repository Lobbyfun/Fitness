using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class AuditoriaService : IAuditoriaService
{
    private readonly KallpaGymDbContext _context;

    public AuditoriaService(KallpaGymDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarAsync(string usuarioEmail, string accion, string entidad, int? entidadId, string detalle)
    {
        _context.AuditoriaLogs.Add(new AuditoriaLog
        {
            Fecha = DateTime.Now,
            UsuarioEmail = string.IsNullOrWhiteSpace(usuarioEmail) ? "Sistema" : usuarioEmail,
            Accion = accion,
            Entidad = entidad,
            EntidadId = entidadId,
            Detalle = detalle.Length > 500 ? detalle[..500] : detalle
        });

        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditoriaDto>> GetRecientesAsync(string? filtroAccion = null, int limite = 150)
    {
        var query = _context.AuditoriaLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtroAccion))
        {
            var term = filtroAccion.Trim();
            query = query.Where(l => l.Accion.Contains(term) || l.UsuarioEmail.Contains(term) || l.Detalle.Contains(term));
        }

        return await query
            .OrderByDescending(l => l.Fecha)
            .Take(limite)
            .Select(l => new AuditoriaDto
            {
                Id = l.Id,
                Fecha = l.Fecha,
                UsuarioEmail = l.UsuarioEmail,
                Accion = l.Accion,
                Entidad = l.Entidad,
                EntidadId = l.EntidadId,
                Detalle = l.Detalle
            })
            .ToListAsync();
    }
}
