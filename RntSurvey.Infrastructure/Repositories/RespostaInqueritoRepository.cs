using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class RespostaInqueritoRepository : GenericRepository<RespostaInquerito>, IRespostaInqueritoRepository
{
    public RespostaInqueritoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<RespostaInquerito>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Include(r => r.RespostasDetalhe)
                .ThenInclude(rd => rd.Questao)
            .Include(r => r.RespostasDetalhe)
                .ThenInclude(rd => rd.OpcaoResposta)
            .Where(r => r.InqueritoId == inqueritoId)
            .OrderByDescending(r => r.DataResposta)
            .ToListAsync();
    }

    public async Task<int> CountByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet.CountAsync(r => r.InqueritoId == inqueritoId);
    }

    public async Task<RespostaInquerito?> GetWithDetalhesAsync(int id)
    {
        return await _dbSet
            .Include(r => r.RespostasDetalhe)
                .ThenInclude(rd => rd.Questao)
            .Include(r => r.RespostasDetalhe)
                .ThenInclude(rd => rd.OpcaoResposta)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> ExistsByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet.AnyAsync(r => r.InqueritoId == inqueritoId);
    }
}
