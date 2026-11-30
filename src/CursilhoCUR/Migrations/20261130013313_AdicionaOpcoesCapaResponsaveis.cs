using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CursilhoCUR.Migrations;

/// <inheritdoc />
public partial class _20261130013313_AdicionaOpcoesCapaResponsaveis : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "ImprimirCursilhoCapa",
            table: "ConfiguracoesImpressao",
            type: "INTEGER",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ImprimirPeriodoCapa",
            table: "ConfiguracoesImpressao",
            type: "INTEGER",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ImprimirTemaLemaCapa",
            table: "ConfiguracoesImpressao",
            type: "INTEGER",
            nullable: false,
            defaultValue: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImprimirCursilhoCapa",
            table: "ConfiguracoesImpressao");

        migrationBuilder.DropColumn(
            name: "ImprimirPeriodoCapa",
            table: "ConfiguracoesImpressao");

        migrationBuilder.DropColumn(
            name: "ImprimirTemaLemaCapa",
            table: "ConfiguracoesImpressao");
    }
}
