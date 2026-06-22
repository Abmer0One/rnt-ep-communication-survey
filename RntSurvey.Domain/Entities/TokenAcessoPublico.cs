namespace RntSurvey.Domain.Entities;

public class TokenAcessoPublico : BaseEntity
{
    public int InqueritoId { get; set; }
    public string Token { get; set; } = Guid.NewGuid().ToString("N");
    public int? MaximoSubmissoes { get; set; } // Null = ilimitado (link público padrão)
    public int SubmissoesAtuais { get; set; } = 0;
    public bool Ativo { get; set; } = true;
    public DateTime? DataExpiracao { get; set; }
    public string? Descricao { get; set; } // Ex: "Link para equipe RH"

    public Inquerito Inquerito { get; set; } = null!;
}
