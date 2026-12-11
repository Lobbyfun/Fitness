namespace KallpaGymOS.Web.Services;

public class ImagenStorageService
{
    private static readonly string[] ExtensionesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxBytes = 2 * 1024 * 1024; // 2 MB
    private readonly IWebHostEnvironment _env;

    public ImagenStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Ok, string? UrlRelativa, string? Error)> GuardarAsync(IFormFile archivo, string carpeta)
    {
        if (archivo.Length == 0)
            return (false, null, "El archivo seleccionado está vacío.");

        if (archivo.Length > MaxBytes)
            return (false, null, "La imagen no puede superar los 2 MB.");

        var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!ExtensionesPermitidas.Contains(ext))
            return (false, null, "Formato no permitido. Usa JPG, PNG o WEBP.");

        var rutaCarpeta = Path.Combine(_env.WebRootPath, "uploads", carpeta);
        Directory.CreateDirectory(rutaCarpeta);

        var nombreArchivo = $"{Guid.NewGuid():N}{ext}";
        var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

        await using var stream = new FileStream(rutaCompleta, FileMode.Create);
        await archivo.CopyToAsync(stream);

        return (true, $"/uploads/{carpeta}/{nombreArchivo}", null);
    }

    public void EliminarSiExiste(string? urlRelativa)
    {
        if (string.IsNullOrWhiteSpace(urlRelativa) || !urlRelativa.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            return;

        var rutaFisica = Path.Combine(_env.WebRootPath, urlRelativa.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(rutaFisica))
            File.Delete(rutaFisica);
    }
}
