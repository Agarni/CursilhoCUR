using Microsoft.EntityFrameworkCore;
using CursilhoCUR.Helpers;
using CursilhoCUR.Models;

namespace CursilhoCUR.Dados;

public class CursilhoDbContext : DbContext
{
    public DbSet<Cursilho> Cursilhos { get; set; }
    public DbSet<Cidade> Cidades { get; set; }
    public DbSet<Mensagem> Mensagens { get; set; }
    public DbSet<Responsavel> Responsaveis { get; set; }
    public DbSet<Candidato> Candidatos { get; set; }
    public DbSet<ConfiguracaoImpressao> ConfiguracoesImpressao { get; set; }
    public DbSet<Grupo> Grupos { get; set; }

    public CursilhoDbContext() { }

    public CursilhoDbContext(DbContextOptions<CursilhoDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        var databasePath = DatabaseSettings.Instance.CurrentDatabasePath;

        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        optionsBuilder.UseSqlite($"Data Source={databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurações de relacionamentos
        ConfigureRelationships(modelBuilder);

        // Configurações de propriedades específicas
        ConfigureProperties(modelBuilder);
    }

    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConfiguracaoImpressao>().HasKey(c => c.CursilhoId);
        modelBuilder.Entity<ConfiguracaoImpressao>().Property(c => c.ImprimirCursilhoCapa).HasDefaultValue(true);
        modelBuilder.Entity<ConfiguracaoImpressao>().Property(c => c.ImprimirPeriodoCapa).HasDefaultValue(true);
        modelBuilder.Entity<ConfiguracaoImpressao>().Property(c => c.ImprimirTemaLemaCapa).HasDefaultValue(true);
        modelBuilder.Entity<ConfiguracaoImpressao>().HasOne(c => c.Cursilho).WithOne()
            .HasForeignKey<ConfiguracaoImpressao>(c => c.CursilhoId).OnDelete(DeleteBehavior.Cascade);

        // Cursilho -> Cidade (optional)
        modelBuilder.Entity<Cursilho>()
            .HasOne(c => c.Cidade)
            .WithMany(cidade => cidade.Cursilhos)
            .HasForeignKey(c => c.CidadeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Responsavel -> Cursilho
        modelBuilder.Entity<Responsavel>()
            .HasOne(r => r.Cursilho)
            .WithMany(c => c.Responsaveis)
            .HasForeignKey(r => r.CursilhoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Responsavel -> Cidade
        modelBuilder.Entity<Responsavel>()
            .HasOne(r => r.Cidade)
            .WithMany(cidade => cidade.CidadeResponsaveis)
            .HasForeignKey(r => r.CidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Responsavel -> Mensagem
        modelBuilder.Entity<Responsavel>()
            .HasOne(r => r.Mensagem)
            .WithMany(m => m.Responsaveis)
            .HasForeignKey(r => r.MensagemId)
            .OnDelete(DeleteBehavior.SetNull);

        // Responsavel -> Grupo
        modelBuilder.Entity<Responsavel>()
            .HasOne(r => r.Grupo)
            .WithMany(g => g.Responsaveis)
            .HasForeignKey(r => r.GrupoId)
            .OnDelete(DeleteBehavior.SetNull);

        // Candidato -> Cursilho
        modelBuilder.Entity<Candidato>()
            .HasOne(c => c.Cursilho)
            .WithMany(cursilho => cursilho.Candidatos)
            .HasForeignKey(c => c.CursilhoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Candidato -> Cidade (Candidato)
        modelBuilder.Entity<Candidato>()
            .HasOne(c => c.CandidatoCidade)
            .WithMany(cidade => cidade.CidadeCandidatos)
            .HasForeignKey(c => c.CandidatoCidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Candidato -> Cidade (Padrinho)
        modelBuilder.Entity<Candidato>()
            .HasOne(c => c.PadrinhoCidade)
            .WithMany(cidade => cidade.CidadePadrinhos)
            .HasForeignKey(c => c.PadrinhoCidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Candidato -> Grupo
        modelBuilder.Entity<Candidato>()
            .HasOne(c => c.Grupo)
            .WithMany(g => g.Candidatos)
            .HasForeignKey(c => c.GrupoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Grupo -> Cursilho
        modelBuilder.Entity<Grupo>()
            .HasOne(g => g.Cursilho)
            .WithMany(c => c.Grupos)
            .HasForeignKey(g => g.CursilhoId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private void ConfigureProperties(ModelBuilder modelBuilder)
    {
        // Configurações específicas para tipos de dados
        modelBuilder.Entity<Cursilho>()
            .Property(c => c.DataInicioInscricoes)
            .HasColumnType("datetime");

        modelBuilder.Entity<Cursilho>()
            .Property(c => c.DataFimInscricoes)
            .HasColumnType("datetime");

        modelBuilder.Entity<Cursilho>()
            .Property(c => c.DataInicioCUR)
            .HasColumnType("datetime");

        modelBuilder.Entity<Cursilho>()
            .Property(c => c.DataFimCUR)
            .HasColumnType("datetime");

        modelBuilder.Entity<Cursilho>()
            .Property(c => c.TaxaResponsavel)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Cursilho>()
            .Property(c => c.TaxaCursilhista)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Responsavel>()
            .Property(r => r.DataNascimento)
            .HasColumnType("datetime");

        modelBuilder.Entity<Candidato>()
            .Property(c => c.DataNascimento)
            .HasColumnType("datetime");

        // Configurações de enums como inteiros
        modelBuilder.Entity<Responsavel>()
            .Property(r => r.SexoPessoa)
            .HasConversion<int>();

        modelBuilder.Entity<Responsavel>()
            .Property(r => r.EstadoCivil)
            .HasConversion<int>();

        modelBuilder.Entity<Responsavel>()
            .Property(r => r.Escolaridade)
            .HasConversion<int>();

        modelBuilder.Entity<Responsavel>()
            .Property(r => r.TipoFuncao)
            .HasConversion<int>();

        modelBuilder.Entity<Responsavel>()
            .Property(r => r.Equipe)
            .HasConversion<int>();

        modelBuilder.Entity<Candidato>()
            .Property(c => c.SexoPessoa)
            .HasConversion<int>();

        modelBuilder.Entity<Candidato>()
            .Property(c => c.EstadoCivil)
            .HasConversion<int>();

        modelBuilder.Entity<Candidato>()
            .Property(c => c.Escolaridade)
            .HasConversion<int>();
    }
}
