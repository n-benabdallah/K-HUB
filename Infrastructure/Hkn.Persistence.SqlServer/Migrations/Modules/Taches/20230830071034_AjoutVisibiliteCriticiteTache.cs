using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Taches
{
    /// <inheritdoc />
    public partial class AjoutVisibiliteCriticiteTache : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Criticite",
                schema: "Taches",
                table: "Taches",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Visibilite",
                schema: "Taches",
                table: "Taches",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Criticite",
                schema: "Taches",
                table: "Taches");

            migrationBuilder.DropColumn(
                name: "Visibilite",
                schema: "Taches",
                table: "Taches");
        }
    }
}
