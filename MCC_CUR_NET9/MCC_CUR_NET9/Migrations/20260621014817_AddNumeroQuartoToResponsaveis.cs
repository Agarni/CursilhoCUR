using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MCC_CUR_NET9.Migrations
{
    /// <inheritdoc />
    public partial class AddNumeroQuartoToResponsaveis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NumeroQuarto",
                table: "Responsaveis",
                type: "TEXT",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroQuarto",
                table: "Responsaveis");
        }
    }
}
