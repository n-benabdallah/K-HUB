using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RelationAgenceAgenceEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AgenceEmails_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails",
                column: "AgenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails",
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
                name: "FK_AgenceEmails_Agences_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails");

            migrationBuilder.DropIndex(
                name: "IX_AgenceEmails_AgenceId",
                schema: "Courtiers",
                table: "AgenceEmails");
        }
    }
}
