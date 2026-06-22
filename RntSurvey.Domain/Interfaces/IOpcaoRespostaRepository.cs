using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IOpcaoRespostaRepository : IRepository<OpcaoResposta>
{
    Task<IEnumerable<OpcaoResposta>> GetByQuestaoAsync(int questaoId);
    Task<int> GetMaxOrdemAsync(int questaoId);
}
