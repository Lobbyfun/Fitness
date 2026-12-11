namespace KallpaGymOS.Domain.Entities;

public class Socio
{
    public int Id { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string? FotoUrl { get; set; }
    public string CodigoQr { get; set; } = Guid.NewGuid().ToString("N")[..10].ToUpper();
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
}
