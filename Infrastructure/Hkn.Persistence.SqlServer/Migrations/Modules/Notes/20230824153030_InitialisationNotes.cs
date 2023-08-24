using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Notes;

/// <inheritdoc />
public partial class InitialisationNotes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.EnsureSchema(
            name: "Notes");

        _ = migrationBuilder.CreateTable(
            name: "Notes",
            schema: "Notes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Related = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Criticite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Visibilite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("PK_Notes", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "Notes",
            schema: "Notes");
    }
}
