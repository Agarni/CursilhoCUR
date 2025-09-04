using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Data.Sqlite;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace MCC_CUR_NET9.Data;

public class DBCursilho : DbContext
{
    public DBCursilho(DbContextOptions<DBCursilho> options) : base(options)
    {
    }

    public DBCursilho()
    {
        try
        {
            var dir = CaminhoDatabase();

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            Database.Migrate();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Erro ao abrir BD: {ex.Message}", ex);
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string dirDB = CaminhoDatabase();
            string connectionString = new SqliteConnectionStringBuilder()
            {
                DataSource = Path.Combine(dirDB, @"MCC_CUR.db")
            }.ToString();

            optionsBuilder.UseSqlite(connectionString);
        }
    }

    private static string CaminhoDatabase()
    {
        var dirDB = Environment.GetEnvironmentVariable("MCC_CUR_DB_PATH");

        if (string.IsNullOrWhiteSpace(dirDB))
        {
            dirDB = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        }

        return dirDB;
    }

    public string ValidarModel(EntityEntry entity)
    {
        var erros = "";

        var entities = from e in ChangeTracker.Entries()
                       where e.State == EntityState.Added
                           || e.State == EntityState.Modified
                       select e.Entity;

        foreach (var item in entities)
        {
            if (item.GetType() == entity.GetType())
            {
                try
                {
                    var validationContext = new ValidationContext(item);
                    Validator.ValidateObject(item, validationContext);
                }
                catch (Exception ex)
                {
                    erros = ex.Message;
                }

                break;
            }
        }

        return erros;
    }

    public override int SaveChanges()
    {
        var entities = from e in ChangeTracker.Entries()
                       where e.State == EntityState.Added
                           || e.State == EntityState.Modified
                       select e.Entity;
        
        foreach (var entity in entities)
        {
            var validationContext = new ValidationContext(entity);
            Validator.ValidateObject(entity, validationContext);
        }

        return base.SaveChanges();
    }

    // Entidades
    public DbSet<Models.Cursilho> Cursilhos { get; set; }
    public DbSet<Models.Candidato> Candidatos { get; set; }
    public DbSet<Models.Cidade> Cidades { get; set; }
    public DbSet<Models.Mensagem> Mensagens { get; set; }
    public DbSet<Models.Responsavel> Responsaveis { get; set; }
    public DbSet<Models.Grupo> Grupos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Models.Cursilho>()
            .HasKey(x => x.CursilhoId);

        #region Candidato
        modelBuilder.Entity<Models.Candidato>()
            .HasIndex(c => new { c.CursilhoId, c.CandidatoCidadeId });

        modelBuilder.Entity<Models.Candidato>()
            .HasOne(c => c.CandidatoCidade)
            .WithMany(c => c.CidadeCandidatos)
            .HasForeignKey(c => c.CandidatoCidadeId);

        modelBuilder.Entity<Models.Candidato>()
            .HasIndex(p => p.Nome);

        modelBuilder.Entity<Models.Candidato>()
            .HasOne(p => p.PadrinhoCidade)
            .WithMany(c => c.CidadePadrinhos)
            .HasForeignKey(c => c.PadrinhoCidadeId);

        modelBuilder.Entity<Models.Candidato>()
            .HasOne(g => g.Grupo)
            .WithMany(g => g.Candidatos)
            .HasForeignKey(g => g.GrupoId);
        #endregion

        #region Responsavel
        modelBuilder.Entity<Models.Responsavel>()
            .HasIndex(p => p.Nome);

        modelBuilder.Entity<Models.Responsavel>()
            .HasOne(r => r.Cursilho)
            .WithMany(c => c.Responsaveis)
            .HasForeignKey(r => r.CursilhoId);

        modelBuilder.Entity<Models.Responsavel>()
            .HasOne(r => r.Cidade)
            .WithMany(c => c.CidadeResponsaveis)
            .HasForeignKey(r => r.CidadeId);

        modelBuilder.Entity<Models.Responsavel>()
            .HasOne(r => r.Grupo)
            .WithMany(g => g.Responsaveis)
            .HasForeignKey(r => r.GrupoId);

        modelBuilder.Entity<Models.Responsavel>()
            .HasOne(r => r.Mensagem)
            .WithMany(m => m.Responsaveis)
            .HasForeignKey(r => r.MensagemId);
        #endregion

        #region Mensagem
        modelBuilder.Entity<Models.Mensagem>()
            .HasIndex(m => new { m.MensagemAtiva, m.NomeMensagem });
        #endregion

        #region Grupo
        modelBuilder.Entity<Models.Grupo>()
            .HasIndex(g => g.Nome);

        modelBuilder.Entity<Models.Grupo>()
            .HasOne(g => g.Cursilho)
            .WithMany(c => c.Grupos)
            .HasForeignKey(g => g.CursilhoId);
        #endregion

        #region Cursilho
        modelBuilder.Entity<Models.Cursilho>()
            .HasOne(c => c.Cidade)
            .WithMany(ci => ci.Cursilhos)
            .HasForeignKey(c => c.CidadeId);
        #endregion
    }
}