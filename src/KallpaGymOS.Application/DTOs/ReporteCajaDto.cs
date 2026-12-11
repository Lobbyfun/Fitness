using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.DTOs;

public class ReporteCajaDto
{
    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
    public decimal TotalRecaudado { get; set; }
    public int CantidadPagos { get; set; }
    public int AsistenciasPermitidas { get; set; }
    public int AsistenciasRechazadas { get; set; }
    public int SociosNuevos { get; set; }

    public List<ResumenMetodoPagoDto> DesgloseMetodos { get; set; } = new();
    public List<PagoDetalleReporteDto> Pagos { get; set; } = new();
}

public class ResumenMetodoPagoDto
{
    public MetodoPago Metodo { get; set; }
    public string NombreMetodo => Metodo.ToString();
    public int Cantidad { get; set; }
    public decimal Total { get; set; }
}

public class PagoDetalleReporteDto
{
    public int PagoId { get; set; }
    public int MembresiaId { get; set; }
    public DateTime FechaPago { get; set; }
    public string SocioNombre { get; set; } = string.Empty;
    public string SocioDni { get; set; } = string.Empty;
    public string PlanNombre { get; set; } = string.Empty;
    public MetodoPago MetodoPago { get; set; }
    public string? ReferenciaOperacion { get; set; }
    public string? RegistradoPor { get; set; }
    public decimal Monto { get; set; }
}
