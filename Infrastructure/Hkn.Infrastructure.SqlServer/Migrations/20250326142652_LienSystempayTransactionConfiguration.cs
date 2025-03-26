using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LienSystempayTransactionConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiensSystempayTransactions",
                schema: "Transactions",
                columns: table => new
                {
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystempayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LienTransaction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiensSystempayTransactions", x => new { x.ModuleId, x.SystempayId });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiensSystempayTransactions",
                schema: "Transactions");

        }
    }
}
