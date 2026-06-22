using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class GrupoQuestoesRepository : GenericRepository<GrupoQuestoes>, IGrupoQuestoesRepository
{
    public GrupoQuestoesRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<GrupoQuestoes>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Include(g => g.Indicador)
            .Include(g => g.Questoes)
                .ThenInclude(q => q.OpcoesResposta)
            .Where(g => g.InqueritoId == inqueritoId)
            .OrderBy(g => g.Ordem)
            .ToListAsync();
    }

    public async Task<GrupoQuestoes?> GetWithQuestoesAsync(int id)
    {
        return await _dbSet
            .Include(g => g.Indicador)
            .Include(g => g.Inquerito)
            .Include(g => g.Questoes)
                .ThenInclude(q => q.OpcoesResposta.OrderBy(o => o.Ordem))
            .Include(g => g.Questoes)
                .ThenInclude(q => q.ConfiguracaoGrafico)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<int> GetMaxOrdemAsync(int inqueritoId)
    {
        return await _dbSet
            .Where(g => g.InqueritoId == inqueritoId)
            .MaxAsync(g => (int?)g.Ordem) ?? 0;
    }
}
