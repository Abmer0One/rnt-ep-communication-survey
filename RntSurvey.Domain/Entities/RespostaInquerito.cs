namespace RntSurvey.Domain.Entities;

public class RespostaInquerito : BaseEntity
{
    public int InqueritoId { get; set; }
    public DateTime DataResposta { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public int? FichaFisicaId { get; set; }

    public Inquerito Inquerito { get; set; } = null!;
    public FichaFisica? FichaFisica { get; set; }
    public ICollection<RespostaDetalhe> RespostasDetalhe { get; set; } = new List<RespostaDetalhe>();
}
