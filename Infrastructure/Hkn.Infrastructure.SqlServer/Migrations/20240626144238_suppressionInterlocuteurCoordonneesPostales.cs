using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class suppressionInterlocuteurCoordonneesPostales : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InterlocuteurCoordonneesPostales",
            schema: "Courtiers");

        migrationBuilder.CreateIndex(
            name: "IX_Interlocuteurs_AgenceId",
            schema: "Courtiers",
            table: "Interlocuteurs",
            column: "AgenceId");

        migrationBuilder.AddForeignKey(
            name: "FK_Interlocuteurs_Agences_AgenceId",
            schema: "Courtiers",
            table: "Interlocuteurs",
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
            name: "FK_Interlocuteurs_Agences_AgenceId",
            schema: "Courtiers",
            table: "Interlocuteurs");

        migrationBuilder.DropIndex(
            name: "IX_Interlocuteurs_AgenceId",
            schema: "Courtiers",
            table: "Interlocuteurs");

        migrationBuilder.CreateTable(
            name: "InterlocuteurCoordonneesPostales",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InterlocuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Bis = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Cedex = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodeCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePaysEtranger = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePostal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ComplementAdresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstActif = table.Column<bool>(type: "bit", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Latitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                LibelleCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LibelleVoie = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Longitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NumeroVoie = table.Column<int>(type: "int", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                TypeVoie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterlocuteurCoordonneesPostales", x => x.Id);
                table.ForeignKey(
                    name: "FK_InterlocuteurCoordonneesPostales_Interlocuteurs_InterlocuteurId",
                    column: x => x.InterlocuteurId,
                    principalSchema: "Courtiers",
                    principalTable: "Interlocuteurs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_InterlocuteurCoordonneesPostales_InterlocuteurId",
            schema: "Courtiers",
            table: "InterlocuteurCoordonneesPostales",
            column: "InterlocuteurId");
    }
}
