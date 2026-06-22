using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IAreaRepository : IRepository<Area>
{
    Task<Area?> GetByCodigoAsync(string codigo);
    Task<IEnumerable<Area>> GetAtivasAsync();
}
