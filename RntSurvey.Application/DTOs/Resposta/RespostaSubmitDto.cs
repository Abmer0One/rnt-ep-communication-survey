namespace RntSurvey.Application.DTOs.Resposta;

public class RespostaSubmitDto
{
    public string TokenInquerito { get; set; } = string.Empty;
    public List<RespostaQuestaoDto> Respostas { get; set; } = new();
    public string? Fingerprint { get; set; }
}

public class RespostaQuestaoDto
{
    public int QuestaoId { get; set; }
    public string? ValorTexto { get; set; }
    public int? ValorNumerico { get; set; }
    public int? OpcaoRespostaId { get; set; }
    public List<int>? OpcoesSelecionadas { get; set; }
}
