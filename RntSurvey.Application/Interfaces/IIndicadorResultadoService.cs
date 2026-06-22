using RntSurvey.Application.DTOs.Indicador;

namespace RntSurvey.Application.Interfaces;

public interface IIndicadorResultadoService
{
    Task<List<IndicadorResultadoDto>> GetResultadosPorInqueritoAsync(int inqueritoId);
    Task<IndicadorResultadoDto?> GetResultadoIndicadorAsync(int inqueritoId, int indicadorId);
    Task<byte[]> GerarPdfResultadosIndicadoresAsync(int inqueritoId);
}
