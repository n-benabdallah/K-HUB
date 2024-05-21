using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class RemigrationTotale : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Courtiers");

        migrationBuilder.EnsureSchema(
            name: "Relances");

        migrationBuilder.EnsureSchema(
            name: "Notes");

        migrationBuilder.EnsureSchema(
            name: "Taches");

        migrationBuilder.CreateTable(
            name: "AgenceCompagnies",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
            name: "LiensHangfireRelances",
            schema: "Relances",
            columns: table => new
            {
                ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                HangfireId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                DateExecution = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LiensHangfireRelances", x => new { x.ModuleId, x.HangfireId });
            });

        migrationBuilder.CreateTable(
            name: "LiensNotes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Module = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LiensNotes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "LiensRelances",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Module = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LiensRelances", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "LiensTaches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Module = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoucheMetierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LiensTaches", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Notes",
            schema: "Notes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Criticite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Visibilite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PublicationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Relances",
            schema: "Relances",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Frequence = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Methode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Relances", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Taches",
            schema: "Taches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PersonneAffecteeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Titre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Criticite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Categorie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PublicationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                AffectationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DebutTraitementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                FinTraitementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Taches", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Agences",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RaisonSociale = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                NomCommercial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Orias = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Siren = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CapitalSocial = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                RCS = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                table.ForeignKey(
                    name: "FK_Agences_AgenceCompagnies_Id",
                    column: x => x.Id,
                    principalSchema: "Courtiers",
                    principalTable: "AgenceCompagnies",
                    principalColumn: "Id");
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
                table.ForeignKey(
                    name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                    column: x => x.AgenceId,
                    principalSchema: "Courtiers",
                    principalTable: "Agences",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AgenceCoordonneesPostales",
            schema: "Courtiers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                table.ForeignKey(
                    name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                    column: x => x.AgenceId,
                    principalSchema: "Courtiers",
                    principalTable: "Agences",
                    principalColumn: "Id");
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
                table.ForeignKey(
                    name: "FK_AgenceEmails_Agences_AgenceId",
                    column: x => x.AgenceId,
                    principalSchema: "Courtiers",
                    principalTable: "Agences",
                    principalColumn: "Id");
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
                table.ForeignKey(
                    name: "FK_AgenceMomentsCles_Agences_AgenceId",
                    column: x => x.AgenceId,
                    principalSchema: "Courtiers",
                    principalTable: "Agences",
                    principalColumn: "Id");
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
                table.ForeignKey(
                    name: "FK_AgenceTelephones_Agences_AgenceId",
                    column: x => x.AgenceId,
                    principalSchema: "Courtiers",
                    principalTable: "Agences",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_AgenceCoordonneesBancaires_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesBancaires",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceCoordonneesPostales_AgenceId",
            schema: "Courtiers",
            table: "AgenceCoordonneesPostales",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceEmails_AgenceId",
            schema: "Courtiers",
            table: "AgenceEmails",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceMomentsCles_AgenceId",
            schema: "Courtiers",
            table: "AgenceMomentsCles",
            column: "AgenceId");

        migrationBuilder.CreateIndex(
            name: "IX_AgenceTelephones_AgenceId",
            schema: "Courtiers",
            table: "AgenceTelephones",
            column: "AgenceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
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
            name: "AgenceTelephones",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "LiensHangfireRelances",
            schema: "Relances");

        migrationBuilder.DropTable(
            name: "LiensNotes");

        migrationBuilder.DropTable(
            name: "LiensRelances");

        migrationBuilder.DropTable(
            name: "LiensTaches");

        migrationBuilder.DropTable(
            name: "Notes",
            schema: "Notes");

        migrationBuilder.DropTable(
            name: "Relances",
            schema: "Relances");

        migrationBuilder.DropTable(
            name: "Taches",
            schema: "Taches");

        migrationBuilder.DropTable(
            name: "Agences",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "AgenceCompagnies",
            schema: "Courtiers");
    }
}
