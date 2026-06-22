using Microsoft.EntityFrameworkCore;
using RntSurvey.Domain.Entities;

namespace RntSurvey.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Area> Areas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Inquerito> Inqueritos { get; set; }
    public DbSet<Questao> Questoes { get; set; }
    public DbSet<OpcaoResposta> OpcoesResposta { get; set; }
    public DbSet<ConfiguracaoGrafico> ConfiguracoesGrafico { get; set; }
    public DbSet<RespostaInquerito> RespostasInquerito { get; set; }
    public DbSet<RespostaDetalhe> RespostasDetalhe { get; set; }
    public DbSet<FichaFisica> FichasFisicas { get; set; }
    public DbSet<Indicador> Indicadores { get; set; }
    public DbSet<GrupoQuestoes> GruposQuestoes { get; set; }
    public DbSet<RespostaFingerprint> RespostasFingerprint { get; set; }
    public DbSet<TokenAcessoPublico> TokensAcessoPublico { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Area
        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.Property(e => e.Descricao).HasMaxLength(500);
        });

        // Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Role).IsRequired();
            entity.HasOne(e => e.Area).WithMany(a => a.Usuarios).HasForeignKey(e => e.AreaId);
        });

        // Inquerito
        modelBuilder.Entity<Inquerito>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Titulo).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Descricao).HasMaxLength(1000);
            entity.Property(e => e.TextoBoasVindas).IsRequired();
            entity.Property(e => e.TextoEnquadramento).IsRequired();
            entity.Property(e => e.TokenPublico).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.TokenPublico).IsUnique();
            entity.HasOne(e => e.Area).WithMany(a => a.Inqueritos).HasForeignKey(e => e.AreaId);
            entity.HasOne(e => e.CriadoPor).WithMany(u => u.InqueritosCriados).HasForeignKey(e => e.CreatedBy);
        });

        // Questao
        modelBuilder.Entity<Questao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Texto).IsRequired().HasMaxLength(500);
            entity.Property(e => e.TipoPergunta).IsRequired();
            entity.HasOne(e => e.Inquerito).WithMany(i => i.Questoes).HasForeignKey(e => e.InqueritoId);
        });

        // OpcaoResposta
        modelBuilder.Entity<OpcaoResposta>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Texto).IsRequired().HasMaxLength(300);
            entity.HasOne(e => e.Questao).WithMany(q => q.OpcoesResposta).HasForeignKey(e => e.QuestaoId);
        });

        // ConfiguracaoGrafico
        modelBuilder.Entity<ConfiguracaoGrafico>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CorPrimaria).IsRequired().HasMaxLength(20);
            entity.Property(e => e.CorSecundaria).IsRequired().HasMaxLength(20);
            entity.HasOne(e => e.Questao).WithOne(q => q.ConfiguracaoGrafico).HasForeignKey<ConfiguracaoGrafico>(e => e.QuestaoId);
        });

        // RespostaInquerito
        modelBuilder.Entity<RespostaInquerito>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Inquerito).WithMany(i => i.Respostas).HasForeignKey(e => e.InqueritoId);
            entity.HasOne(e => e.FichaFisica).WithOne(f => f.RespostaInquerito).HasForeignKey<RespostaInquerito>(e => e.FichaFisicaId);
        });

        // RespostaDetalhe
        modelBuilder.Entity<RespostaDetalhe>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.RespostaInquerito).WithMany(r => r.RespostasDetalhe).HasForeignKey(e => e.RespostaInqueritoId);
            entity.HasOne(e => e.Questao).WithMany(q => q.RespostasDetalhe).HasForeignKey(e => e.QuestaoId);
            entity.HasOne(e => e.OpcaoResposta).WithMany(o => o.RespostasDetalhe).HasForeignKey(e => e.OpcaoRespostaId);
        });

        // FichaFisica
        modelBuilder.Entity<FichaFisica>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CodigoUnico).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.CodigoUnico).IsUnique();
            entity.HasOne(e => e.Inquerito).WithMany(i => i.FichasFisicas).HasForeignKey(e => e.InqueritoId);
            entity.HasOne(e => e.Area).WithMany(a => a.FichasFisicas).HasForeignKey(e => e.AreaId);
        });

        // Indicador
        modelBuilder.Entity<Indicador>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.FormulaCalculo).HasMaxLength(500);
        });

        // GrupoQuestoes
        modelBuilder.Entity<GrupoQuestoes>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TituloPersonalizado).HasMaxLength(200);
            entity.HasOne(e => e.Inquerito).WithMany(i => i.GruposIndicadores).HasForeignKey(e => e.InqueritoId);
            entity.HasOne(e => e.Indicador).WithMany(i => i.Grupos).HasForeignKey(e => e.IndicadorId);
        });

        // Questao - atualizar relação opcional com GrupoQuestoes
        modelBuilder.Entity<Questao>(entity =>
        {
            entity.HasOne(e => e.GrupoQuestoes).WithMany(g => g.Questoes).HasForeignKey(e => e.GrupoQuestoesId);
        });

        // RespostaFingerprint
        modelBuilder.Entity<RespostaFingerprint>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Fingerprint).IsRequired().HasMaxLength(255);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.HasIndex(e => new { e.InqueritoId, e.Fingerprint }).IsUnique();
            entity.HasOne(e => e.Inquerito).WithMany().HasForeignKey(e => e.InqueritoId);
        });

        // TokenAcessoPublico
        modelBuilder.Entity<TokenAcessoPublico>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.HasOne(e => e.Inquerito).WithMany(i => i.TokensAcesso).HasForeignKey(e => e.InqueritoId);
        });

        // AuditLog
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Entidade).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.EnderecoIP).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.UserName).HasMaxLength(200);
            entity.HasOne(e => e.Usuario).WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.SetNull);
            
            // Índices para performance
            entity.HasIndex(e => e.UsuarioId);
            entity.HasIndex(e => e.Entidade);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(new[] { "UsuarioId", "CreatedAt" });
        });
    }
}
