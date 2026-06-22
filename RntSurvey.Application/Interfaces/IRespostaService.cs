using RntSurvey.Application.DTOs.Resposta;

namespace RntSurvey.Application.Interfaces;

public interface IRespostaService
{
    Task<int> SubmitAsync(RespostaSubmitDto dto, string? ipAddress = null);
    Task<IEnumerable<RespostaInqueritoDto>> GetByInqueritoAsync(int inqueritoId);
    Task<RespostaInqueritoDto?> GetByIdAsync(int id);
    Task<IEnumerable<ResultadoQuestaoDto>> GetResultadosByInqueritoAsync(int inqueritoId);
    Task<int> CountByInqueritoAsync(int inqueritoId);
}
