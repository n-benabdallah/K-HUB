using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class CourtiersCorrections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MomentClesIds",
                schema: "Courtiers",
                table: "Agences",
                newName: "MomentsClesIds");

            migrationBuilder.RenameColumn(
                name: "CoordonneesPostalesId",
                schema: "Courtiers",
                table: "Agences",
                newName: "CoordonneesPostalesIds");

            migrationBuilder.AlterColumn<string>(
                name: "RCS",
                schema: "Courtiers",
                table: "Agences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "NomCommercial",
                schema: "Courtiers",
                table: "Agences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CompagnieId",
                schema: "Courtiers",
                table: "Agences",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "CapitalSocial",
                schema: "Courtiers",
                table: "Agences",
                type: "int",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MomentsClesIds",
                schema: "Courtiers",
                table: "Agences",
                newName: "MomentClesIds");

            migrationBuilder.RenameColumn(
                name: "CoordonneesPostalesIds",
                schema: "Courtiers",
                table: "Agences",
                newName: "CoordonneesPostalesId");

            migrationBuilder.AlterColumn<string>(
                name: "RCS",
                schema: "Courtiers",
                table: "Agences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NomCommercial",
                schema: "Courtiers",
                table: "Agences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<Guid>(
                name: "CompagnieId",
                schema: "Courtiers",
                table: "Agences",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CapitalSocial",
                schema: "Courtiers",
                table: "Agences",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
