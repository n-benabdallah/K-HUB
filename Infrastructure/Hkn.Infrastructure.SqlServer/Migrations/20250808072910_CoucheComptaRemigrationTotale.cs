using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class CoucheComptaRemigrationTotale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Transactions");

            migrationBuilder.EnsureSchema(
                name: "Courtiers");

            migrationBuilder.EnsureSchema(
                name: "Compta");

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
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgenceCompagnies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CBInfos",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Pan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EstActif = table.Column<bool>(type: "bit", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CBInfos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Echeances",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MontantTotal = table.Column<float>(type: "real", nullable: false),
                    RestantDu = table.Column<float>(type: "real", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    MEDDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SUSPDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RNPPDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Echeances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groupements",
                schema: "Courtiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_Groupements", x => x.Id);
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
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensRelances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiensSystempayAbonnements",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayAbonnements", x => new { x.ModuleId, x.SystempayId });
                });

            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactionsCB",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UrlTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactionsCB", x => new { x.ModuleId, x.SystempayId });
                });

            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactionsPrelevementCB",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UrlTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactionsPrelevementCB", x => new { x.ModuleId, x.SystempayId });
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
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModificationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SuppressionUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensTaches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LotsPrelevements",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransfertDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    NombreTransactions = table.Column<int>(type: "int", nullable: false),
                    SommeTotale = table.Column<float>(type: "real", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotsPrelevements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LotsVirements",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransfertDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    NombreTransactions = table.Column<int>(type: "int", nullable: false),
                    SommeTotale = table.Column<float>(type: "real", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotsVirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mandats",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RumId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ICS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HokenRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DernierPrelevementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstActif = table.Column<bool>(type: "bit", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mandats", x => x.Id);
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
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    Titre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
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
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Montant = table.Column<float>(type: "real", nullable: false),
                    Devise = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    HokenRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsRib",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Titulaire = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Domiciliation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Iban = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    Bic = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsRib", x => x.Id);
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
                    CompagnieId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CapitalSocial = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                    RCS = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_Agences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Agences_AgenceCompagnies_CompagnieId",
                        column: x => x.CompagnieId,
                        principalSchema: "Courtiers",
                        principalTable: "AgenceCompagnies",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Abonnements",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontantInitial = table.Column<float>(type: "real", nullable: false),
                    MontantRecurrent = table.Column<float>(type: "real", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Frequence = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PrelevementJour = table.Column<int>(type: "int", nullable: false),
                    CBInfosId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EstActif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abonnements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Abonnements_CBInfos_CBInfosId",
                        column: x => x.CBInfosId,
                        principalSchema: "Transactions",
                        principalTable: "CBInfos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Quittances",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContratId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientSommeTTC = table.Column<float>(type: "real", nullable: false),
                    EcheanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quittances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quittances_Echeances_EcheanceId",
                        column: x => x.EcheanceId,
                        principalSchema: "Compta",
                        principalTable: "Echeances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsCB",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpirationLienDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsCB", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsCB_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsPrelevementSepa",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MandatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransfertDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PrelevementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsPrelevementSepa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementSepa_LotsPrelevements_LotId",
                        column: x => x.LotId,
                        principalSchema: "Transactions",
                        principalTable: "LotsPrelevements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementSepa_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsVirement",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransfertDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    VirementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsVirement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsVirement_LotsVirements_LotId",
                        column: x => x.LotId,
                        principalSchema: "Transactions",
                        principalTable: "LotsVirements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransactionsVirement_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    Iban = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    Bic = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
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
                    table.PrimaryKey("PK_AgenceCoordonneesBancaires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgenceCoordonneesBancaires_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    table.PrimaryKey("PK_AgenceCoordonneesPostales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgenceCoordonneesPostales_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AgenceEmails",
                schema: "Courtiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_AgenceEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgenceEmails_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AgenceMomentsCles",
                schema: "Courtiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Evenement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MomentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgenceMomentsCles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgenceMomentsCles_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AgenceTelephones",
                schema: "Courtiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_AgenceTelephones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgenceTelephones_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Groupements_Agences",
                schema: "Courtiers",
                columns: table => new
                {
                    GroupementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groupements_Agences", x => new { x.GroupementId, x.AgenceId });
                    table.ForeignKey(
                        name: "FK_Groupements_Agences_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Groupements_Agences_Groupements_GroupementId",
                        column: x => x.GroupementId,
                        principalSchema: "Courtiers",
                        principalTable: "Groupements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                    table.ForeignKey(
                        name: "FK_Interlocuteurs_Agences_AgenceId",
                        column: x => x.AgenceId,
                        principalSchema: "Courtiers",
                        principalTable: "Agences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsPrelevementCB",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrelevementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AbonnementId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsPrelevementCB", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementCB_Abonnements_AbonnementId",
                        column: x => x.AbonnementId,
                        principalSchema: "Transactions",
                        principalTable: "Abonnements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementCB_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LiensQuittances_Transactions",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuittanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensQuittances_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiensQuittances_Transactions_Quittances_QuittanceId",
                        column: x => x.QuittanceId,
                        principalSchema: "Compta",
                        principalTable: "Quittances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LiensQuittances_Transactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuittancesAssurance",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompagnieHT = table.Column<float>(type: "real", nullable: false),
                    CompagnieTTC = table.Column<float>(type: "real", nullable: false),
                    HokenCommission = table.Column<float>(type: "real", nullable: false),
                    CourtierHonoraires = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuittancesAssurance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuittancesAssurance_Quittances_Id",
                        column: x => x.Id,
                        principalSchema: "Compta",
                        principalTable: "Quittances",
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

            migrationBuilder.InsertData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "EstSupprime", "Libelle", "ModificationDate", "ModificationUserId", "SuppressionDate", "SuppressionToken", "SuppressionUserId" },
                values: new object[,]
                {
                    { new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), false, "MATMUT", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null, null, null },
                    { new Guid("7476a95a-c624-4f20-bbbc-81361310989e"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), false, "AXA", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null, null, null },
                    { new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), false, "ALLIANZ", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Abonnements_CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                column: "CBInfosId");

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
                name: "IX_Agences_CompagnieId",
                schema: "Courtiers",
                table: "Agences",
                column: "CompagnieId");

            migrationBuilder.CreateIndex(
                name: "IX_AgenceTelephones_AgenceId",
                schema: "Courtiers",
                table: "AgenceTelephones",
                column: "AgenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Groupements_Agences_AgenceId",
                schema: "Courtiers",
                table: "Groupements_Agences",
                column: "AgenceId");

            migrationBuilder.CreateIndex(
                name: "IX_InterlocuteurEmails_InterlocuteurId",
                schema: "Courtiers",
                table: "InterlocuteurEmails",
                column: "InterlocuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_Interlocuteurs_AgenceId",
                schema: "Courtiers",
                table: "Interlocuteurs",
                column: "AgenceId");

            migrationBuilder.CreateIndex(
                name: "IX_InterlocuteurTelephones_InterlocuteurId",
                schema: "Courtiers",
                table: "InterlocuteurTelephones",
                column: "InterlocuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_LiensQuittances_Transactions_QuittanceId",
                schema: "Compta",
                table: "LiensQuittances_Transactions",
                column: "QuittanceId");

            migrationBuilder.CreateIndex(
                name: "IX_LiensQuittances_Transactions_TransactionId",
                schema: "Compta",
                table: "LiensQuittances_Transactions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Quittances_EcheanceId",
                schema: "Compta",
                table: "Quittances",
                column: "EcheanceId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsPrelevementCB_AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                column: "AbonnementId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsPrelevementSepa_LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                column: "LotId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsVirement_LotId",
                schema: "Transactions",
                table: "TransactionsVirement",
                column: "LotId");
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
                name: "Groupements_Agences",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "InterlocuteurEmails",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "InterlocuteurTelephones",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "LiensHangfireRelances",
                schema: "Relances");

            migrationBuilder.DropTable(
                name: "LiensNotes");

            migrationBuilder.DropTable(
                name: "LiensQuittances_Transactions",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "LiensRelances");

            migrationBuilder.DropTable(
                name: "LiensSystempayAbonnements",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LiensSystempayTransactionsCB",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LiensSystempayTransactionsPrelevementCB",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LiensTaches");

            migrationBuilder.DropTable(
                name: "Mandats",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "Notes",
                schema: "Notes");

            migrationBuilder.DropTable(
                name: "QuittancesAssurance",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "Relances",
                schema: "Relances");

            migrationBuilder.DropTable(
                name: "Taches",
                schema: "Taches");

            migrationBuilder.DropTable(
                name: "TransactionsCB",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionsPrelevementCB",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionsPrelevementSepa",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionsRib",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionsVirement",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "Groupements",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "Interlocuteurs",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "Quittances",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "Abonnements",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LotsPrelevements",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LotsVirements",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "Transactions",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "Agences",
                schema: "Courtiers");

            migrationBuilder.DropTable(
                name: "Echeances",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "CBInfos",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "AgenceCompagnies",
                schema: "Courtiers");
        }
    }
}
