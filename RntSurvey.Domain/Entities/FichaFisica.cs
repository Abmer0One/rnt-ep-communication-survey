namespace RntSurvey.Domain.Entities;

public class FichaFisica : BaseEntity
{
    public int InqueritoId { get; set; }
    public string CodigoUnico { get; set; } = string.Empty; // Código único da ficha (ex: A-001)
    public int? AreaId { get; set; }
    public string? QRCode { get; set; }
    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;
    public DateTime? DataPreenchimento { get; set; }
    public bool Preenchida { get; set; } = false;
    
    // Campos para ficha física recebida
    public byte[]? PdfPreenchido { get; set; } // Scan da ficha preenchida
    public DateTime? DataRecebimento { get; set; }
    public string? RecebidoPor { get; set; } // Nome do gestor que recebeu
    public bool RespostasTranscritas { get; set; } = false;
    public int? RespostaInqueritoId { get; set; } // Link para resposta transcrita

    public Inquerito Inquerito { get; set; } = null!;
    public Area? Area { get; set; }
    public RespostaInquerito? RespostaInquerito { get; set; }
}
