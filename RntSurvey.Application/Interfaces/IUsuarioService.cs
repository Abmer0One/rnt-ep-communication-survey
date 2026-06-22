using RntSurvey.Application.DTOs.Usuario;

namespace RntSurvey.Application.Interfaces;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<IEnumerable<UsuarioDto>> GetAtivosAsync();
    Task<UsuarioDto?> GetByIdAsync(int id);
    Task<UsuarioDto?> GetByUsernameAsync(string username);
    Task<UsuarioDto> CreateAsync(UsuarioCreateDto dto);
    Task<UsuarioDto> UpdateAsync(int id, UsuarioCreateDto dto);
    Task DeleteAsync(int id);
    Task<bool> UsuarioExisteAsync(string username);
}
