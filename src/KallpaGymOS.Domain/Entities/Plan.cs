namespace KallpaGymOS.Domain.Entities;

public class Plan
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int DuracionDias { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
}
