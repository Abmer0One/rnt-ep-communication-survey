namespace RntSurvey.Domain.Entities;

public class GrupoQuestoes : BaseEntity
{
    public int InqueritoId { get; set; }
    public int IndicadorId { get; set; }
    public int Ordem { get; set; } = 0;
    public string? TituloPersonalizado { get; set; }

    public Inquerito Inquerito { get; set; } = null!;
    public Indicador Indicador { get; set; } = null!;
    public ICollection<Questao> Questoes { get; set; } = new List<Questao>();
}
