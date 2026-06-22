using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Enums;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AuditLog>> GetByUsuarioAsync(int usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        var query = _dbSet
            .Include(a => a.Usuario)
            .Where(a => a.UsuarioId == usuarioId);

        if (dataInicio.HasValue)
            query = query.Where(a => a.CreatedAt >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(a => a.CreatedAt <= dataFim.Value);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetByEntidadeAsync(string entidade, int? entidadeId = null)
    {
        var query = _dbSet
            .Include(a => a.Usuario)
            .Where(a => a.Entidade == entidade);

        if (entidadeId.HasValue)
            query = query.Where(a => a.EntidadeId == entidadeId.Value);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetByAcaoAsync(AuditTipoAcao acao, DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        var query = _dbSet
            .Include(a => a.Usuario)
            .Where(a => a.Acao == acao);

        if (dataInicio.HasValue)
            query = query.Where(a => a.CreatedAt >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(a => a.CreatedAt <= dataFim.Value);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetRecentesAsync(int quantidade = 100)
    {
        return await _dbSet
            .Include(a => a.Usuario)
            .OrderByDescending(a => a.CreatedAt)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<AuditLog> RegistrarAsync(AuditLog auditLog)
    {
        auditLog.CreatedAt = DateTime.UtcNow;
        await _dbSet.AddAsync(auditLog);
        await _context.SaveChangesAsync();
        return auditLog;
    }
}
