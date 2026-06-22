using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Entities;

public class Questao : BaseEntity
{
    public int InqueritoId { get; set; }
    public int? GrupoQuestoesId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public TipoPergunta TipoPergunta { get; set; }
    public int Ordem { get; set; }
    public int? OrdemGlobal { get; set; } // Ordem quando misturada com indicadores
    public bool Obrigatoria { get; set; } = true;

    public Inquerito Inquerito { get; set; } = null!;
    public GrupoQuestoes? GrupoQuestoes { get; set; }
    public ICollection<OpcaoResposta> OpcoesResposta { get; set; } = new List<OpcaoResposta>();
    public ConfiguracaoGrafico? ConfiguracaoGrafico { get; set; }
    public ICollection<RespostaDetalhe> RespostasDetalhe { get; set; } = new List<RespostaDetalhe>();
}
