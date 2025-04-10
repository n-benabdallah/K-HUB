using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class TransactionsVirement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionsVirement",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTransfert = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DateVirement = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsVirement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsVirement_Transactions_Id",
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
                name: "TransactionsVirement",
                schema: "Transactions");
        }
    }
}
