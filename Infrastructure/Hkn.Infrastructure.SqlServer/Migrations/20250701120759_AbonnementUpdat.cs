using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AbonnementUpdat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsPrelevementCB_AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                column: "AbonnementId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionsPrelevementCB_Abonnements_AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                column: "AbonnementId",
                principalSchema: "Transactions",
                principalTable: "Abonnements",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransactionsPrelevementCB_Abonnements_AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB");

            migrationBuilder.DropIndex(
                name: "IX_TransactionsPrelevementCB_AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB");

            migrationBuilder.DropColumn(
                name: "AbonnementId",
                schema: "Transactions",
                table: "TransactionsPrelevementCB");
        }
    }
}
