namespace RntSurvey.Application.DTOs.Area;

public class AreaCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int TotalColaboradores { get; set; } = 0;
}
