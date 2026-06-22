using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class ConfiguracaoGraficoRepository : GenericRepository<ConfiguracaoGrafico>, IConfiguracaoGraficoRepository
{
    public ConfiguracaoGraficoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<ConfiguracaoGrafico?> GetByQuestaoAsync(int questaoId)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.QuestaoId == questaoId);
    }
}
