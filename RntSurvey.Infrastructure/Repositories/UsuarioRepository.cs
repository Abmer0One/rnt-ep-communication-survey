using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> GetByUsernameAsync(string username)
    {
        return await _dbSet
            .Include(u => u.Area)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Area)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<Usuario>> GetByAreaAsync(int areaId)
    {
        return await _dbSet
            .Include(u => u.Area)
            .Where(u => u.AreaId == areaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Usuario>> GetAtivosAsync()
    {
        return await _dbSet
            .Include(u => u.Area)
            .Where(u => u.Ativo)
            .ToListAsync();
    }
}
