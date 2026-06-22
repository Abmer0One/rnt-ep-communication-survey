using RntSurvey.Application.DTOs.GrupoQuestoes;
using RntSurvey.Application.DTOs.Questao;

namespace RntSurvey.Application.DTOs.Inquerito;

public class InqueritoDetailDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string TextoBoasVindas { get; set; } = string.Empty;
    public string TextoEnquadramento { get; set; } = string.Empty;
    public int AreaId { get; set; }
    public string AreaNome { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string TokenPublico { get; set; } = string.Empty;
    public string LinkPublico { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool TemIndicadores { get; set; }
    public List<QuestaoDto> Questoes { get; set; } = new();
    public List<GrupoQuestoesDto> GruposIndicadores { get; set; } = new();
    public List<QuestaoDto> QuestoesIndependentes { get; set; } = new();
    public int TotalRespostas { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool UsuarioJaRespondeu { get; set; }
    public List<TokenAcessoPublicoDto> TokensAcessoPublico { get; set; } = new();
}
