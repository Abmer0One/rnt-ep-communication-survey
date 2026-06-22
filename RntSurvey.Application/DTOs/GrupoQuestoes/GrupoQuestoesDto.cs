using RntSurvey.Application.DTOs.Questao;

namespace RntSurvey.Application.DTOs.GrupoQuestoes;

public class GrupoQuestoesDto
{
    public int Id { get; set; }
    public int InqueritoId { get; set; }
    public int IndicadorId { get; set; }
    public string IndicadorNome { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public string? TituloPersonalizado { get; set; }
    public int TotalQuestoes { get; set; }
    public List<QuestaoDto> Questoes { get; set; } = new();
}

public class GrupoQuestoesCreateDto
{
    public int InqueritoId { get; set; }
    public int IndicadorId { get; set; }
    public string? TituloPersonalizado { get; set; }
}

public class GrupoQuestoesUpdateDto
{
    public int Id { get; set; }
    public string? TituloPersonalizado { get; set; }
    public int Ordem { get; set; }
}

public class ReordenarGrupoDto
{
    public int Id { get; set; }
    public int NovaOrdem { get; set; }
}
