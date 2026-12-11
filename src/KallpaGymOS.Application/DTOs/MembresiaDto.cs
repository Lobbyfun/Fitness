using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.DTOs;

public class MembresiaDto
{
    public int Id { get; set; }
    public int SocioId { get; set; }
    public string SocioNombre { get; set; } = string.Empty;
    public string SocioDni { get; set; } = string.Empty;
    public string? SocioTelefono { get; set; }
    public string SocioCodigoQr { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public string PlanNombre { get; set; } = string.Empty;
    public int DuracionDias { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public EstadoMembresia EstadoOriginal { get; set; }
    public EstadoMembresia EstadoEfectivo { get; set; }
    public DateOnly? FechaCongelacion { get; set; }
    public int DiasCongeladosAcumulados { get; set; }
    public int DiasRestantes { get; set; }
    public string? Observaciones { get; set; }
    public string? RegistradoPor { get; set; }

    public decimal MontoPagado { get; set; }
    public MetodoPago? MetodoPago { get; set; }
    public string? ReferenciaOperacion { get; set; }
    public DateTime? FechaPago { get; set; }
}
