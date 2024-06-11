using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RevueConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Groupements_AgencesIds",
                schema: "Courtiers",
                table: "Agences");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensTaches",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensRelances",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensNotes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroTelephone",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "Agences",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceEmails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                schema: "Courtiers",
                table: "AgenceEmails",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "LibelleCommune",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "DebutDate",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "Iban",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "nvarchar(34)",
                maxLength: 34,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "DebutDate",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Bic",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCompagnies",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null });

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null });

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), new Guid("5e2f5e8b-7380-49d4-8ea4-40a40c99995a"), null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensTaches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensRelances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                table: "LiensNotes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NumeroTelephone",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                schema: "Courtiers",
                table: "AgenceTelephones",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "Agences",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Groupements_AgencesIds",
                schema: "Courtiers",
                table: "Agences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceEmails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                schema: "Courtiers",
                table: "AgenceEmails",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LibelleCommune",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "DebutDate",
                schema: "Courtiers",
                table: "AgenceCoordonneesPostales",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Iban",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(34)",
                oldMaxLength: 34);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "DebutDate",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<string>(
                name: "Bic",
                schema: "Courtiers",
                table: "AgenceCoordonneesBancaires",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<Guid>(
                name: "SuppressionUserId",
                schema: "Courtiers",
                table: "AgenceCompagnies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("4ce6be9f-8a43-4103-a86a-5ddd75eef014"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7976), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("7476a95a-c624-4f20-bbbc-81361310989e"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7876), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.UpdateData(
                schema: "Courtiers",
                table: "AgenceCompagnies",
                keyColumn: "Id",
                keyValue: new Guid("ec48e34d-53ec-42a1-97c7-ae0307c8229c"),
                columns: new[] { "CreationDate", "CreationUserId", "ModificationUserId", "SuppressionUserId" },
                values: new object[] { new DateTimeOffset(new DateTime(2024, 6, 6, 11, 0, 33, 338, DateTimeKind.Unspecified).AddTicks(7971), new TimeSpan(0, 2, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000") });
        }
    }
}
