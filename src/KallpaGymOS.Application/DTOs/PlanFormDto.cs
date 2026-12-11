using System.ComponentModel.DataAnnotations;

namespace KallpaGymOS.Application.DTOs;

public class PlanFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del plan es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Nombre del Plan")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
    [Display(Name = "Descripción / Beneficios")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "La duración es obligatoria.")]
    [Range(1, 3650, ErrorMessage = "Debe ser entre 1 y 3650 días.")]
    [Display(Name = "Duración (días)")]
    public int DuracionDias { get; set; } = 30;

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, 99999.99, ErrorMessage = "Ingresa un precio mayor a 0.")]
    [Display(Name = "Precio (S/)")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;
}
