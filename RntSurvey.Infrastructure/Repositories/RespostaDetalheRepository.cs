using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class RespostaDetalheRepository : GenericRepository<RespostaDetalhe>, IRespostaDetalheRepository
{
    public RespostaDetalheRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<RespostaDetalhe>> GetByRespostaInqueritoAsync(int respostaInqueritoId)
    {
        return await _dbSet
            .Include(rd => rd.Questao)
            .Include(rd => rd.OpcaoResposta)
            .Where(rd => rd.RespostaInqueritoId == respostaInqueritoId)
            .ToListAsync();
    }

    public async Task<IEnumerable<RespostaDetalhe>> GetByQuestaoAsync(int questaoId)
    {
        return await _dbSet
            .Include(rd => rd.RespostaInquerito)
            .Include(rd => rd.OpcaoResposta)
            .Where(rd => rd.QuestaoId == questaoId)
            .ToListAsync();
    }
}
