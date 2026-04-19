using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MCC_CUR_NET9.Migrations
{
    /// <inheritdoc />
    public partial class CidadeIdNullableInCursilho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidatos_Grupos_GrupoId",
                table: "Candidatos");

            migrationBuilder.DropForeignKey(
                name: "FK_Responsaveis_Grupos_GrupoId1",
                table: "Responsaveis");

            migrationBuilder.DropIndex(
                name: "IX_Responsaveis_GrupoId1",
                table: "Responsaveis");

            migrationBuilder.DropColumn(
                name: "GrupoId1",
                table: "Responsaveis");

            migrationBuilder.AlterColumn<int>(
                name: "CidadeId",
                table: "Cursilhos",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidatos_Grupos_GrupoId",
                table: "Candidatos",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "GrupoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidatos_Grupos_GrupoId",
                table: "Candidatos");

            migrationBuilder.AddColumn<int>(
                name: "GrupoId1",
                table: "Responsaveis",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CidadeId",
                table: "Cursilhos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Responsaveis_GrupoId1",
                table: "Responsaveis",
                column: "GrupoId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidatos_Grupos_GrupoId",
                table: "Candidatos",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "GrupoId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Responsaveis_Grupos_GrupoId1",
                table: "Responsaveis",
                column: "GrupoId1",
                principalTable: "Grupos",
                principalColumn: "GrupoId");
        }
    }
}
