using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class FichaFisicaRepository : GenericRepository<FichaFisica>, IFichaFisicaRepository
{
    public FichaFisicaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<FichaFisica?> GetByCodigoUnicoAsync(string codigo)
    {
        return await _dbSet
            .Include(f => f.Inquerito)
            .Include(f => f.Area)
            .FirstOrDefaultAsync(f => f.CodigoUnico == codigo);
    }

    public async Task<IEnumerable<FichaFisica>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Include(f => f.Area)
            .Where(f => f.InqueritoId == inqueritoId)
            .OrderByDescending(f => f.DataGeracao)
            .ToListAsync();
    }

    public async Task<IEnumerable<FichaFisica>> GetByInqueritoAndAreaAsync(int inqueritoId, int areaId)
    {
        return await _dbSet
            .Include(f => f.Area)
            .Where(f => f.InqueritoId == inqueritoId && f.AreaId == areaId)
            .OrderByDescending(f => f.DataGeracao)
            .ToListAsync();
    }

    public async Task<int> CountPreenchidasByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet.CountAsync(f => f.InqueritoId == inqueritoId && f.Preenchida);
    }
}
