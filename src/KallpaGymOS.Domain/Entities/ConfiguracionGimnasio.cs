using KallpaGymOS.Domain.Enums;

namespace KallpaGymOS.Domain.Entities;

public class ConfiguracionGimnasio
{
    public int Id { get; set; }
    public string NombreGimnasio { get; set; } = "KallpaGymOS";
    public string? Ruc { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? LogoUrl { get; set; }
    public int MaxDiasCongelamiento { get; set; } = 15;
    public string PlantillaWhatsApp { get; set; } =
        "Hola {Socio}, te recordamos desde {Gimnasio} que tu plan {Plan} vence el {FechaFin}. ¡Te esperamos para renovar y seguir entrenando!";
    public string MensajePieRecibo { get; set; } = "¡Gracias por entrenar con nosotros! Conserve este comprobante.";

    // Suscripción SaaS del Gimnasio
    public TipoSuscripcion TipoSuscripcion { get; set; } = TipoSuscripcion.Basico;
    public DateOnly FechaInicioLicencia { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly FechaFinLicencia { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
}
