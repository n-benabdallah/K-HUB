using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class NotesTachesModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Notes");

            migrationBuilder.EnsureSchema(
                name: "Taches");

            migrationBuilder.CreateTable(
                name: "LiaisonsNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExterneSystemeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExterneSysteme = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoucheMetier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CoucheMetierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiaisonsNotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiaisonsTaches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExterneSystemeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExterneSysteme = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoucheMetier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CoucheMetierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiaisonsTaches", x => x.Id);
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiaisonsNotes");

            migrationBuilder.DropTable(
                name: "LiaisonsTaches");

            migrationBuilder.DropTable(
                name: "Notes",
                schema: "Notes");

            migrationBuilder.DropTable(
                name: "Taches",
                schema: "Taches");
        }
    }
}
