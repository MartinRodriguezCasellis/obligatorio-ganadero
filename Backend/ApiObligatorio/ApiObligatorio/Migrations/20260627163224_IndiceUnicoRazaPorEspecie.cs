using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiObligatorio.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoRazaPorEspecie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Razas_EspecieId",
                table: "Razas");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Razas",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.CreateIndex(
                name: "UX_Razas_Especie_Nombre",
                table: "Razas",
                columns: new[] { "EspecieId", "Nombre" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Razas_Especie_Nombre",
                table: "Razas");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Razas",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "IX_Razas_EspecieId",
                table: "Razas",
                column: "EspecieId");
        }
    }
}
