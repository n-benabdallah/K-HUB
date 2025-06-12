using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LotVirements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LotId",
                schema: "Transactions",
                table: "TransactionsVirement",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LotsVirements",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransfertDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    NombreTransactions = table.Column<int>(type: "int", nullable: false),
                    SommeTotale = table.Column<float>(type: "real", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotsVirements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionsVirement_LotId",
                schema: "Transactions",
                table: "TransactionsVirement",
                column: "LotId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionsVirement_LotsVirements_LotId",
                schema: "Transactions",
                table: "TransactionsVirement",
                column: "LotId",
                principalSchema: "Transactions",
                principalTable: "LotsVirements",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransactionsVirement_LotsVirements_LotId",
                schema: "Transactions",
                table: "TransactionsVirement");

            migrationBuilder.DropTable(
                name: "LotsVirements",
                schema: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_TransactionsVirement_LotId",
                schema: "Transactions",
                table: "TransactionsVirement");

            migrationBuilder.DropColumn(
                name: "LotId",
                schema: "Transactions",
                table: "TransactionsVirement");
        }
    }
}
