namespace RntSurvey.Application.DTOs.Questao;

public class OpcaoRespostaDto
{
    public int Id { get; set; }
    public int QuestaoId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public int? ValorNumerico { get; set; }
    public int Ordem { get; set; }
}
