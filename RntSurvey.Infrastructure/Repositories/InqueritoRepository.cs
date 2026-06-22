using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class InqueritoRepository : GenericRepository<Inquerito>, IInqueritoRepository
{
    public InqueritoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Inquerito?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(i => i.Area)
            .Include(i => i.GruposIndicadores)
                .ThenInclude(g => g.Indicador)
            .Include(i => i.GruposIndicadores)
                .ThenInclude(g => g.Questoes)
                    .ThenInclude(q => q.OpcoesResposta)
            .Include(i => i.Questoes)
                .ThenInclude(q => q.OpcoesResposta)
            .FirstOrDefaultAsync(i => i.TokenPublico == token);
    }

    public override async Task<IEnumerable<Inquerito>> GetAllAsync()
    {
        return await _dbSet
            .Include(i => i.Area)
            .Include(i => i.Respostas)
            .Include(i => i.Questoes)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inquerito>> GetByAreaAsync(int areaId)
    {
        return await _dbSet
            .Include(i => i.Area)
            .Include(i => i.Respostas)
            .Include(i => i.Questoes)
            .Where(i => i.AreaId == areaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inquerito>> GetAtivosAsync()
    {
        return await _dbSet
            .Include(i => i.Area)
            .Include(i => i.Respostas)
            .Include(i => i.Questoes)
            .Where(i => i.Ativo && i.DataInicio <= DateTime.UtcNow && i.DataFim >= DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inquerito>> GetByAreaAndPeriodoAsync(int areaId, DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Include(i => i.Area)
            .Where(i => i.AreaId == areaId && i.DataInicio >= dataInicio && i.DataFim <= dataFim)
            .ToListAsync();
    }

    public async Task<Inquerito?> GetWithQuestoesAsync(int id)
    {
        return await _dbSet
            .Include(i => i.Area)
            .Include(i => i.GruposIndicadores)
                .ThenInclude(g => g.Indicador)
            .Include(i => i.GruposIndicadores)
                .ThenInclude(g => g.Questoes)
                    .ThenInclude(q => q.OpcoesResposta)
            .Include(i => i.Questoes)
                .ThenInclude(q => q.OpcoesResposta)
            .Include(i => i.Questoes)
                .ThenInclude(q => q.ConfiguracaoGrafico)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<bool> TokenExisteAsync(string token)
    {
        return await _dbSet.AnyAsync(i => i.TokenPublico == token);
    }
}
