namespace RntSurvey.Domain.Entities;

public class Inquerito : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string TextoBoasVindas { get; set; } = string.Empty;
    public string TextoEnquadramento { get; set; } = string.Empty;
    public int AreaId { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string TokenPublico { get; set; } = Guid.NewGuid().ToString("N");
    public bool Ativo { get; set; } = true;
    public bool TemIndicadores { get; set; } = false;
    public int? TotalDestinatariosEsperados { get; set; }
    public int CreatedBy { get; set; }

    public Area Area { get; set; } = null!;
    public Usuario CriadoPor { get; set; } = null!;
    public ICollection<Questao> Questoes { get; set; } = new List<Questao>();
    public ICollection<GrupoQuestoes> GruposIndicadores { get; set; } = new List<GrupoQuestoes>();
    public ICollection<RespostaInquerito> Respostas { get; set; } = new List<RespostaInquerito>();
    public ICollection<FichaFisica> FichasFisicas { get; set; } = new List<FichaFisica>();
    public ICollection<TokenAcessoPublico> TokensAcesso { get; set; } = new List<TokenAcessoPublico>();
}
