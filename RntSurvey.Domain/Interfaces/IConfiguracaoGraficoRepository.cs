using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IConfiguracaoGraficoRepository : IRepository<ConfiguracaoGrafico>
{
    Task<ConfiguracaoGrafico?> GetByQuestaoAsync(int questaoId);
}
