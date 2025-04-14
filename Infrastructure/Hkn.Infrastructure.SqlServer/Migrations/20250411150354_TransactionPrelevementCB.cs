using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class TransactionPrelevementCB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionsPrelevementCB",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DatePrelevement = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsPrelevementCB", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementCB_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionsPrelevementCB",
                schema: "Transactions");
        }
    }
}
