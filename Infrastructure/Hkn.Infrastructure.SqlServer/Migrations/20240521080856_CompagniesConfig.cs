using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class CompagniesConfig : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            columns: new[] { "Id", "CreationDate", "CreationUserId", "EstSupprime", "Libelle", "ModificationDate", "ModificationUserId", "SuppressionDate", "SuppressionUserId" },
            values: new object[,]
            {
                { new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"), new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1832), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "MATMUT", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), null, new Guid("00000000-0000-0000-0000-000000000000") },
                { new Guid("7476a95a-c624-4f20-bbbc-81361310989e"), new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1730), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "AXA", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), null, new Guid("00000000-0000-0000-0000-000000000000") },
                { new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"), new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1825), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "ALLIANZ", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), null, new Guid("00000000-0000-0000-0000-000000000000") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"));

        migrationBuilder.DeleteData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"));

        migrationBuilder.DeleteData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"));
    }
}
