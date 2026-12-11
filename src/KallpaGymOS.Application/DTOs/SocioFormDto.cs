using System.ComponentModel.DataAnnotations;

namespace KallpaGymOS.Application.DTOs;

public class SocioFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El DNI o documento es obligatorio.")]
    [RegularExpression(@"^[A-Za-z0-9]{8,15}$", ErrorMessage = "Ingresa un DNI (8 dígitos) o documento válido sin espacios (8 a 15 caracteres).")]
    [Display(Name = "DNI / Carné de Extranjería")]
    public string Dni { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ingresa entre 2 y 100 caracteres.")]
    [Display(Name = "Nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ingresa entre 2 y 100 caracteres.")]
    [Display(Name = "Apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [RegularExpression(@"^(\+?51)?[\s\-]?9\d{2}[\s\-]?\d{3}[\s\-]?\d{3}$", ErrorMessage = "Ingresa un celular peruano válido (9 dígitos iniciando en 9, ej. 984123456).")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    [Display(Name = "Teléfono / WhatsApp")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

    [Display(Name = "Fecha de Nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    public string? FotoUrl { get; set; }

    public bool Activo { get; set; } = true;
}
