using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IRespostaInqueritoRepository : IRepository<RespostaInquerito>
{
    Task<IEnumerable<RespostaInquerito>> GetByInqueritoAsync(int inqueritoId);
    Task<int> CountByInqueritoAsync(int inqueritoId);
    Task<RespostaInquerito?> GetWithDetalhesAsync(int id);
    Task<bool> ExistsByInqueritoAsync(int inqueritoId);
}
