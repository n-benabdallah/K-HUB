using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class CorrectionCompagnie : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agences_AgenceCompagnies_Id",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.AddColumn<Guid>(
            name: "CompagnieId",
            schema: "Courtiers",
            table: "Agences",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Agences_CompagnieId",
            schema: "Courtiers",
            table: "Agences",
            column: "CompagnieId");

        migrationBuilder.AddForeignKey(
            name: "FK_Agences_AgenceCompagnies_CompagnieId",
            schema: "Courtiers",
            table: "Agences",
            column: "CompagnieId",
            principalSchema: "Courtiers",
            principalTable: "AgenceCompagnies",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agences_AgenceCompagnies_CompagnieId",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropIndex(
            name: "IX_Agences_CompagnieId",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.DropColumn(
            name: "CompagnieId",
            schema: "Courtiers",
            table: "Agences");

        migrationBuilder.AddForeignKey(
            name: "FK_Agences_AgenceCompagnies_Id",
            schema: "Courtiers",
            table: "Agences",
            column: "Id",
            principalSchema: "Courtiers",
            principalTable: "AgenceCompagnies",
            principalColumn: "Id");
    }
}
