namespace RntSurvey.Application.DTOs.Indicador;

public class IndicadorResultadoDto
{
    public int IndicadorId { get; set; }
    public string IndicadorNome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? FormulaCalculo { get; set; }

    // Configuração do gráfico
    public int TipoGrafico { get; set; }
    public string TipoGraficoNome { get; set; } = string.Empty;
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";

    // Dados calculados
    public decimal? ValorCalculado { get; set; }
    public decimal? ValorMaximo { get; set; }
    public decimal? Percentual { get; set; }
    public int TotalRespostas { get; set; }

    // Dados para o gráfico
    public List<DadoGraficoIndicador> DadosGrafico { get; set; } = new();
    public List<ResumoQuestaoIndicador> Questoes { get; set; } = new();
}

public class DadoGraficoIndicador
{
    public string Label { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Cor { get; set; }
}

public class ResumoQuestaoIndicador
{
    public int QuestaoId { get; set; }
    public string QuestaoTexto { get; set; } = string.Empty;
    public decimal MediaRespostas { get; set; }
    public int TotalRespostas { get; set; }
    public List<ResumoOpcaoIndicador> Opcoes { get; set; } = new();
}

public class ResumoOpcaoIndicador
{
    public string OpcaoTexto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Percentual { get; set; }
}
