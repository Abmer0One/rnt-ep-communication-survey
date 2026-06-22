namespace RntSurvey.Application.DTOs;

public class EstatisticaFichasAreaDto
{
    public int AreaId { get; set; }
    public string AreaNome { get; set; } = string.Empty;
    public string AreaCodigo { get; set; } = string.Empty;
    public int TotalColaboradores { get; set; }
    public int TotalFichasGeradas { get; set; }
    public int FichasRecebidas { get; set; }
    public int FichasTranscritas { get; set; }
    public decimal TaxaParticipacao { get; set; }
}
