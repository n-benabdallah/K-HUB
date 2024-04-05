using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class AuditableUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CreationUserId",
            table: "LiensTaches",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ModificationUserId",
            table: "LiensTaches",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionUserId",
            table: "LiensTaches",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "CreationUserId",
            table: "LiensRelances",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ModificationUserId",
            table: "LiensRelances",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionUserId",
            table: "LiensRelances",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "CreationUserId",
            table: "LiensNotes",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "ModificationUserId",
            table: "LiensNotes",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "SuppressionUserId",
            table: "LiensNotes",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreationUserId",
            table: "LiensTaches");

        migrationBuilder.DropColumn(
            name: "ModificationUserId",
            table: "LiensTaches");

        migrationBuilder.DropColumn(
            name: "SuppressionUserId",
            table: "LiensTaches");

        migrationBuilder.DropColumn(
            name: "CreationUserId",
            table: "LiensRelances");

        migrationBuilder.DropColumn(
            name: "ModificationUserId",
            table: "LiensRelances");

        migrationBuilder.DropColumn(
            name: "SuppressionUserId",
            table: "LiensRelances");

        migrationBuilder.DropColumn(
            name: "CreationUserId",
            table: "LiensNotes");

        migrationBuilder.DropColumn(
            name: "ModificationUserId",
            table: "LiensNotes");

        migrationBuilder.DropColumn(
            name: "SuppressionUserId",
            table: "LiensNotes");
    }
}
