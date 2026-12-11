using KallpaGymOS.Application.DTOs;
using KallpaGymOS.Application.Interfaces;
using KallpaGymOS.Domain.Entities;
using KallpaGymOS.Domain.Enums;
using KallpaGymOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Services;

public class MembresiaService : IMembresiaService
{
    private readonly KallpaGymDbContext _context;
    private readonly IAuditoriaService _auditoria;
    private readonly IConfiguracionService _configService;

    public MembresiaService(
        KallpaGymDbContext context,
        IAuditoriaService auditoria,
        IConfiguracionService configService)
    {
        _context = context;
        _auditoria = auditoria;
        _configService = configService;
    }

    public async Task<List<MembresiaDto>> GetAllAsync(string? filtroEstado = null, string? busqueda = null)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var query = _context.Membresias
            .AsNoTracking()
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .Include(m => m.Pagos)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var term = busqueda.Trim();
            query = query.Where(m =>
                m.Socio.Dni.Contains(term) ||
                m.Socio.Nombres.Contains(term) ||
                m.Socio.Apellidos.Contains(term) ||
                m.Plan.Nombre.Contains(term));
        }

        var entidades = await query.OrderByDescending(m => m.Id).ToListAsync();
        var lista = entidades.Select(m => MapToDto(m, hoy)).ToList();

        return filtroEstado?.ToLower() switch
        {
            "activas" => lista.Where(x => x.EstadoEfectivo == EstadoMembresia.Activa).ToList(),
            "porvencer" => lista.Where(x => x.EstadoEfectivo == EstadoMembresia.Activa && x.DiasRestantes is >= 0 and <= 5).ToList(),
            "vencidas" => lista.Where(x => x.EstadoEfectivo == EstadoMembresia.Vencida).ToList(),
            "congeladas" => lista.Where(x => x.EstadoEfectivo == EstadoMembresia.Congelada).ToList(),
            _ => lista
        };
    }

    public async Task<MembresiaDto?> GetByIdAsync(int id)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var entidad = await _context.Membresias
            .AsNoTracking()
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .Include(m => m.Pagos)
            .FirstOrDefaultAsync(m => m.Id == id);

        return entidad is null ? null : MapToDto(entidad, hoy);
    }

    public async Task<(bool Ok, string? Error, int? MembresiaId)> CreateConPagoAsync(
        MembresiaCreateDto dto,
        string usuarioEmail,
        bool esAdmin)
    {
        var socio = await _context.Socios.FindAsync(dto.SocioId);
        if (socio is null || !socio.Activo)
            return (false, "El socio seleccionado no existe o está inactivo.", null);

        var plan = await _context.Planes.FindAsync(dto.PlanId);
        if (plan is null || !plan.Activo)
            return (false, "El plan seleccionado no existe o está inactivo.", null);

        var membresiaSuperpuesta = await _context.Membresias
            .AsNoTracking()
            .Where(m => m.SocioId == dto.SocioId &&
                        m.Estado == EstadoMembresia.Activa &&
                        m.FechaFin >= dto.FechaInicio)
            .OrderByDescending(m => m.FechaFin)
            .FirstOrDefaultAsync();

        if (membresiaSuperpuesta is not null)
        {
            var siguienteDia = membresiaSuperpuesta.FechaFin.AddDays(1);
            return (false,
                $"Este socio ya tiene una membresía activa hasta el {membresiaSuperpuesta.FechaFin:dd/MM/yyyy}. " +
                $"Para renovar, coloca fecha de inicio desde el {siguienteDia:dd/MM/yyyy}.",
                null);
        }

        var montoFinal = esAdmin ? dto.Monto : plan.Precio;
        var fechaFin = dto.FechaInicio.AddDays(plan.DuracionDias);

        var membresia = new Membresia
        {
            SocioId = socio.Id,
            PlanId = plan.Id,
            FechaInicio = dto.FechaInicio,
            FechaFin = fechaFin,
            Estado = EstadoMembresia.Activa,
            Observaciones = dto.Observaciones?.Trim(),
            RegistradoPor = usuarioEmail,
            Pagos = new List<Pago>
            {
                new Pago
                {
                    Monto = montoFinal,
                    MetodoPago = dto.MetodoPago,
                    ReferenciaOperacion = dto.ReferenciaOperacion?.Trim(),
                    FechaPago = DateTime.Now,
                    RegistradoPor = usuarioEmail
                }
            }
        };

        _context.Membresias.Add(membresia);
        await _context.SaveChangesAsync();

        var accionLog = montoFinal != plan.Precio ? "COBRO_CON_DESCUENTO" : "VENTA_MEMBRESIA";
        var detalleLog = $"Socio: {socio.Nombres} {socio.Apellidos} (DNI {socio.Dni}) | Plan: {plan.Nombre} (Oficial S/ {plan.Precio:N2}) | Cobrado: S/ {montoFinal:N2} ({dto.MetodoPago})";
        await _auditoria.RegistrarAsync(usuarioEmail, accionLog, "Membresia", membresia.Id, detalleLog);

        return (true, null, membresia.Id);
    }

    public async Task<(bool Ok, string? Error)> CambiarEstadoAsync(
        int id,
        EstadoMembresia nuevoEstado,
        string usuarioEmail,
        bool esAdmin)
    {
        if (nuevoEstado == EstadoMembresia.Cancelada && !esAdmin)
            return (false, "Solo un Administrador tiene permiso para cancelar una membresía.");

        var membresia = await _context.Membresias
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (membresia is null)
            return (false, "Membresía no encontrada.");

        if (membresia.Estado == EstadoMembresia.Cancelada)
            return (false, "No se puede modificar una membresía cancelada.");

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var estadoAnterior = membresia.Estado;
        var detalleExtra = string.Empty;
        string mensajeExito = $"Estado actualizado a {nuevoEstado}.";

        if (nuevoEstado == EstadoMembresia.Congelada && estadoAnterior == EstadoMembresia.Activa)
        {
            var config = await _configService.GetAsync();
            if (config.MaxDiasCongelamiento <= 0)
                return (false, "El congelamiento está deshabilitado en la configuración del gimnasio.");

            if (membresia.DiasCongeladosAcumulados >= config.MaxDiasCongelamiento)
                return (false, $"Esta membresía ya alcanzó el tope máximo de {config.MaxDiasCongelamiento} días de congelamiento.");

            membresia.FechaCongelacion = hoy;
            membresia.Estado = EstadoMembresia.Congelada;
            detalleExtra = $" | Pausada desde {hoy:dd/MM/yyyy}";
            mensajeExito = $"Membresía congelada desde hoy ({hoy:dd/MM/yyyy}). Al reanudar se extenderá la fecha de vencimiento.";
        }
        else if (nuevoEstado == EstadoMembresia.Activa && estadoAnterior == EstadoMembresia.Congelada)
        {
            var config = await _configService.GetAsync();
            var inicioPausa = membresia.FechaCongelacion ?? hoy;
            var diasPausados = Math.Max(0, hoy.DayNumber - inicioPausa.DayNumber);
            var cupoRestante = Math.Max(0, config.MaxDiasCongelamiento - membresia.DiasCongeladosAcumulados);
            var diasAplicados = Math.Min(diasPausados, cupoRestante);

            if (diasAplicados > 0)
            {
                membresia.FechaFin = membresia.FechaFin.AddDays(diasAplicados);
                membresia.DiasCongeladosAcumulados += diasAplicados;
            }

            membresia.FechaCongelacion = null;
            membresia.Estado = EstadoMembresia.Activa;

            detalleExtra = $" | Pausada {diasPausados}d, extendida +{diasAplicados}d (Nuevo fin: {membresia.FechaFin:dd/MM/yyyy})";
            mensajeExito = diasAplicados > 0
                ? $"Membresía reanudada. Se sumaron +{diasAplicados} día(s) a la vigencia (nuevo vencimiento: {membresia.FechaFin:dd/MM/yyyy})."
                : $"Membresía reanudada sin días adicionales (vigente hasta el {membresia.FechaFin:dd/MM/yyyy}).";
        }
        else
        {
            membresia.FechaCongelacion = null;
            membresia.Estado = nuevoEstado;
        }

        await _context.SaveChangesAsync();

        await _auditoria.RegistrarAsync(
            usuarioEmail,
            $"MEMBRESIA_{nuevoEstado.ToString().ToUpperInvariant()}",
            "Membresia",
            membresia.Id,
            $"Socio: {membresia.Socio.Nombres} {membresia.Socio.Apellidos} | Plan: {membresia.Plan.Nombre} | {estadoAnterior} → {nuevoEstado}{detalleExtra}");

        return (true, mensajeExito);
    }

    public async Task<decimal> GetIngresosMesActualAsync()
    {
        var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return await _context.Pagos
            .Where(p => p.FechaPago >= inicioMes)
            .SumAsync(p => (decimal?)p.Monto) ?? 0m;
    }

    private static MembresiaDto MapToDto(Membresia m, DateOnly hoy)
    {
        var pagoPrincipal = m.Pagos.OrderByDescending(p => p.FechaPago).FirstOrDefault();
        var estadoEfectivo = (m.Estado == EstadoMembresia.Activa && m.FechaFin < hoy)
            ? EstadoMembresia.Vencida
            : m.Estado;

        return new MembresiaDto
        {
            Id = m.Id,
            SocioId = m.SocioId,
            SocioNombre = $"{m.Socio.Nombres} {m.Socio.Apellidos}",
            SocioDni = m.Socio.Dni,
            SocioTelefono = m.Socio.Telefono,
            SocioCodigoQr = m.Socio.CodigoQr,
            PlanId = m.PlanId,
            PlanNombre = m.Plan.Nombre,
            DuracionDias = m.Plan.DuracionDias,
            FechaInicio = m.FechaInicio,
            FechaFin = m.FechaFin,
            EstadoOriginal = m.Estado,
            EstadoEfectivo = estadoEfectivo,
            FechaCongelacion = m.FechaCongelacion,
            DiasCongeladosAcumulados = m.DiasCongeladosAcumulados,
            DiasRestantes = m.FechaFin.DayNumber - hoy.DayNumber,
            Observaciones = m.Observaciones,
            RegistradoPor = m.RegistradoPor,
            MontoPagado = m.Pagos.Sum(p => p.Monto),
            MetodoPago = pagoPrincipal?.MetodoPago,
            ReferenciaOperacion = pagoPrincipal?.ReferenciaOperacion,
            FechaPago = pagoPrincipal?.FechaPago
        };
    }
}
