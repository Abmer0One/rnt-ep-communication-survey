using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class RespostaFingerprintRepository : GenericRepository<RespostaFingerprint>, IRespostaFingerprintRepository
{
    public RespostaFingerprintRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExisteRespostaAsync(int inqueritoId, string fingerprint)
    {
        return await _dbSet.AnyAsync(r => r.InqueritoId == inqueritoId && r.Fingerprint == fingerprint);
    }

    public async Task<RespostaFingerprint?> GetByInqueritoAndFingerprintAsync(int inqueritoId, string fingerprint)
    {
        return await _dbSet
            .Include(r => r.Inquerito)
            .FirstOrDefaultAsync(r => r.InqueritoId == inqueritoId && r.Fingerprint == fingerprint);
    }

    public async Task<IEnumerable<RespostaFingerprint>> GetByInqueritoAsync(int inqueritoId)
    {
        return await _dbSet
            .Where(r => r.InqueritoId == inqueritoId)
            .OrderByDescending(r => r.DataResposta)
            .ToListAsync();
    }
}
