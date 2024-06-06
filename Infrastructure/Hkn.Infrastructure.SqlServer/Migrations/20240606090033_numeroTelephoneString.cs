using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class numeroTelephoneString : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "NumeroTelephone",
            schema: "Courtiers",
            table: "AgenceTelephones",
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
            value: new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7976), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7876), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7971), new TimeSpan(0, 2, 0, 0, 0)));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "NumeroTelephone",
            schema: "Courtiers",
            table: "AgenceTelephones",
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
            value: new DateTimeOffset(new DateTime(2024, 6, 5, 15, 38, 41, 359, DateTimeKind.Unspecified).AddTicks(9873), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 6, 5, 15, 38, 41, 359, DateTimeKind.Unspecified).AddTicks(9772), new TimeSpan(0, 2, 0, 0, 0)));

        migrationBuilder.UpdateData(
            schema: "Courtiers",
            table: "AgenceCompagnies",
            keyColumn: "Id",
            keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
            column: "CreationDate",
            value: new DateTimeOffset(new DateTime(2024, 6, 5, 15, 38, 41, 359, DateTimeKind.Unspecified).AddTicks(9868), new TimeSpan(0, 2, 0, 0, 0)));
    }
}
