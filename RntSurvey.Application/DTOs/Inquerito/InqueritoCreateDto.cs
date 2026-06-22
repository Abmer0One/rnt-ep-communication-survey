namespace RntSurvey.Application.DTOs.Inquerito;

public class InqueritoCreateDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string TextoBoasVindas { get; set; } = string.Empty;
    public string TextoEnquadramento { get; set; } = string.Empty;
    public int AreaId { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int? TotalDestinatariosEsperados { get; set; }
}
