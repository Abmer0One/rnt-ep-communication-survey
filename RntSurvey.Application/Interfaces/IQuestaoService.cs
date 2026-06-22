using RntSurvey.Application.DTOs.Questao;

namespace RntSurvey.Application.Interfaces;

public interface IQuestaoService
{
    Task<IEnumerable<QuestaoDto>> GetByInqueritoAsync(int inqueritoId);
    Task<QuestaoDto?> GetByIdAsync(int id);
    Task<QuestaoDto> CreateAsync(QuestaoCreateDto dto);
    Task<QuestaoDto> UpdateAsync(int id, QuestaoCreateDto dto);
    Task DeleteAsync(int id);
    Task ReordenarAsync(int inqueritoId, int questaoId, int novaOrdem);
    Task<ConfiguracaoGraficoDto?> GetConfiguracaoGraficoAsync(int questaoId);
    Task<ConfiguracaoGraficoDto> ConfigurarGraficoAsync(int questaoId, ConfiguracaoGraficoDto dto);
}
