using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Entities;

public class Indicador : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? FormulaCalculo { get; set; }
    public bool Ativo { get; set; } = true;

    // Configuração do gráfico para resultados
    public TipoGrafico TipoGrafico { get; set; } = TipoGrafico.Barra;
    public string CorPrimaria { get; set; } = "#007bff";
    public string CorSecundaria { get; set; } = "#6c757d";

    public ICollection<GrupoQuestoes> Grupos { get; set; } = new List<GrupoQuestoes>();
}
