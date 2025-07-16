using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LienSystempayAbonnementBornable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "EstSupprime",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstActif",
                schema: "Transactions",
                table: "Abonnements",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.DropColumn(
                name: "EstSupprime",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.DropColumn(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.DropColumn(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.DropColumn(
                name: "EstActif",
                schema: "Transactions",
                table: "Abonnements");
        }
    }
}
