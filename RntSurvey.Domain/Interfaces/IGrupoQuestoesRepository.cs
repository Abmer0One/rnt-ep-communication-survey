using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IGrupoQuestoesRepository : IRepository<GrupoQuestoes>
{
    Task<IEnumerable<GrupoQuestoes>> GetByInqueritoAsync(int inqueritoId);
    Task<GrupoQuestoes?> GetWithQuestoesAsync(int id);
    Task<int> GetMaxOrdemAsync(int inqueritoId);
}
