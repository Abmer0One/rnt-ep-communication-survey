using RntSurvey.Application.DTOs;

namespace RntSurvey.Application.Interfaces;

public interface IFichaFisicaService
{
    // Métodos existentes
    Task<List<string>> GerarFichasAsync(int inqueritoId, int quantidade, bool apagarExistentes = false);
    Task<byte[]> GerarPdfAsync(int inqueritoId, List<string> codigos);
    Task<byte[]> GerarPdfTodasAsync(int inqueritoId);
    Task<int> CountByInqueritoAsync(int inqueritoId);

    // Geração de fichas por área
    Task<Dictionary<int, List<string>>> GerarFichasPorAreaAsync(int inqueritoId);
    Task<List<string>> GerarFichasParaAreaAsync(int inqueritoId, int areaId, int quantidade, bool apagarExistentes = false);
    Task<Dictionary<int, byte[]>> GerarPdfsPorAreaAsync(int inqueritoId);
    Task<byte[]> GerarPdfPorAreaAsync(int inqueritoId, int areaId);

    // Upload e transcrição
    Task UploadFichaPreenchidaAsync(int fichaId, byte[] pdfPreenchido, string recebidoPor);
    Task MarcarFichaTranscritaAsync(int fichaId, int respostaInqueritoId);

    // Estatísticas
    Task<List<EstatisticaFichasAreaDto>> GetEstatisticasPorAreaAsync(int inqueritoId);
}
