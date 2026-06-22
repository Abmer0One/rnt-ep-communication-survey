namespace RntSurvey.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(int? areaId = null);
    Task<IEnumerable<InqueritoResumoDto>> GetInqueritosResumoAsync(int? areaId = null);
}

public class DashboardDto
{
    public int TotalInqueritos { get; set; }
    public int InqueritosAtivos { get; set; }
    public int TotalRespostas { get; set; }
    public double TaxaParticipacao { get; set; }
    public int TotalQuestoes { get; set; }
    public int TotalFichasFisicas { get; set; }
    public int FichasPreenchidas { get; set; }
}

public class InqueritoResumoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string AreaNome { get; set; } = string.Empty;
    public int TotalRespostas { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public bool Ativo { get; set; }
}
