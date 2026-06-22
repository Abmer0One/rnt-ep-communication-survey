using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IRespostaFingerprintRepository : IRepository<RespostaFingerprint>
{
    Task<bool> ExisteRespostaAsync(int inqueritoId, string fingerprint);
    Task<RespostaFingerprint?> GetByInqueritoAndFingerprintAsync(int inqueritoId, string fingerprint);
    Task<IEnumerable<RespostaFingerprint>> GetByInqueritoAsync(int inqueritoId);
}
