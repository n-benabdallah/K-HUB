using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Taches;

/// <inheritdoc />
public partial class InitialisationTaches : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.EnsureSchema(
            name: "Taches");

        _ = migrationBuilder.CreateTable(
            name: "Procedures",
            schema: "Taches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RelatedTacheType = table.Column<int>(type: "int", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PointClefs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Titre = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                Synopsis = table.Column<string>(type: "nvarchar(max)", maxLength: 4096, nullable: false),
                Corpus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("PK_Procedures", x => x.Id);
            });

        _ = migrationBuilder.CreateTable(
            name: "Taches",
            schema: "Taches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Related = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Titre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AffectationUtilisateurId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("PK_Taches", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "Procedures",
            schema: "Taches");

        _ = migrationBuilder.DropTable(
            name: "Taches",
            schema: "Taches");
    }
}
