using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface ITokenAcessoPublicoRepository : IRepository<TokenAcessoPublico>
{
    Task<TokenAcessoPublico?> GetByTokenAsync(string token);
    Task<IEnumerable<TokenAcessoPublico>> GetByInqueritoAsync(int inqueritoId);
    Task<bool> TokenExistsAsync(string token);
    Task IncrementarSubmissoesAsync(int tokenId);
}
