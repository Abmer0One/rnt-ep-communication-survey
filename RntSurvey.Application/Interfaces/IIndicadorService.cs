using RntSurvey.Application.DTOs.Indicador;

namespace RntSurvey.Application.Interfaces;

public interface IIndicadorService
{
    Task<IEnumerable<IndicadorDto>> GetAllAsync();
    Task<IEnumerable<IndicadorDto>> GetAtivosAsync();
    Task<IndicadorDto?> GetByIdAsync(int id);
    Task<IndicadorDto> CreateAsync(IndicadorCreateDto dto);
    Task<IndicadorDto> UpdateAsync(int id, IndicadorUpdateDto dto);
    Task DeleteAsync(int id);
    Task AtivarDesativarAsync(int id);
}
