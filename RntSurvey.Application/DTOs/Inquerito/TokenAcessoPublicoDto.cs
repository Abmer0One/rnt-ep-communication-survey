namespace RntSurvey.Application.DTOs.Inquerito;

public class TokenAcessoPublicoDto
{
    public int Id { get; set; }
    public int InqueritoId { get; set; }
    public string Token { get; set; } = string.Empty;
    public int? MaximoSubmissoes { get; set; }
    public int SubmissoesAtuais { get; set; }
    public bool Ativo { get; set; }
    public DateTime? DataExpiracao { get; set; }
    public string? Descricao { get; set; }
    public string LinkPublico => $"/survey/{Token}";
    public DateTime CreatedAt { get; set; }
}

public class TokenAcessoPublicoCreateDto
{
    public int InqueritoId { get; set; }
    public int? MaximoSubmissoes { get; set; }
    public DateTime? DataExpiracao { get; set; }
    public string? Descricao { get; set; }
}
