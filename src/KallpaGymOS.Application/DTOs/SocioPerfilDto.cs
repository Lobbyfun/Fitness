using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.DTOs;

public class SocioPerfilDto
{
    public SocioDto Socio { get; set; } = null!;
    public MembresiaDto? MembresiaActual { get; set; }

    // Métricas de fidelización
    public decimal TotalGastado { get; set; }
    public int TotalPagos { get; set; }
    public int TotalAsistencias { get; set; }
    public int AsistenciasMesActual { get; set; }
    public int RachaDiasConsecutivos { get; set; }
    public DateTime? UltimaAsistencia { get; set; }

    // Historiales
    public List<MembresiaDto> HistorialMembresias { get; set; } = new();
    public List<PagoSocioDto> HistorialPagos { get; set; } = new();
    public List<AsistenciaDto> HistorialAsistencias { get; set; } = new();
}

public class PagoSocioDto
{
    public int PagoId { get; set; }
    public int MembresiaId { get; set; }
    public string PlanNombre { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public string? ReferenciaOperacion { get; set; }
    public DateTime FechaPago { get; set; }
}
