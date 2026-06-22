using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Entities;

public class ConfiguracaoGrafico : BaseEntity
{
    public int QuestaoId { get; set; }
    public TipoGrafico TipoGrafico { get; set; }
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";

    public Questao Questao { get; set; } = null!;
}
