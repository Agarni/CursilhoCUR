using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using MCC_CUR.Data;
using MCC_CUR;

namespace MCC_CUR.Migrations
{
    [DbContext(typeof(DBCursilho))]
    [Migration("20180318150838_CampoR%esponsavelGrupo")]
    partial class CampoResponsavelGrupo
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "1.1.1");

            modelBuilder.Entity("MCC_CUR.Models.Candidato", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("CURPadrinho")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<int>("CandidatoCidadeId");

                    b.Property<int>("ConheceMCC");

                    b.Property<int>("CursilhoId");

                    b.Property<DateTime?>("DataNascimento")
                        .HasColumnType("datetime");

                    b.Property<string>("Email")
                        .HasColumnType("varchar(150)")
                        .HasMaxLength(150);

                    b.Property<string>("Endereco")
                        .HasColumnType("varchar(300)")
                        .HasMaxLength(300);

                    b.Property<int>("Escolaridade");

                    b.Property<int>("EstadoCivil");

                    b.Property<int>("GrupoId");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("varchar(100)")
                        .HasMaxLength(100);

                    b.Property<string>("NomeCracha")
                        .HasColumnType("varchar(20)")
                        .HasMaxLength(20);

                    b.Property<string>("NomePadrinho")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<int>("PadrinhoCidadeId");

                    b.Property<string>("PadrinhoParoquia")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<bool>("PadrinhoParticipaEV");

                    b.Property<string>("PadrinhoTelefones")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<string>("Paroquia")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<string>("Profissao")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<string>("RestricaoAlimentar")
                        .HasColumnType("varchar(100)")
                        .HasMaxLength(100);

                    b.Property<int>("SexoPessoa");

                    b.Property<string>("Telefones")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.HasKey("Id");

                    b.HasIndex("CandidatoCidadeId");

                    b.HasIndex("GrupoId");

                    b.HasIndex("Nome");

                    b.HasIndex("PadrinhoCidadeId");

                    b.HasIndex("CursilhoId", "CandidatoCidadeId");

                    b.ToTable("Candidatos");
                });

            modelBuilder.Entity("MCC_CUR.Models.Cidade", b =>
                {
                    b.Property<int>("CidadeId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CidadeAtiva");

                    b.Property<string>("NomeCidade")
                        .HasColumnType("varchar(70)")
                        .HasMaxLength(70);

                    b.HasKey("CidadeId");

                    b.ToTable("Cidades");
                });

            modelBuilder.Entity("MCC_CUR.Models.Cursilho", b =>
                {
                    b.Property<int>("CursilhoId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CidadeId");

                    b.Property<DateTime>("DataFimCUR")
                        .HasColumnType("datetime");

                    b.Property<DateTime>("DataInicioCUR")
                        .HasColumnType("datetime");

                    b.Property<string>("DescricaoCursilho")
                        .IsRequired()
                        .HasColumnType("varchar(200)")
                        .HasMaxLength(200);

                    b.Property<string>("LemaCursilho")
                        .HasColumnType("varchar(300)")
                        .HasMaxLength(300);

                    b.Property<string>("TemaCursilho")
                        .HasColumnType("varchar(300)")
                        .HasMaxLength(300);

                    b.HasKey("CursilhoId");

                    b.HasIndex("CidadeId");

                    b.ToTable("Cursilhos");
                });

            modelBuilder.Entity("MCC_CUR.Models.Funcao", b =>
                {
                    b.Property<int>("FuncaoId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Descricao")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<string>("Descritivo")
                        .HasColumnType("varchar(100)")
                        .HasMaxLength(100);

                    b.Property<bool>("FuncaoAtiva");

                    b.HasKey("FuncaoId");

                    b.HasIndex("FuncaoAtiva", "Descricao");

                    b.ToTable("Funcoes");
                });

            modelBuilder.Entity("MCC_CUR.Models.Grupo", b =>
                {
                    b.Property<int>("GrupoId")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("CursilhoId");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.HasKey("GrupoId");

                    b.HasIndex("CursilhoId");

                    b.HasIndex("Nome");

                    b.ToTable("Grupos");
                });

            modelBuilder.Entity("MCC_CUR.Models.Mensagem", b =>
                {
                    b.Property<int>("MensagemId")
                        .ValueGeneratedOnAdd();

                    b.Property<bool>("EhMeditacao");

                    b.Property<bool>("MensagemAtiva");

                    b.Property<string>("NomeMensagem")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.HasKey("MensagemId");

                    b.HasIndex("MensagemAtiva", "NomeMensagem");

                    b.ToTable("Mensagens");
                });

            modelBuilder.Entity("MCC_CUR.Models.MensagemCursilho", b =>
                {
                    b.Property<int>("CursilhoId");

                    b.Property<int>("MensagemId");

                    b.HasKey("CursilhoId", "MensagemId");

                    b.HasIndex("MensagemId");

                    b.ToTable("MensagemCursilho");
                });

            modelBuilder.Entity("MCC_CUR.Models.Parametrizacao", b =>
                {
                    b.Property<int>("ParametrizacaoId")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("CoordenadorGED")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<int>("CursilhoId");

                    b.Property<string>("DiretorEspiritual")
                        .HasColumnType("varchar(100)")
                        .HasMaxLength(100);

                    b.Property<string>("ViceCoordenadorGED")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.HasKey("ParametrizacaoId");

                    b.HasIndex("CursilhoId");

                    b.ToTable("Parametrizacoes");
                });

            modelBuilder.Entity("MCC_CUR.Models.Responsavel", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<int>("AnoCUR");

                    b.Property<int>("CidadeId");

                    b.Property<int>("CursilhoId");

                    b.Property<DateTime?>("DataNascimento")
                        .HasColumnType("datetime");

                    b.Property<bool>("EhResponsavelGrupo");

                    b.Property<string>("Email")
                        .HasColumnType("varchar(150)")
                        .HasMaxLength(150);

                    b.Property<string>("Endereco")
                        .HasColumnType("varchar(300)")
                        .HasMaxLength(300);

                    b.Property<int>("Equipe");

                    b.Property<string>("EquipeFuncional")
                        .HasColumnType("varchar(30)")
                        .HasMaxLength(30);

                    b.Property<int>("Escolaridade");

                    b.Property<int>("EstadoCivil");

                    b.Property<string>("Funcao")
                        .HasColumnType("varchar(30)")
                        .HasMaxLength(30);

                    b.Property<int?>("FuncaoId");

                    b.Property<int>("GrupoId");

                    b.Property<int>("MensagemId");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("varchar(100)")
                        .HasMaxLength(100);

                    b.Property<string>("NomeCUR")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<string>("NomeCracha")
                        .HasColumnType("varchar(20)")
                        .HasMaxLength(20);

                    b.Property<string>("Profissao")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<int>("SexoPessoa");

                    b.Property<string>("Telefones")
                        .HasColumnType("varchar(50)")
                        .HasMaxLength(50);

                    b.Property<int>("TipoFuncao");

                    b.HasKey("Id");

                    b.HasIndex("CidadeId");

                    b.HasIndex("CursilhoId");

                    b.HasIndex("FuncaoId");

                    b.HasIndex("GrupoId");

                    b.HasIndex("MensagemId");

                    b.HasIndex("Nome");

                    b.ToTable("Responsaveis");
                });

            modelBuilder.Entity("MCC_CUR.Models.Candidato", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cidade", "CandidatoCidade")
                        .WithMany("CidadeCandidatos")
                        .HasForeignKey("CandidatoCidadeId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Cursilho", "Cursilho")
                        .WithMany("Candidatos")
                        .HasForeignKey("CursilhoId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Grupo", "Grupo")
                        .WithMany("Candidatos")
                        .HasForeignKey("GrupoId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Cidade", "PadrinhoCidade")
                        .WithMany("CidadePadrinhos")
                        .HasForeignKey("PadrinhoCidadeId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("MCC_CUR.Models.Cursilho", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cidade", "Cidade")
                        .WithMany("Cursilhos")
                        .HasForeignKey("CidadeId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("MCC_CUR.Models.Grupo", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cursilho", "Cursilho")
                        .WithMany()
                        .HasForeignKey("CursilhoId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("MCC_CUR.Models.MensagemCursilho", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cursilho", "Cursilho")
                        .WithMany("Mensagens")
                        .HasForeignKey("CursilhoId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Mensagem", "Mensagem")
                        .WithMany("Cursilhos")
                        .HasForeignKey("MensagemId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("MCC_CUR.Models.Parametrizacao", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cursilho", "Cursilho")
                        .WithMany()
                        .HasForeignKey("CursilhoId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("MCC_CUR.Models.Responsavel", b =>
                {
                    b.HasOne("MCC_CUR.Models.Cidade", "Cidade")
                        .WithMany("CidadeResponsaveis")
                        .HasForeignKey("CidadeId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Cursilho", "Cursilho")
                        .WithMany("Responsaveis")
                        .HasForeignKey("CursilhoId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Funcao")
                        .WithMany("Responsaveis")
                        .HasForeignKey("FuncaoId");

                    b.HasOne("MCC_CUR.Models.Grupo", "Grupo")
                        .WithMany("Responsaveis")
                        .HasForeignKey("GrupoId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("MCC_CUR.Models.Mensagem", "Mensagem")
                        .WithMany("Responsaveis")
                        .HasForeignKey("MensagemId")
                        .OnDelete(DeleteBehavior.Cascade);
                });
        }
    }
}
