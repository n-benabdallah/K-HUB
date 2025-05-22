using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LotsConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Transactions",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.RenameColumn(
                name: "DateVirement",
                schema: "Transactions",
                table: "TransactionsVirement",
                newName: "VirementDate");

            migrationBuilder.RenameColumn(
                name: "DateTransfert",
                schema: "Transactions",
                table: "TransactionsVirement",
                newName: "TransfertDate");

            migrationBuilder.RenameColumn(
                name: "DateTransfert",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                newName: "TransfertDate");

            migrationBuilder.RenameColumn(
                name: "DatePrelevement",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                newName: "PrelevementDate");

            migrationBuilder.RenameColumn(
                name: "DatePrelevement",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                newName: "PrelevementDate");

            migrationBuilder.RenameColumn(
                name: "DateExpirationLien",
                schema: "Transactions",
                table: "TransactionsCB",
                newName: "ExpirationLienDate");

            migrationBuilder.RenameColumn(
                name: "DateTransaction",
                schema: "Transactions",
                table: "Transactions",
                newName: "TransactionDate");

            migrationBuilder.RenameColumn(
                name: "DateTransfert",
                schema: "Transactions",
                table: "LotsPrelevements",
                newName: "TransfertDate");

            migrationBuilder.AddColumn<Guid>(
                name: "LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationDate",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "EstSupprime",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationDate",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<int>(
                name: "NombreTransactions",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "SommeTotale",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsPrelevementSepa_LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                column: "LotId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionsPrelevementSepa_LotsPrelevements_LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                column: "LotId",
                principalSchema: "Transactions",
                principalTable: "LotsPrelevements",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransactionsPrelevementSepa_LotsPrelevements_LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa");

            migrationBuilder.DropIndex(
                name: "IX_TransactionsPrelevementSepa_LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa");

            migrationBuilder.DropColumn(
                name: "LotId",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "EstSupprime",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "NombreTransactions",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "SommeTotale",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "SuppressionDate",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.DropColumn(
                name: "SuppressionToken",
                schema: "Transactions",
                table: "LotsPrelevements");

            migrationBuilder.RenameColumn(
                name: "VirementDate",
                schema: "Transactions",
                table: "TransactionsVirement",
                newName: "DateVirement");

            migrationBuilder.RenameColumn(
                name: "TransfertDate",
                schema: "Transactions",
                table: "TransactionsVirement",
                newName: "DateTransfert");

            migrationBuilder.RenameColumn(
                name: "TransfertDate",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                newName: "DateTransfert");

            migrationBuilder.RenameColumn(
                name: "PrelevementDate",
                schema: "Transactions",
                table: "TransactionsPrelevementSepa",
                newName: "DatePrelevement");

            migrationBuilder.RenameColumn(
                name: "PrelevementDate",
                schema: "Transactions",
                table: "TransactionsPrelevementCB",
                newName: "DatePrelevement");

            migrationBuilder.RenameColumn(
                name: "ExpirationLienDate",
                schema: "Transactions",
                table: "TransactionsCB",
                newName: "DateExpirationLien");

            migrationBuilder.RenameColumn(
                name: "TransactionDate",
                schema: "Transactions",
                table: "Transactions",
                newName: "DateTransaction");

            migrationBuilder.RenameColumn(
                name: "TransfertDate",
                schema: "Transactions",
                table: "LotsPrelevements",
                newName: "DateTransfert");

            migrationBuilder.AddColumn<string>(
                name: "Transactions",
                schema: "Transactions",
                table: "LotsPrelevements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
