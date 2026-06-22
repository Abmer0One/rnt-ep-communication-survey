namespace RntSurvey.Domain.Entities;

public class OpcaoResposta : BaseEntity
{
    public int QuestaoId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public int? ValorNumerico { get; set; }
    public int Ordem { get; set; }

    public Questao Questao { get; set; } = null!;
    public ICollection<RespostaDetalhe> RespostasDetalhe { get; set; } = new List<RespostaDetalhe>();
}
