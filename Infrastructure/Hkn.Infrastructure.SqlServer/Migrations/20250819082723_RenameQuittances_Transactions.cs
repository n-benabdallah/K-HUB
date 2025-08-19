using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RenameQuittances_Transactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiensQuittances_Transactions",
                schema: "Compta");

            migrationBuilder.CreateTable(
                name: "Quittances_Transactions",
                schema: "Compta",
                columns: table => new
                {
                    QuittanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quittances_Transactions", x => new { x.QuittanceId, x.TransactionId });
                    table.ForeignKey(
                        name: "FK_Quittances_Transactions_Quittances_QuittanceId",
                        column: x => x.QuittanceId,
                        principalSchema: "Compta",
                        principalTable: "Quittances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Quittances_Transactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quittances_Transactions_TransactionId",
                schema: "Compta",
                table: "Quittances_Transactions",
                column: "TransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Quittances_Transactions",
                schema: "Compta");

            migrationBuilder.CreateTable(
                name: "LiensQuittances_Transactions",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuittanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensQuittances_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiensQuittances_Transactions_Quittances_QuittanceId",
                        column: x => x.QuittanceId,
                        principalSchema: "Compta",
                        principalTable: "Quittances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LiensQuittances_Transactions_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiensQuittances_Transactions_QuittanceId",
                schema: "Compta",
                table: "LiensQuittances_Transactions",
                column: "QuittanceId");

            migrationBuilder.CreateIndex(
                name: "IX_LiensQuittances_Transactions_TransactionId",
                schema: "Compta",
                table: "LiensQuittances_Transactions",
                column: "TransactionId");
        }
    }
}
