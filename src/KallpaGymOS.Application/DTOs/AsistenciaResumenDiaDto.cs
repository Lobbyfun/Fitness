namespace KallpaGymOS.Application.DTOs;

public class AsistenciaResumenDiaDto
{
    public DateOnly Fecha { get; set; }
    public int IngresosPermitidos { get; set; }
    public int EnGimnasioAhora { get; set; }
    public int AccesosRechazados { get; set; }
    public List<AsistenciaDto> Registros { get; set; } = new();
}
