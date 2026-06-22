using AutoMapper;
using RntSurvey.Application.DTOs.Area;
using RntSurvey.Application.DTOs.GrupoQuestoes;
using RntSurvey.Application.DTOs.Indicador;
using RntSurvey.Application.DTOs.Inquerito;
using RntSurvey.Application.DTOs.Questao;
using RntSurvey.Application.DTOs.Resposta;
using RntSurvey.Application.DTOs.Usuario;
using RntSurvey.Domain.Entities;

namespace RntSurvey.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Area
        CreateMap<Area, AreaDto>();
        CreateMap<AreaCreateDto, Area>();
        CreateMap<AreaUpdateDto, Area>();

        // Usuario
        CreateMap<Usuario, UsuarioDto>()
            .ForMember(dest => dest.AreaNome, opt => opt.MapFrom(src => src.Area != null ? src.Area.Nome : null));
        CreateMap<UsuarioCreateDto, Usuario>();

        // Inquerito
        CreateMap<Inquerito, InqueritoDto>()
            .ForMember(dest => dest.AreaNome, opt => opt.MapFrom(src => src.Area.Nome))
            .ForMember(dest => dest.TotalQuestoes, opt => opt.MapFrom(src => src.Questoes.Count))
            .ForMember(dest => dest.TotalRespostas, opt => opt.MapFrom(src => src.Respostas.Count));

        CreateMap<Inquerito, InqueritoDetailDto>()
            .ForMember(dest => dest.AreaNome, opt => opt.MapFrom(src => src.Area.Nome))
            .ForMember(dest => dest.TotalRespostas, opt => opt.MapFrom(src => src.Respostas.Count))
            .ForMember(dest => dest.LinkPublico, opt => opt.MapFrom(src => $"/survey/{src.TokenPublico}"))
            .ForMember(dest => dest.GruposIndicadores, opt => opt.MapFrom(src => src.GruposIndicadores.OrderBy(g => g.Ordem)))
            .ForMember(dest => dest.Questoes, opt => opt.MapFrom(src => src.Questoes.OrderBy(q => q.OrdemGlobal ?? q.Ordem + 1000)))
            .ForMember(dest => dest.QuestoesIndependentes, opt => opt.MapFrom(src => src.Questoes.Where(q => q.GrupoQuestoesId == null).OrderBy(q => q.OrdemGlobal ?? q.Ordem + 1000)));

        CreateMap<InqueritoCreateDto, Inquerito>();
        CreateMap<InqueritoUpdateDto, Inquerito>();

        // Questao
        CreateMap<Questao, QuestaoDto>()
            .ForMember(dest => dest.TipoPerguntaNome, opt => opt.MapFrom(src => src.TipoPergunta.ToString()))
            .ForMember(dest => dest.OrdemGlobal, opt => opt.MapFrom(src => src.OrdemGlobal));
        CreateMap<QuestaoCreateDto, Questao>()
            .ForMember(dest => dest.OpcoesResposta, opt => opt.Ignore())
            .ForMember(dest => dest.ConfiguracaoGrafico, opt => opt.Ignore())
            .ForMember(dest => dest.Ordem, opt => opt.Ignore());

        // OpcaoResposta
        CreateMap<OpcaoResposta, OpcaoRespostaDto>();
        CreateMap<OpcaoRespostaCreateDto, OpcaoResposta>();

        // ConfiguracaoGrafico
        CreateMap<ConfiguracaoGrafico, ConfiguracaoGraficoDto>()
            .ForMember(dest => dest.TipoGraficoNome, opt => opt.MapFrom(src => src.TipoGrafico.ToString()));
        CreateMap<ConfiguracaoGraficoDto, ConfiguracaoGrafico>();

        // Indicador
        CreateMap<Indicador, IndicadorDto>()
            .ForMember(dest => dest.TotalGrupos, opt => opt.MapFrom(src => src.Grupos.Count))
            .ForMember(dest => dest.TipoGraficoNome, opt => opt.MapFrom(src => src.TipoGrafico.ToString()));
        CreateMap<IndicadorCreateDto, Indicador>();
        CreateMap<IndicadorUpdateDto, Indicador>();

        // GrupoQuestoes
        CreateMap<GrupoQuestoes, GrupoQuestoesDto>()
            .ForMember(dest => dest.IndicadorNome, opt => opt.MapFrom(src => src.Indicador.Nome))
            .ForMember(dest => dest.TotalQuestoes, opt => opt.MapFrom(src => src.Questoes.Count));
        CreateMap<GrupoQuestoesCreateDto, GrupoQuestoes>();
        CreateMap<GrupoQuestoesUpdateDto, GrupoQuestoes>();

        // RespostaInquerito
        CreateMap<RespostaInquerito, RespostaInqueritoDto>()
            .ForMember(dest => dest.IsFichaFisica, opt => opt.MapFrom(src => src.FichaFisicaId.HasValue));
        CreateMap<RespostaDetalhe, RespostaDetalheDto>()
            .ForMember(dest => dest.QuestaoTexto, opt => opt.MapFrom(src => src.Questao.Texto))
            .ForMember(dest => dest.OpcaoRespostaTexto, opt => opt.MapFrom(src => src.OpcaoResposta != null ? src.OpcaoResposta.Texto : null));
    }
}
