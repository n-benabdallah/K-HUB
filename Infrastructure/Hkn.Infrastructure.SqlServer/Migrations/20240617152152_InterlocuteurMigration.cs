using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class InterlocuteurMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Interlocuteurs",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Civilite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Interlocuteurs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "InterlocuteurCoordonneesPostales",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InterlocuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                NumeroVoie = table.Column<int>(type: "int", nullable: false),
                Bis = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                TypeVoie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LibelleVoie = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ComplementAdresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CodeCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePostal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LibelleCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Cedex = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePaysEtranger = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Latitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Longitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EstActif = table.Column<bool>(type: "bit", nullable: false),
                DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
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

        migrationBuilder.CreateTable(
            name: "InterlocuteurEmails",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InterlocuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                AdresseMail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Fonction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterlocuteurEmails", x => x.Id);
                table.ForeignKey(
                    name: "FK_InterlocuteurEmails_Interlocuteurs_InterlocuteurId",
                    column: x => x.InterlocuteurId,
                    principalSchema: "Courtiers",
                    principalTable: "Interlocuteurs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InterlocuteurTelephones",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InterlocuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                NumeroTelephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Fonction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterlocuteurTelephones", x => x.Id);
                table.ForeignKey(
                    name: "FK_InterlocuteurTelephones_Interlocuteurs_InterlocuteurId",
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

        migrationBuilder.CreateIndex(
            name: "IX_InterlocuteurEmails_InterlocuteurId",
            schema: "Courtiers",
            table: "InterlocuteurEmails",
            column: "InterlocuteurId");

        migrationBuilder.CreateIndex(
            name: "IX_InterlocuteurTelephones_InterlocuteurId",
            schema: "Courtiers",
            table: "InterlocuteurTelephones",
            column: "InterlocuteurId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InterlocuteurCoordonneesPostales",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "InterlocuteurEmails",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "InterlocuteurTelephones",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "Interlocuteurs",
            schema: "Courtiers");
    }
}
