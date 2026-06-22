namespace RntSurvey.Application.DTOs.Resposta;

public class RespostaInqueritoDto
{
    public int Id { get; set; }
    public int InqueritoId { get; set; }
    public DateTime DataResposta { get; set; }
    public string? IpAddress { get; set; }
    public bool IsFichaFisica { get; set; }
    public List<RespostaDetalheDto> RespostasDetalhe { get; set; } = new();
}

public class RespostaDetalheDto
{
    public int Id { get; set; }
    public int QuestaoId { get; set; }
    public string QuestaoTexto { get; set; } = string.Empty;
    public string? ValorTexto { get; set; }
    public int? ValorNumerico { get; set; }
    public string? OpcaoRespostaTexto { get; set; }
}
