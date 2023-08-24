using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Temporaries;

/// <inheritdoc />
public partial class InitialisationTemporaries : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.EnsureSchema(
            name: "Application");

        _ = migrationBuilder.CreateTable(
            name: "Projets",
            schema: "Application",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nom = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("PK_Projets", x => x.Id);
            });

        _ = migrationBuilder.CreateTable(
            name: "Users",
            schema: "Application",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                Prenom = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Nom = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("PK_Users", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "Projets",
            schema: "Application");

        _ = migrationBuilder.DropTable(
            name: "Users",
            schema: "Application");
    }
}
