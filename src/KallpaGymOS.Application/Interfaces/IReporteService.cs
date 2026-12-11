using KallpaGymOS.Application.DTOs;

namespace KallpaGymOS.Application.Interfaces;

public interface IReporteService
{
    Task<ReporteCajaDto> GetReporteCajaAsync(DateOnly desde, DateOnly hasta);
    Task<byte[]> ExportarPagosCsvAsync(DateOnly desde, DateOnly hasta);
    Task<byte[]> ExportarAsistenciasCsvAsync(DateOnly desde, DateOnly hasta);
}
