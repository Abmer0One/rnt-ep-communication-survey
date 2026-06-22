using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IRespostaDetalheRepository : IRepository<RespostaDetalhe>
{
    Task<IEnumerable<RespostaDetalhe>> GetByRespostaInqueritoAsync(int respostaInqueritoId);
    Task<IEnumerable<RespostaDetalhe>> GetByQuestaoAsync(int questaoId);
}
