using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Quittance_Transaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quittances_Transactions_Quittances_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Quittances_Transactions",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.AlterColumn<Guid>(
                name: "QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DateAffectation",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DossierId",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<float>(
                name: "Montant",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Quittances_Transactions",
                schema: "Compta",
                table: "Quittances_Transactions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Quittances_Transactions_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions",
                column: "QuittanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quittances_Transactions_Quittances_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions",
                column: "QuittanceId",
                principalSchema: "Compta",
                principalTable: "Quittances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quittances_Transactions_Quittances_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Quittances_Transactions",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Quittances_Transactions_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropColumn(
                name: "DateAffectation",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropColumn(
                name: "DossierId",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.DropColumn(
                name: "Montant",
                schema: "Compta",
                table: "Quittances_Transactions");

            migrationBuilder.AlterColumn<Guid>(
                name: "QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Quittances_Transactions",
                schema: "Compta",
                table: "Quittances_Transactions",
                columns: new[] { "QuittanceId", "TransactionId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Quittances_Transactions_Quittances_QuittanceId",
                schema: "Compta",
                table: "Quittances_Transactions",
                column: "QuittanceId",
                principalSchema: "Compta",
                principalTable: "Quittances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
