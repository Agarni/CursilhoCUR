using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MCC_CUR_NET9.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaPeriodoInscricoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataFimInscricoes",
                table: "Cursilhos",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataInicioInscricoes",
                table: "Cursilhos",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataFimInscricoes",
                table: "Cursilhos");

            migrationBuilder.DropColumn(
                name: "DataInicioInscricoes",
                table: "Cursilhos");
        }
    }
}
