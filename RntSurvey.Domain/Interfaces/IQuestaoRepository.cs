using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IQuestaoRepository : IRepository<Questao>
{
    Task<IEnumerable<Questao>> GetByInqueritoAsync(int inqueritoId);
    Task<Questao?> GetWithOpcoesAsync(int id);
    Task<int> GetMaxOrdemAsync(int inqueritoId);
    Task ReordenarAsync(int inqueritoId, int questaoId, int novaOrdem);
}
