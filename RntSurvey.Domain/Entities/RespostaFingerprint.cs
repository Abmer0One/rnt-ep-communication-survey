namespace RntSurvey.Domain.Entities;

public class RespostaFingerprint : BaseEntity
{
    public int InqueritoId { get; set; }
    public string Fingerprint { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public DateTime DataResposta { get; set; }
    public int? RespostaInqueritoId { get; set; }

    public Inquerito Inquerito { get; set; } = null!;
    public RespostaInquerito? RespostaInquerito { get; set; }
}
