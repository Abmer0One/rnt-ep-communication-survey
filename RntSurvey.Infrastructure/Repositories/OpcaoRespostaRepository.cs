using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class OpcaoRespostaRepository : GenericRepository<OpcaoResposta>, IOpcaoRespostaRepository
{
    public OpcaoRespostaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OpcaoResposta>> GetByQuestaoAsync(int questaoId)
    {
        return await _dbSet
            .Where(o => o.QuestaoId == questaoId)
            .OrderBy(o => o.Ordem)
            .ToListAsync();
    }

    public async Task<int> GetMaxOrdemAsync(int questaoId)
    {
        return await _dbSet
            .Where(o => o.QuestaoId == questaoId)
            .MaxAsync(o => (int?)o.Ordem) ?? 0;
    }
}
