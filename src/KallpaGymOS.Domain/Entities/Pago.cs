using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Domain.Entities;

public class Pago
{
    public int Id { get; set; }
    public int MembresiaId { get; set; }
    public decimal Monto { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public string? ReferenciaOperacion { get; set; }
    public DateTime FechaPago { get; set; } = DateTime.Now;
    public string? RegistradoPor { get; set; }

    public Membresia Membresia { get; set; } = null!;
}
