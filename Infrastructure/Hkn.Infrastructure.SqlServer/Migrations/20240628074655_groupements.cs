using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class Groupements : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.CreateIndex(
            name: "IX_Groupements_Agences_AgenceId",
            schema: "Courtiers",
            table: "Groupements_Agences",
            column: "AgenceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Groupements_Agences",
            schema: "Courtiers");

        migrationBuilder.DropTable(
            name: "Groupements",
            schema: "Courtiers");
    }
}
