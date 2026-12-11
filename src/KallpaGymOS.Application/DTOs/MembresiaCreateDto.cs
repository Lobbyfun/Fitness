using System.ComponentModel.DataAnnotations;
using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.DTOs;

public class MembresiaCreateDto
{
    [Required(ErrorMessage = "Selecciona un socio.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un socio válido.")]
    [Display(Name = "Socio")]
    public int SocioId { get; set; }

    [Required(ErrorMessage = "Selecciona un plan.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un plan válido.")]
    [Display(Name = "Plan de Membresía")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [Display(Name = "Fecha de Inicio")]
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "El monto a cobrar es obligatorio.")]
    [Range(0.01, 99999.99, ErrorMessage = "Ingresa un monto mayor a 0.")]
    [Display(Name = "Monto Cobrado (S/)")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "Selecciona el método de pago.")]
    [Display(Name = "Método de Pago")]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.Yape;

    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "N° Operación / Referencia (Opcional)")]
    public string? ReferenciaOperacion { get; set; }

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }
}
