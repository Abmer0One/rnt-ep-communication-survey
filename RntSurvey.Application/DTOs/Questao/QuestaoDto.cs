using RntSurvey.Domain.Enums;

namespace RntSurvey.Application.DTOs.Questao;

public class QuestaoDto
{
    public int Id { get; set; }
    public int InqueritoId { get; set; }
    public int? GrupoQuestoesId { get; set; }
    public string? GrupoQuestoesNome { get; set; }
    public string Texto { get; set; } = string.Empty;
    public TipoPergunta TipoPergunta { get; set; }
    public string TipoPerguntaNome { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public int? OrdemGlobal { get; set; }
    public bool Obrigatoria { get; set; }
    public List<OpcaoRespostaDto> OpcoesResposta { get; set; } = new();
    public ConfiguracaoGraficoDto? ConfiguracaoGrafico { get; set; }
}
