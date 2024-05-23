using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class SuppressionToken : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Taches",
            table: "Taches",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Relances",
            table: "Relances",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Notes",
            table: "Notes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            table: "LiensTaches",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            table: "LiensRelances",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            table: "LiensNotes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceTelephones",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "Agences",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceEmails",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCoordonneesPostales",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCoordonneesBancaires",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCompagnies",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
            columns: new[] { "CreationDate", "SuppressionToken" },
            values: new object[] { new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(1190), new TimeSpan(0, 2, 0, 0, 0)), null });

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            columns: new[] { "CreationDate", "SuppressionToken" },
            values: new object[] { new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(991), new TimeSpan(0, 2, 0, 0, 0)), null });

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            columns: new[] { "CreationDate", "SuppressionToken" },
            values: new object[] { new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(1166), new TimeSpan(0, 2, 0, 0, 0)), null });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Taches",
            table: "Taches");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Relances",
            table: "Relances");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Notes",
            table: "Notes");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            table: "LiensTaches");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            table: "LiensRelances");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            table: "LiensNotes");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceTelephones");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceEmails");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCoordonneesPostales");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCoordonneesBancaires");

        migrationBuilder.DropColumn(
            name: "SuppressionToken",
            schema: "Courtiers",
            table: "AgenceCompagnies");

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1832), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1730), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 21, 10, 8, 56, 17, DateTimeKind.Unspecified).AddTicks(1825), new TimeSpan(0, 2, 0, 0, 0)));
    }
}
