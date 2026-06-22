namespace RntSurvey.Application.DTOs.Audit;

public class AuditLogDto
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string AcaoNome { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    public int? EntidadeId { get; set; }
    public string? Descricao { get; set; }
    public string? EnderecoIP { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuditLogFilterDto
{
    public int? UsuarioId { get; set; }
    public string? Entidade { get; set; }
    public int? EntidadeId { get; set; }
    public int? Acao { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
}
