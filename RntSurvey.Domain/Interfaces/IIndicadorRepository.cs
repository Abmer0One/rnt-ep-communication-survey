using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IIndicadorRepository : IRepository<Indicador>
{
    Task<IEnumerable<Indicador>> GetAtivosAsync();
    Task<Indicador?> GetWithGruposAsync(int id);
}
