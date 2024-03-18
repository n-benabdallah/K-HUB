using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LiaisonsAuditableEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationDate",
                table: "LiaisonsTaches",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "EstSupprime",
                table: "LiaisonsTaches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationDate",
                table: "LiaisonsTaches",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuppressionDate",
                table: "LiaisonsTaches",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationDate",
                table: "LiaisonsNotes",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "EstSupprime",
                table: "LiaisonsNotes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationDate",
                table: "LiaisonsNotes",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuppressionDate",
                table: "LiaisonsNotes",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "LiaisonsTaches");

            migrationBuilder.DropColumn(
                name: "EstSupprime",
                table: "LiaisonsTaches");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                table: "LiaisonsTaches");

            migrationBuilder.DropColumn(
                name: "SuppressionDate",
                table: "LiaisonsTaches");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "LiaisonsNotes");

            migrationBuilder.DropColumn(
                name: "EstSupprime",
                table: "LiaisonsNotes");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                table: "LiaisonsNotes");

            migrationBuilder.DropColumn(
                name: "SuppressionDate",
                table: "LiaisonsNotes");
        }
    }
}
