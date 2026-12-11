using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Domain.Entities;

public class Membresia
{
    public int Id { get; set; }
    public int SocioId { get; set; }
    public int PlanId { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public EstadoMembresia Estado { get; set; } = EstadoMembresia.Activa;
    public DateOnly? FechaCongelacion { get; set; }
    public int DiasCongeladosAcumulados { get; set; }
    public string? Observaciones { get; set; }
    public string? RegistradoPor { get; set; }

    public Socio Socio { get; set; } = null!;
    public Plan Plan { get; set; } = null!;
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
}
