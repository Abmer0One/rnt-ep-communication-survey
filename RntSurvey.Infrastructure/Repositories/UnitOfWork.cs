using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.Data;

namespace RntSurvey.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IAreaRepository Areas { get; }
    public IUsuarioRepository Usuarios { get; }
    public IInqueritoRepository Inqueritos { get; }
    public IQuestaoRepository Questoes { get; }
    public IOpcaoRespostaRepository OpcoesResposta { get; }
    public IConfiguracaoGraficoRepository ConfiguracoesGrafico { get; }
    public IRespostaInqueritoRepository RespostasInquerito { get; }
    public IRespostaDetalheRepository RespostasDetalhe { get; }
    public IFichaFisicaRepository FichasFisicas { get; }
    public IIndicadorRepository Indicadores { get; }
    public IGrupoQuestoesRepository GruposQuestoes { get; }
    public IRespostaFingerprintRepository RespostasFingerprint { get; }
    public ITokenAcessoPublicoRepository TokensAcessoPublico { get; }
    public IAuditLogRepository AuditLogs { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Areas = new AreaRepository(context);
        Usuarios = new UsuarioRepository(context);
        Inqueritos = new InqueritoRepository(context);
        Questoes = new QuestaoRepository(context);
        OpcoesResposta = new OpcaoRespostaRepository(context);
        ConfiguracoesGrafico = new ConfiguracaoGraficoRepository(context);
        RespostasInquerito = new RespostaInqueritoRepository(context);
        RespostasDetalhe = new RespostaDetalheRepository(context);
        FichasFisicas = new FichaFisicaRepository(context);
        Indicadores = new IndicadorRepository(context);
        GruposQuestoes = new GrupoQuestoesRepository(context);
        RespostasFingerprint = new RespostaFingerprintRepository(context);
        TokensAcessoPublico = new TokenAcessoPublicoRepository(context);
        AuditLogs = new AuditLogRepository(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
