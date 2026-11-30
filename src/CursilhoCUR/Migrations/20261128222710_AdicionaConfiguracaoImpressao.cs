using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CursilhoCUR.Migrations;

/// <inheritdoc />
public partial class _20261128222710_AdicionaConfiguracaoImpressao : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConfiguracoesImpressao",
            columns: table => new
            {
                CursilhoId = table.Column<int>(type: "INTEGER", nullable: false),
                LimiteImagemMb = table.Column<int>(type: "INTEGER", nullable: false),
                CrachaLarguraMm = table.Column<double>(type: "REAL", nullable: false),
                CrachaAlturaMm = table.Column<double>(type: "REAL", nullable: false),
                MargemMm = table.Column<double>(type: "REAL", nullable: false),
                EspacamentoMm = table.Column<double>(type: "REAL", nullable: false),
                PosicaoImagemCracha = table.Column<string>(type: "TEXT", nullable: false),
                OpacidadeMarcaDagua = table.Column<double>(type: "REAL", nullable: false),
                ImagemCracha = table.Column<byte[]>(type: "BLOB", nullable: true),
                ImagemCapa = table.Column<byte[]>(type: "BLOB", nullable: true),
                TituloCapaResponsaveis = table.Column<string>(type: "TEXT", nullable: false),
                TituloCapaQuadrante = table.Column<string>(type: "TEXT", nullable: false),
                TextoCapa = table.Column<string>(type: "TEXT", nullable: false),
                AlturaImagemCapaMm = table.Column<double>(type: "REAL", nullable: false),
                CorNome = table.Column<string>(type: "TEXT", nullable: false),
                CorCidade = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConfiguracoesImpressao", x => x.CursilhoId);
                table.ForeignKey(
                    name: "FK_ConfiguracoesImpressao_Cursilhos_CursilhoId",
                    column: x => x.CursilhoId,
                    principalTable: "Cursilhos",
                    principalColumn: "CursilhoId",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ConfiguracoesImpressao");
    }
}
