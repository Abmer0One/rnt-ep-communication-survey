using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IFichaFisicaRepository : IRepository<FichaFisica>
{
    Task<FichaFisica?> GetByCodigoUnicoAsync(string codigo);
    Task<IEnumerable<FichaFisica>> GetByInqueritoAsync(int inqueritoId);
    Task<IEnumerable<FichaFisica>> GetByInqueritoAndAreaAsync(int inqueritoId, int areaId);
    Task<int> CountPreenchidasByInqueritoAsync(int inqueritoId);
}
