using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCC_CUR.Models;
using Microsoft.Data.Sqlite;
using System.IO;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace MCC_CUR.Data
{
    public class DBCursilho : DbContext
    {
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
                System.Windows.MessageBox.Show("Erro ao abrir BD!" + Environment.NewLine + Environment.NewLine +
                    ex.Message, "Erro de conexão", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                App.Current.Shutdown();
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dirDB = CaminhoDatabase();

            string connectionStringBuilder = new SqliteConnectionStringBuilder()
            {
                DataSource = Path.Combine(dirDB, @"MCC_CUR.db")
            }.ToString();

            var connection = new SqliteConnection(connectionStringBuilder);
            optionsBuilder.UseSqlite(connection);
        }

        private static string CaminhoDatabase()
        {
            var dirDB = Utileco.Util.Settings.Get("DirDatabase");

            if (string.IsNullOrWhiteSpace(dirDB))
            {
                dirDB = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                Utileco.Util.Settings.Update("DirDatabase", dirDB);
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
        public DbSet<Cursilho> Cursilhos { get; set; }
        public DbSet<Candidato> Candidatos { get; set; }
        public DbSet<Cidade> Cidades { get; set; }
        public DbSet<Funcao> Funcoes { get; set; }
        public DbSet<Mensagem> Mensagens { get; set; }
        public DbSet<Responsavel> Responsaveis { get; set; }
        public DbSet<Parametrizacao> Parametros { get; set; }
        public DbSet<Grupo> Grupos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cursilho>()
                .HasKey(x => x.CursilhoId);

            #region Candidato
            modelBuilder.Entity<Candidato>()
                .HasIndex(c => new { c.CursilhoId, c.CandidatoCidadeId });

            modelBuilder.Entity<Candidato>()
                .HasOne(c => c.CandidatoCidade)
                .WithMany(c => c.CidadeCandidatos)
                .HasForeignKey(c => c.CandidatoCidadeId);

            modelBuilder.Entity<Candidato>()
                .HasIndex(p => p.Nome);

            modelBuilder.Entity<Candidato>()
                .HasOne(p => p.PadrinhoCidade)
                .WithMany(c => c.CidadePadrinhos)
                .HasForeignKey(c => c.PadrinhoCidadeId);

            modelBuilder.Entity<Candidato>()
                .HasOne(g => g.Grupo)
                .WithMany(g => g.Candidatos)
                .HasForeignKey(g => g.GrupoId);
            #endregion Candidato

            modelBuilder.Entity<Responsavel>()
                .HasIndex(p => p.Nome);

            modelBuilder.Entity<Funcao>()
                .HasIndex(f => new { f.FuncaoAtiva, f.Descricao });

            #region Mensagem
            modelBuilder.Entity<Mensagem>()
                .HasIndex(m => new { m.MensagemAtiva, m.NomeMensagem });
            #endregion Mensagem

            //modelBuilder.Entity<Grupo>()
            //    .has
            modelBuilder.Entity<Grupo>()
                .HasIndex(g => g.Nome);

            modelBuilder.Entity<MensagemCursilho>()
                .HasKey(mc => new { mc.CursilhoId, mc.MensagemId });
        }
    }
}
