namespace RntSurvey.Application.DTOs.Area;

public class AreaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativa { get; set; }
    public int TotalColaboradores { get; set; }
    public DateTime CreatedAt { get; set; }
}
