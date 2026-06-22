using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class QuestaoRepository : GenericRepository<Questao>, IQuestaoRepository
{
    public QuestaoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Questao>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Where(q => q.InqueritoId == inqueritoId)
            .OrderBy(q => q.Ordem)
            .ToListAsync();
    }

    public async Task<Questao?> GetWithOpcoesAsync(int id)
    {
        return await _dbSet
            .Include(q => q.OpcoesResposta.OrderBy(o => o.Ordem))
            .Include(q => q.ConfiguracaoGrafico)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<int> GetMaxOrdemAsync(int inqueritoId)
    {
        return await _dbSet
            .Where(q => q.InqueritoId == inqueritoId)
            .MaxAsync(q => (int?)q.Ordem) ?? 0;
    }

    public async Task ReordenarAsync(int inqueritoId, int questaoId, int novaOrdem)
    {
        var questao = await _dbSet.FindAsync(questaoId);
        if (questao == null) return;

        var questoes = await _dbSet
            .Where(q => q.InqueritoId == inqueritoId)
            .OrderBy(q => q.Ordem)
            .ToListAsync();

        questoes.Remove(questao);
        questoes.Insert(novaOrdem - 1, questao);

        for (int i = 0; i < questoes.Count; i++)
        {
            questoes[i].Ordem = i + 1;
        }
    }
}
