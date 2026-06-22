using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class TokenAcessoPublicoRepository : GenericRepository<TokenAcessoPublico>, ITokenAcessoPublicoRepository
{
    public TokenAcessoPublicoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<TokenAcessoPublico?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(t => t.Inquerito)
            .FirstOrDefaultAsync(t => t.Token == token);
    }

    public async Task<IEnumerable<TokenAcessoPublico>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Where(t => t.InqueritoId == inqueritoId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> TokenExistsAsync(string token)
    {
        return await _dbSet.AnyAsync(t => t.Token == token);
    }

    public async Task IncrementarSubmissoesAsync(int tokenId)
    {
        var token = await _dbSet.FindAsync(tokenId);
        if (token != null)
        {
            token.SubmissoesAtuais++;
            token.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
