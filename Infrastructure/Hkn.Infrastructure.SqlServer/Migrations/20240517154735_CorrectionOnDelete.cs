using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class CorrectionOnDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgenceMomentsCles_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceMomentsCles");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceMomentsCles_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgenceMomentsCles_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceMomentsCles");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceMomentsCles_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id");
        }
    }
}
