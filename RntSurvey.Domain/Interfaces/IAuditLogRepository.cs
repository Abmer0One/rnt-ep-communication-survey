using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Interfaces;

public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task<IEnumerable<AuditLog>> GetByUsuarioAsync(int usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null);
    Task<IEnumerable<AuditLog>> GetByEntidadeAsync(string entidade, int? entidadeId = null);
    Task<IEnumerable<AuditLog>> GetByAcaoAsync(AuditTipoAcao acao, DateTime? dataInicio = null, DateTime? dataFim = null);
    Task<IEnumerable<AuditLog>> GetRecentesAsync(int quantidade = 100);
    Task<AuditLog> RegistrarAsync(AuditLog auditLog);
}
