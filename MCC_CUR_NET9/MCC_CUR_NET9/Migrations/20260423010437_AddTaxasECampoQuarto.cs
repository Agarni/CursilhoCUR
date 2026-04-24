using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MCC_CUR_NET9.Migrations
{
    /// <inheritdoc />
    public partial class AddTaxasECampoQuarto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TaxaCursilhista",
                table: "Cursilhos",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxaResponsavel",
                table: "Cursilhos",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "NumeroQuarto",
                table: "Candidatos",
                type: "TEXT",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxaCursilhista",
                table: "Cursilhos");

            migrationBuilder.DropColumn(
                name: "TaxaResponsavel",
                table: "Cursilhos");

            migrationBuilder.DropColumn(
                name: "NumeroQuarto",
                table: "Candidatos");
        }
    }
}
