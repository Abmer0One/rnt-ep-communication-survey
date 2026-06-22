using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IInqueritoRepository : IRepository<Inquerito>
{
    Task<Inquerito?> GetByTokenAsync(string token);
    Task<IEnumerable<Inquerito>> GetByAreaAsync(int areaId);
    Task<IEnumerable<Inquerito>> GetAtivosAsync();
    Task<IEnumerable<Inquerito>> GetByAreaAndPeriodoAsync(int areaId, DateTime dataInicio, DateTime dataFim);
    Task<Inquerito?> GetWithQuestoesAsync(int id);
    Task<bool> TokenExisteAsync(string token);
}
