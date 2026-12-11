namespace KallpaGymOS.Application.DTOs;

public class CheckInResultadoDto
{
    public string NivelAlerta { get; set; } = "danger";
    public string Titulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int? SocioId { get; set; }
    public string? SocioNombre { get; set; }
    public string? SocioDni { get; set; }
    public string? SocioFotoUrl { get; set; }
    public string? PlanNombre { get; set; }
    public DateOnly? FechaFinMembresia { get; set; }
    public int? DiasRestantes { get; set; }
    public int? AsistenciaAbiertaId { get; set; }
    public DateTime HoraEvento { get; set; } = DateTime.Now;
}
