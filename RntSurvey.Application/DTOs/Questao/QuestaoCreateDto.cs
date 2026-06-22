using RntSurvey.Domain.Enums;

namespace RntSurvey.Application.DTOs.Questao;

public class QuestaoCreateDto
{
    public int InqueritoId { get; set; }
    public int? GrupoQuestoesId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public TipoPergunta TipoPergunta { get; set; }
    public bool Obrigatoria { get; set; } = true;
    public List<OpcaoRespostaCreateDto> OpcoesResposta { get; set; } = new();

    // Configuração do gráfico para resultados
    public TipoGrafico TipoGrafico { get; set; } = TipoGrafico.Pizza;
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";
}
