using RntSurvey.Domain.Entities;

namespace RntSurvey.Domain.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByUsernameAsync(string username);
    Task<Usuario?> GetByEmailAsync(string email);
    Task<IEnumerable<Usuario>> GetByAreaAsync(int areaId);
    Task<IEnumerable<Usuario>> GetAtivosAsync();
}
