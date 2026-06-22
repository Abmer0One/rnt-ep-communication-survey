namespace RntSurvey.Application.DTOs.Usuario;

public class AdUserInfoDto
{
    public string Username { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Departamento { get; set; }
}
