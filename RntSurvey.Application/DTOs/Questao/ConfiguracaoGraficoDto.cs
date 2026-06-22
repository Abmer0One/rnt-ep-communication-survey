using RntSurvey.Domain.Enums;

namespace RntSurvey.Application.DTOs.Questao;

public class ConfiguracaoGraficoDto
{
    public int Id { get; set; }
    public int QuestaoId { get; set; }
    public TipoGrafico TipoGrafico { get; set; }
    public string TipoGraficoNome { get; set; } = string.Empty;
    public string CorPrimaria { get; set; } = string.Empty;
    public string CorSecundaria { get; set; } = string.Empty;
}
