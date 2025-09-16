using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MCC_CUR_NET9.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cidades",
                columns: table => new
                {
                    CidadeId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomeCidade = table.Column<string>(type: "TEXT", maxLength: 70, nullable: false),
                    CidadeAtiva = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidades", x => x.CidadeId);
                });

            migrationBuilder.CreateTable(
                name: "Mensagens",
                columns: table => new
                {
                    MensagemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomeMensagem = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    EhMeditacao = table.Column<bool>(type: "INTEGER", nullable: false),
                    MensagemAtiva = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mensagens", x => x.MensagemId);
                });

            migrationBuilder.CreateTable(
                name: "Cursilhos",
                columns: table => new
                {
                    CursilhoId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DescricaoCursilho = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    TemaCursilho = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    LemaCursilho = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    DataInicioCUR = table.Column<DateTime>(type: "datetime", nullable: false),
                    DataFimCUR = table.Column<DateTime>(type: "datetime", nullable: false),
                    CidadeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cursilhos", x => x.CursilhoId);
                    table.ForeignKey(
                        name: "FK_Cursilhos_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grupos",
                columns: table => new
                {
                    GrupoId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CursilhoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.GrupoId);
                    table.ForeignKey(
                        name: "FK_Grupos_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Candidatos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CursilhoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime", nullable: false),
                    SexoPessoa = table.Column<int>(type: "INTEGER", nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Telefones = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    EstadoCivil = table.Column<int>(type: "INTEGER", nullable: false),
                    Profissao = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Escolaridade = table.Column<int>(type: "INTEGER", nullable: false),
                    NomeCracha = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Paroquia = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SacramentoBatismo = table.Column<bool>(type: "INTEGER", nullable: false),
                    SacramentoEucaristia = table.Column<bool>(type: "INTEGER", nullable: false),
                    SacramentoCrisma = table.Column<bool>(type: "INTEGER", nullable: false),
                    SacramentoOrdemMatrimonio = table.Column<bool>(type: "INTEGER", nullable: false),
                    PastoralQueParticipa = table.Column<string>(type: "TEXT", nullable: true),
                    RestricaoAlimentar = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    NomePadrinho = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    CURPadrinho = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    PadrinhoTelefones = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    PadrinhoParoquia = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    GrupoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CandidatoCidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    PadrinhoCidadeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidatos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cidades_CandidatoCidadeId",
                        column: x => x.CandidatoCidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cidades_PadrinhoCidadeId",
                        column: x => x.PadrinhoCidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Candidatos_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Responsaveis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CursilhoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime", nullable: true),
                    SexoPessoa = table.Column<int>(type: "INTEGER", nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Telefones = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    EstadoCivil = table.Column<int>(type: "INTEGER", nullable: false),
                    Profissao = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Escolaridade = table.Column<int>(type: "INTEGER", nullable: false),
                    NomeCracha = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    TipoFuncao = table.Column<int>(type: "INTEGER", nullable: false),
                    Funcao = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Equipe = table.Column<int>(type: "INTEGER", nullable: false),
                    EquipeFuncional = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    NomeCUR = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    MensagemId = table.Column<int>(type: "INTEGER", nullable: true),
                    GrupoId = table.Column<int>(type: "INTEGER", nullable: true),
                    CidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    EhResponsavelGrupo = table.Column<bool>(type: "INTEGER", nullable: false),
                    GrupoId1 = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Responsaveis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Grupos_GrupoId1",
                        column: x => x.GrupoId1,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId");
                    table.ForeignKey(
                        name: "FK_Responsaveis_Mensagens_MensagemId",
                        column: x => x.MensagemId,
                        principalTable: "Mensagens",
                        principalColumn: "MensagemId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_CandidatoCidadeId",
                table: "Candidatos",
                column: "CandidatoCidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_CursilhoId",
                table: "Candidatos",
                column: "CursilhoId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_GrupoId",
                table: "Candidatos",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_PadrinhoCidadeId",
                table: "Candidatos",
                column: "PadrinhoCidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursilhos_CidadeId",
                table: "Cursilhos",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_CursilhoId",
                table: "Grupos",
                column: "CursilhoId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_CidadeId",
                table: "Responsaveis",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_CursilhoId",
                table: "Responsaveis",
                column: "CursilhoId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_GrupoId",
                table: "Responsaveis",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_GrupoId1",
                table: "Responsaveis",
                column: "GrupoId1");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_MensagemId",
                table: "Responsaveis",
                column: "MensagemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Candidatos");

            migrationBuilder.DropTable(
                name: "Responsaveis");

            migrationBuilder.DropTable(
                name: "Grupos");

            migrationBuilder.DropTable(
                name: "Mensagens");

            migrationBuilder.DropTable(
                name: "Cursilhos");

            migrationBuilder.DropTable(
                name: "Cidades");
        }
    }
}
