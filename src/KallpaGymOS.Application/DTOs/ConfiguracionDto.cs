using System.ComponentModel.DataAnnotations;
using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Application.DTOs;

public class ConfiguracionDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre comercial es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Nombre Comercial del Gimnasio")]
    public string NombreGimnasio { get; set; } = "KallpaGymOS";

    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    [Display(Name = "RUC / Identificación Fiscal")]
    public string? Ruc { get; set; }

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    [Display(Name = "Dirección del Local")]
    public string? Direccion { get; set; }

    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    [Display(Name = "Teléfono / WhatsApp de Recepción")]
    public string? Telefono { get; set; }

    public string? LogoUrl { get; set; }

    [Range(0, 180, ErrorMessage = "Ingresa un valor entre 0 y 180 días.")]
    [Display(Name = "Máximo de días acumulables por congelamiento")]
    public int MaxDiasCongelamiento { get; set; } = 15;

    [Required(ErrorMessage = "La plantilla de WhatsApp es obligatoria.")]
    [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    [Display(Name = "Plantilla de Recordatorio WhatsApp")]
    public string PlantillaWhatsApp { get; set; } =
        "Hola {Socio}, te recordamos desde {Gimnasio} que tu plan {Plan} vence el {FechaFin}. ¡Te esperamos para renovar y seguir entrenando!";

    [StringLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    [Display(Name = "Mensaje al pie del Comprobante")]
    public string MensajePieRecibo { get; set; } = "¡Gracias por entrenar con nosotros! Conserve este comprobante.";

    // Suscripción del cliente
    [Display(Name = "Plan de Licencia")]
    public TipoSuscripcion TipoSuscripcion { get; set; } = TipoSuscripcion.Basico;

    [Display(Name = "Inicio de Licencia")]
    public DateOnly FechaInicioLicencia { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Vencimiento de Licencia")]
    public DateOnly FechaFinLicencia { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

    // Propiedades calculadas para el widget del Sidebar
    public string NombrePlanLicencia => TipoSuscripcion switch
    {
        TipoSuscripcion.Demo => "Demo",
        TipoSuscripcion.Basico => "Básico",
        TipoSuscripcion.Pro => "PRO",
        _ => "Básico"
    };

    public int DiasRestantesLicencia
    {
        get
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            return Math.Max(0, FechaFinLicencia.DayNumber - hoy.DayNumber);
        }
    }

    public int DuracionTotalLicencia => Math.Max(1, FechaFinLicencia.DayNumber - FechaInicioLicencia.DayNumber);

    public int PorcentajeLicenciaRestante =>
        Math.Clamp((int)Math.Round(DiasRestantesLicencia * 100.0 / DuracionTotalLicencia), 0, 100);

    public bool LicenciaVencida => FechaFinLicencia < DateOnly.FromDateTime(DateTime.Today);
}
