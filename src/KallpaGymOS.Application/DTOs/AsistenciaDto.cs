namespace KallpaGymOS.Application.DTOs;

public class AsistenciaDto
{
    public int Id { get; set; }
    public int SocioId { get; set; }
    public string SocioNombre { get; set; } = string.Empty;
    public string SocioDni { get; set; } = string.Empty;
    public string SocioCodigoQr { get; set; } = string.Empty;
    public string? PlanNombre { get; set; }
    public DateTime FechaHoraIngreso { get; set; }
    public DateTime? FechaHoraSalida { get; set; }
    public bool AccesoPermitido { get; set; }
    public string? MotivoRechazo { get; set; }
}
