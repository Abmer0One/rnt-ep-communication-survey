using RntSurvey.Domain.Enums;

namespace RntSurvey.Application.DTOs.Usuario;

public class UsuarioDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public int? AreaId { get; set; }
    public string? AreaNome { get; set; }
    public bool Ativo { get; set; }
    public DateTime CreatedAt { get; set; }
}
