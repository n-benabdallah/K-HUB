using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class SuppressionListesIds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AgenceEmails_Agences_AgenceId",
            schema: "Courtiers",
            table: "AgenceEmails");

        migrationBuilder.DropColumn(
            name: "CoordonneesBancairesIds",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropColumn(
            name: "CoordonneesPostalesIds",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropColumn(
            name: "MomentsClesIds",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropColumn(
            name: "TelephonesIds",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceTelephones_AgenceId",
            schema: "Courtiers",
            table: "AgenceTelephones",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceMomentsCles_AgenceId",
            schema: "Courtiers",
            table: "AgenceMomentsCles",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceCoordonneesPostales_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesPostales",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceCoordonneesBancaires_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesBancaires",
            column: "AgenceId");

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
            name: "FK_AgenceMomentsCles_Agences_AgenceId",
            schema: "Courtiers",
            table: "AgenceMomentsCles",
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
            name: "FK_AgenceMomentsCles_Agences_AgenceId",
            schema: "Courtiers",
            table: "AgenceMomentsCles");

        migrationBuilder.DropForeignKey(
            name: "FK_AgenceTelephones_Agences_AgenceId",
            schema: "Courtiers",
            table: "AgenceTelephones");

        migrationBuilder.DropIndex(
            name: "IX_AgenceTelephones_AgenceId",
            schema: "Courtiers",
            table: "AgenceTelephones");

        migrationBuilder.DropIndex(
            name: "IX_AgenceMomentsCles_AgenceId",
            schema: "Courtiers",
            table: "AgenceMomentsCles");

        migrationBuilder.DropIndex(
            name: "IX_AgenceCoordonneesPostales_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesPostales");

        migrationBuilder.DropIndex(
            name: "IX_AgenceCoordonneesBancaires_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesBancaires");

        migrationBuilder.AddColumn<string>(
            name: "CoordonneesBancairesIds",
            schema: "Courtiers",
            table: "Agences",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "CoordonneesPostalesIds",
            schema: "Courtiers",
            table: "Agences",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "MomentsClesIds",
            schema: "Courtiers",
            table: "Agences",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "TelephonesIds",
            schema: "Courtiers",
            table: "Agences",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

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
}
