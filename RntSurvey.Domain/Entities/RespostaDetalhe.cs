namespace RntSurvey.Domain.Entities;

public class RespostaDetalhe : BaseEntity
{
    public int RespostaInqueritoId { get; set; }
    public int QuestaoId { get; set; }
    public string? ValorTexto { get; set; }
    public int? ValorNumerico { get; set; }
    public int? OpcaoRespostaId { get; set; }

    public RespostaInquerito RespostaInquerito { get; set; } = null!;
    public Questao Questao { get; set; } = null!;
    public OpcaoResposta? OpcaoResposta { get; set; }
}
