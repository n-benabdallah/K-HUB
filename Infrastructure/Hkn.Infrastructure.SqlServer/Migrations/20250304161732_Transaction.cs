using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class Transaction : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Transactions");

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
                Libelle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                HokenRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DateTransaction = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Transactions",
            schema: "Transactions");
    }
}
