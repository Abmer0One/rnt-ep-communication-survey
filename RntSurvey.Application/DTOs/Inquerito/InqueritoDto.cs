namespace RntSurvey.Application.DTOs.Inquerito;

public class InqueritoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string TextoBoasVindas { get; set; } = string.Empty;
    public string TextoEnquadramento { get; set; } = string.Empty;
    public int AreaId { get; set; }
    public string AreaNome { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string TokenPublico { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool TemIndicadores { get; set; }
    public int? TotalDestinatariosEsperados { get; set; }
    public int TotalQuestoes { get; set; }
    public int TotalRespostas { get; set; }
    public DateTime CreatedAt { get; set; }
}
