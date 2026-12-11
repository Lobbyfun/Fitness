namespace KallpaGymOS.Domain.Entities;

public class AuditoriaLog
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string UsuarioEmail { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string Entidad { get; set; } = string.Empty;
    public int? EntidadId { get; set; }
    public string Detalle { get; set; } = string.Empty;
}
