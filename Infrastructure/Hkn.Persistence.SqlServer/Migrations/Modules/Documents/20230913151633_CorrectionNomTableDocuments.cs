using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Documents
{
    /// <inheritdoc />
    public partial class CorrectionNomTableDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Notes",
                schema: "Documents",
                table: "Notes");

            migrationBuilder.RenameTable(
                name: "Notes",
                schema: "Documents",
                newName: "Documents",
                newSchema: "Documents");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Documents",
                schema: "Documents",
                table: "Documents",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Documents",
                schema: "Documents",
                table: "Documents");

            migrationBuilder.RenameTable(
                name: "Documents",
                schema: "Documents",
                newName: "Notes",
                newSchema: "Documents");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Notes",
                schema: "Documents",
                table: "Notes",
                column: "Id");
        }
    }
}
