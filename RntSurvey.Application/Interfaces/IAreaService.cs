using RntSurvey.Application.DTOs.Area;

namespace RntSurvey.Application.Interfaces;

public interface IAreaService
{
    Task<IEnumerable<AreaDto>> GetAllAsync();
    Task<IEnumerable<AreaDto>> GetAtivasAsync();
    Task<AreaDto?> GetByIdAsync(int id);
    Task<AreaDto?> GetByCodigoAsync(string codigo);
    Task<AreaDto> CreateAsync(AreaCreateDto dto);
    Task<AreaDto> UpdateAsync(AreaUpdateDto dto);
    Task DeleteAsync(int id);
}
