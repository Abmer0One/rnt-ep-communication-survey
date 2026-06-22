namespace RntSurvey.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IAreaRepository Areas { get; }
    IUsuarioRepository Usuarios { get; }
    IInqueritoRepository Inqueritos { get; }
    IQuestaoRepository Questoes { get; }
    IOpcaoRespostaRepository OpcoesResposta { get; }
    IConfiguracaoGraficoRepository ConfiguracoesGrafico { get; }
    IRespostaInqueritoRepository RespostasInquerito { get; }
    IRespostaDetalheRepository RespostasDetalhe { get; }
    IFichaFisicaRepository FichasFisicas { get; }
    IIndicadorRepository Indicadores { get; }
    IGrupoQuestoesRepository GruposQuestoes { get; }
    IRespostaFingerprintRepository RespostasFingerprint { get; }
    ITokenAcessoPublicoRepository TokensAcessoPublico { get; }
    IAuditLogRepository AuditLogs { get; }

    Task<int> SaveChangesAsync();
}
