namespace KallpaGymOS.Domain.Entities;

public class Asistencia
{
    public int Id { get; set; }
    public int SocioId { get; set; }
    public int? MembresiaId { get; set; }
    public DateTime FechaHoraIngreso { get; set; } = DateTime.Now;
    public DateTime? FechaHoraSalida { get; set; }
    public bool AccesoPermitido { get; set; }
    public string? MotivoRechazo { get; set; }
    public string? RegistradoPor { get; set; }

    public Socio Socio { get; set; } = null!;
    public Membresia? Membresia { get; set; }
}
