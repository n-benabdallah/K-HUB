using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RibAuditable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationDate",
                schema: "Transactions",
                table: "TransactionsRib",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "EstSupprime",
                schema: "Transactions",
                table: "TransactionsRib",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationDate",
                schema: "Transactions",
                table: "TransactionsRib",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "TransactionsRib",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "TransactionsRib",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationDate",
                schema: "Transactions",
                table: "TransactionsRib");

            migrationBuilder.DropColumn(
                name: "EstSupprime",
                schema: "Transactions",
                table: "TransactionsRib");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                schema: "Transactions",
                table: "TransactionsRib");

            migrationBuilder.DropColumn(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "TransactionsRib");

            migrationBuilder.DropColumn(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "TransactionsRib");
        }
    }
}
