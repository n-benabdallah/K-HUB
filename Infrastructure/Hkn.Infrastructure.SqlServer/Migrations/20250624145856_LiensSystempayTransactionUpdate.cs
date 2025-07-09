using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LiensSystempayTransactionUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiensSystempayTransactions",
                schema: "Transactions");

            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactionsCB",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UrlTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactionsCB", x => new { x.ModuleId, x.SystempayId });
                });

            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactionsPrelevementCB",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UrlTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactionsPrelevementCB", x => new { x.ModuleId, x.SystempayId });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiensSystempayTransactionsCB",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "LiensSystempayTransactionsPrelevementCB",
                schema: "Transactions");

            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactions",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UrlTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactions", x => new { x.ModuleId, x.SystempayId });
                });
        }
    }
}
