namespace RntSurvey.Application.DTOs.Indicador;

public class IndicadorDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? FormulaCalculo { get; set; }
    public bool Ativo { get; set; }
    public int TotalGrupos { get; set; }

    // Configuração do gráfico
    public int TipoGrafico { get; set; }
    public string TipoGraficoNome { get; set; } = string.Empty;
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";
}

public class IndicadorCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? FormulaCalculo { get; set; }
}

public class IndicadorUpdateDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? FormulaCalculo { get; set; }
    public bool Ativo { get; set; }

    // Configuração do gráfico
    public int TipoGrafico { get; set; }
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";
}
