using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class revueConfig : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Titre",
            schema: "Taches",
            table: "Taches",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Fonction",
            schema: "Courtiers",
            table: "AgenceTelephones",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldMaxLength: 50);

        migrationBuilder.AlterColumn<string>(
            name: "Fonction",
            schema: "Courtiers",
            table: "AgenceEmails",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldMaxLength: 50);

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 30, 15, 23, 1, 128, DateTimeKind.Unspecified).AddTicks(5240), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 30, 15, 23, 1, 128, DateTimeKind.Unspecified).AddTicks(5140), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 30, 15, 23, 1, 128, DateTimeKind.Unspecified).AddTicks(5233), new TimeSpan(0, 2, 0, 0, 0)));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Titre",
            schema: "Taches",
            table: "Taches",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200);

        migrationBuilder.AlterColumn<int>(
            name: "Fonction",
            schema: "Courtiers",
            table: "AgenceTelephones",
            type: "int",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);

        migrationBuilder.AlterColumn<int>(
            name: "Fonction",
            schema: "Courtiers",
            table: "AgenceEmails",
            type: "int",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(1190), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(991), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 5, 22, 16, 1, 14, 262, DateTimeKind.Unspecified).AddTicks(1166), new TimeSpan(0, 2, 0, 0, 0)));
    }
}
