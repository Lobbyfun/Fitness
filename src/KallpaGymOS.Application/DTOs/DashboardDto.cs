namespace KallpaGymOS.Application.DTOs;

public class DashboardDto
{
    public int SociosActivos { get; set; }
    public int MembresiasVigentes { get; set; }
    public int PorVencerProximos5Dias { get; set; }
    public int EnGimnasioAhora { get; set; }
    public int AsistenciasHoy { get; set; }
    public decimal IngresosHoy { get; set; }
    public decimal IngresosMesActual { get; set; }

    public List<SerieConteoDto> AsistenciasUltimos7Dias { get; set; } = new();
    public List<SerieMontoDto> IngresosPorMetodoMes { get; set; } = new();
    public List<SerieMontoDto> IngresosUltimos6Meses { get; set; } = new();

    public List<MembresiaDto> ProximosVencimientos { get; set; } = new();
    public List<AsistenciaDto> UltimasAsistencias { get; set; } = new();
}

public class SerieConteoDto
{
    public string Etiqueta { get; set; } = string.Empty;
    public int Valor { get; set; }
}

public class SerieMontoDto
{
    public string Etiqueta { get; set; } = string.Empty;
    public decimal Monto { get; set; }
}
