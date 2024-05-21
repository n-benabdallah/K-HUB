using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class CorrectionOnDelete2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceTelephones_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceTelephones");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceTelephones_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceTelephones",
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
                name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails");

            migrationBuilder.DropForeignKey(
                name: "FK_AgenceTelephones_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceTelephones");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceTelephones_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceTelephones",
                column: "AgenceId",
                principalSchema: "Courtiers",
                principalTable: "Agences",
                principalColumn: "Id");
        }
    }
}
