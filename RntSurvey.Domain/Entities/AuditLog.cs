using RntSurvey.Domain.Enums;

namespace RntSurvey.Domain.Entities;

public class AuditLog : BaseEntity
{
    public int? UsuarioId { get; set; }
    public AuditTipoAcao Acao { get; set; }
    public string Entidade { get; set; } = string.Empty; // Ex: "Inquerito", "Questao", "Usuario"
    public int? EntidadeId { get; set; }
    public string? Descricao { get; set; } // Descrição legível da ação
    public string? DadosAntigos { get; set; } // JSON dos dados antes da alteração
    public string? DadosNovos { get; set; } // JSON dos dados após a alteração
    public string? EnderecoIP { get; set; }
    public string? UserAgent { get; set; }
    public string? UserName { get; set; } // Nome do usuário para facilitar consultas

    public Usuario? Usuario { get; set; }
}
