namespace RntSurvey.Application.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportRespostasToPdfAsync(int inqueritoId);
    Task<byte[]> ExportResultadosToPdfAsync(int inqueritoId);
}
