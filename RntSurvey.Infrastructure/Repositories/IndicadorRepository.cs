using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class IndicadorRepository : GenericRepository<Indicador>, IIndicadorRepository
{
    public IndicadorRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Indicador>> GetAtivosAsync()
    {
        return await _dbSet
            .Where(i => i.Ativo)
            .OrderBy(i => i.Nome)
            .ToListAsync();
    }

    public async Task<Indicador?> GetWithGruposAsync(int id)
    {
        return await _dbSet
            .Include(i => i.Grupos)
                .ThenInclude(g => g.Inquerito)
            .FirstOrDefaultAsync(i => i.Id == id);
    }
}
