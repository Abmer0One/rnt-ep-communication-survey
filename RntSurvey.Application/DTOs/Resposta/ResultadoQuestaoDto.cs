namespace RntSurvey.Application.DTOs.Resposta;

public class ResultadoQuestaoDto
{
    public int QuestaoId { get; set; }
    public string QuestaoTexto { get; set; } = string.Empty;
    public string TipoPergunta { get; set; } = string.Empty;
    public int TotalRespostas { get; set; }
    public List<ResumoOpcaoDto> ResumoOpcoes { get; set; } = new();
    public List<RespostaTextoDto>? RespostasTexto { get; set; }
    
    // Configuração do gráfico
    public int TipoGrafico { get; set; } = 1;
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";
}

public class ResumoOpcaoDto
{
    public int OpcaoId { get; set; }
    public string OpcaoTexto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public double Percentagem { get; set; }
}

public class RespostaTextoDto
{
    public string Texto { get; set; } = string.Empty;
    public DateTime DataResposta { get; set; }
}
