using RntSurvey.Application.DTOs.GrupoQuestoes;
using RntSurvey.Application.DTOs.Inquerito;

namespace RntSurvey.Application.Interfaces;

public interface IInqueritoService
{
    Task<IEnumerable<InqueritoDto>> GetAllAsync();
    Task<IEnumerable<InqueritoDto>> GetByAreaAsync(int areaId);
    Task<IEnumerable<InqueritoDto>> GetAtivosAsync();
    Task<InqueritoDto?> GetByIdAsync(int id);
    Task<InqueritoDetailDto?> GetByIdWithDetailsAsync(int id, int? usuarioId = null);
    Task<InqueritoDetailDto?> GetByTokenAsync(string token);
    Task<InqueritoDto> CreateAsync(InqueritoCreateDto dto, int userId);
    Task<InqueritoDto> UpdateAsync(int id, InqueritoUpdateDto dto);
    Task DeleteAsync(int id);
    Task<bool> TokenExisteAsync(string token);
    Task<bool> IsAtivoAsync(int id);

    // Métodos para indicadores
    Task<IEnumerable<GrupoQuestoesDto>> GetGruposIndicadoresAsync(int inqueritoId);
    Task<GrupoQuestoesDto> AdicionarIndicadorAsync(int inqueritoId, int indicadorId);
    Task RemoverIndicadorAsync(int grupoId);
    Task ReordenarIndicadoresAsync(int inqueritoId, List<int> novaOrdem);
    Task ReordenarIndicadoresComPosicoesAsync(int inqueritoId, Dictionary<int, int> posicoes);
    Task AtivarIndicadoresAsync(int inqueritoId, bool ativar);

    // Métodos para ordenação
    Task ReordenarQuestoesAsync(int inqueritoId, List<int> novaOrdem);
    Task ReordenarQuestoesComPosicoesAsync(int inqueritoId, Dictionary<int, int> posicoes);
}
