using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MCC_CUR.Migrations
{
    public partial class MCC_CURDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cidades",
                columns: table => new
                {
                    CidadeId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CidadeAtiva = table.Column<int>(nullable: false),
                    NomeCidade = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidades", x => x.CidadeId);
                });

            migrationBuilder.CreateTable(
                name: "Funcoes",
                columns: table => new
                {
                    FuncaoId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Descricao = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Descritivo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    FuncaoAtiva = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funcoes", x => x.FuncaoId);
                });

            migrationBuilder.CreateTable(
                name: "Mensagens",
                columns: table => new
                {
                    MensagemId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EhMeditacao = table.Column<bool>(nullable: false),
                    MensagemAtiva = table.Column<bool>(nullable: false),
                    NomeMensagem = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mensagens", x => x.MensagemId);
                });

            migrationBuilder.CreateTable(
                name: "Cursilhos",
                columns: table => new
                {
                    CursilhoId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CidadeId = table.Column<int>(nullable: false),
                    DataFimCUR = table.Column<DateTime>(type: "datetime", nullable: false),
                    DataInicioCUR = table.Column<DateTime>(type: "datetime", nullable: false),
                    DescricaoCursilho = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    LemaCursilho = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    TemaCursilho = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cursilhos", x => x.CursilhoId);
                    table.ForeignKey(
                        name: "FK_Cursilhos_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Grupos",
                columns: table => new
                {
                    GrupoId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CursilhoId = table.Column<int>(nullable: false),
                    Nome = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.GrupoId);
                    table.ForeignKey(
                        name: "FK_Grupos_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MensagemCursilho",
                columns: table => new
                {
                    CursilhoId = table.Column<int>(nullable: false),
                    MensagemId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensagemCursilho", x => new { x.CursilhoId, x.MensagemId });
                    table.ForeignKey(
                        name: "FK_MensagemCursilho_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MensagemCursilho_Mensagens_MensagemId",
                        column: x => x.MensagemId,
                        principalTable: "Mensagens",
                        principalColumn: "MensagemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Parametrizacoes",
                columns: table => new
                {
                    ParametrizacaoId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CoordenadorGED = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    CursilhoId = table.Column<int>(nullable: false),
                    DiretorEspiritual = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    ViceCoordenadorGED = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parametrizacoes", x => x.ParametrizacaoId);
                    table.ForeignKey(
                        name: "FK_Parametrizacoes_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Candidatos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CURPadrinho = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    CandidatoCidadeId = table.Column<int>(nullable: false),
                    ConheceMCC = table.Column<int>(nullable: false),
                    CursilhoId = table.Column<int>(nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime", nullable: true),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Endereco = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Escolaridade = table.Column<int>(nullable: false),
                    EstadoCivil = table.Column<int>(nullable: false),
                    GrupoId = table.Column<int>(nullable: false),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    NomeCracha = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    NomePadrinho = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    PadrinhoCidadeId = table.Column<int>(nullable: false),
                    PadrinhoParoquia = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    PadrinhoParticipaEV = table.Column<bool>(nullable: false),
                    PadrinhoTelefones = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Paroquia = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Profissao = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    RestricaoAlimentar = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    SexoPessoa = table.Column<int>(nullable: false),
                    Telefones = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidatos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cidades_CandidatoCidadeId",
                        column: x => x.CandidatoCidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Candidatos_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Candidatos_Cidades_PadrinhoCidadeId",
                        column: x => x.PadrinhoCidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Responsaveis",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AnoCUR = table.Column<int>(nullable: false),
                    CidadeId = table.Column<int>(nullable: false),
                    CursilhoId = table.Column<int>(nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime", nullable: true),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Endereco = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Equipe = table.Column<int>(nullable: false),
                    EquipeFuncional = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Escolaridade = table.Column<int>(nullable: false),
                    EstadoCivil = table.Column<int>(nullable: false),
                    Funcao = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    FuncaoId = table.Column<int>(nullable: true),
                    GrupoId = table.Column<int>(nullable: false),
                    MensagemId = table.Column<int>(nullable: false),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    NomeCUR = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    NomeCracha = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Profissao = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    SexoPessoa = table.Column<int>(nullable: false),
                    Telefones = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    TipoFuncao = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Responsaveis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "CidadeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Cursilhos_CursilhoId",
                        column: x => x.CursilhoId,
                        principalTable: "Cursilhos",
                        principalColumn: "CursilhoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Funcoes_FuncaoId",
                        column: x => x.FuncaoId,
                        principalTable: "Funcoes",
                        principalColumn: "FuncaoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Responsaveis_Mensagens_MensagemId",
                        column: x => x.MensagemId,
                        principalTable: "Mensagens",
                        principalColumn: "MensagemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_CandidatoCidadeId",
                table: "Candidatos",
                column: "CandidatoCidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_GrupoId",
                table: "Candidatos",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_Nome",
                table: "Candidatos",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_PadrinhoCidadeId",
                table: "Candidatos",
                column: "PadrinhoCidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidatos_CursilhoId_CandidatoCidadeId",
                table: "Candidatos",
                columns: new[] { "CursilhoId", "CandidatoCidadeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Cursilhos_CidadeId",
                table: "Cursilhos",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Funcoes_FuncaoAtiva_Descricao",
                table: "Funcoes",
                columns: new[] { "FuncaoAtiva", "Descricao" });

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_CursilhoId",
                table: "Grupos",
                column: "CursilhoId");

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_Nome",
                table: "Grupos",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Mensagens_MensagemAtiva_NomeMensagem",
                table: "Mensagens",
                columns: new[] { "MensagemAtiva", "NomeMensagem" });

            migrationBuilder.CreateIndex(
                name: "IX_MensagemCursilho_MensagemId",
                table: "MensagemCursilho",
                column: "MensagemId");

            migrationBuilder.CreateIndex(
                name: "IX_Parametrizacoes_CursilhoId",
                table: "Parametrizacoes",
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
                name: "IX_Responsaveis_FuncaoId",
                table: "Responsaveis",
                column: "FuncaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_GrupoId",
                table: "Responsaveis",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_MensagemId",
                table: "Responsaveis",
                column: "MensagemId");

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_Nome",
                table: "Responsaveis",
                column: "Nome");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Candidatos");

            migrationBuilder.DropTable(
                name: "MensagemCursilho");

            migrationBuilder.DropTable(
                name: "Parametrizacoes");

            migrationBuilder.DropTable(
                name: "Responsaveis");

            migrationBuilder.DropTable(
                name: "Funcoes");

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
