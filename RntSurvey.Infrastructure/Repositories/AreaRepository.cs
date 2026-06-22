using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class AreaRepository : GenericRepository<Area>, IAreaRepository
{
    public AreaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Area?> GetByCodigoAsync(string codigo)
    {
        return await _dbSet.FirstOrDefaultAsync(a => a.Codigo == codigo);
    }

    public async Task<IEnumerable<Area>> GetAtivasAsync()
    {
        return await _dbSet.Where(a => a.Ativa).ToListAsync();
    }
}
