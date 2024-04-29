using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class CoucheCourtiersAgences : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Courtiers");

        migrationBuilder.CreateTable(
            name: "AgenceCompagnies",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceCompagnies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AgenceCoordonneesBancaires",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Titulaire = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Domiciliation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Iban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Bic = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EstActif = table.Column<bool>(type: "bit", nullable: false),
                DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceCoordonneesBancaires", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AgenceCoordonneesPostales",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NumeroVoie = table.Column<int>(type: "int", nullable: false),
                Bis = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                TypeVoie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LibelleVoie = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ComplementAdresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CodeCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePostal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LibelleCommune = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Cedex = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CodePaysEtranger = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Latitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Longitude = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EstActif = table.Column<bool>(type: "bit", nullable: false),
                DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceCoordonneesPostales", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AgenceEmails",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                AdresseMail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Fonction = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceEmails", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AgenceMomentsCles",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Moment = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                Date = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceMomentsCles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Agences",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RaisonSociale = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                NomCommercial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Orias = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Siren = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CompagnieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CapitalSocial = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                RCS = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CoordonneesPostalesId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CoordonneesBancairesIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EmailsIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TelephonesIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MomentClesIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Groupements_AgencesIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Agences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AgenceTelephones",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                NumeroTelephone = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                Fonction = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AgenceTelephones", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AgenceCompagnies",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceCoordonneesBancaires",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceCoordonneesPostales",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceEmails",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceMomentsCles",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "Agences",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceTelephones",
            schema: "Courtiers");
    }
}
