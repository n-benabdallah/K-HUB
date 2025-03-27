using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class renameLienTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LienTransaction",
                schema: "Transactions",
                table: "LiensSystempayTransactions",
                newName: "UrlTransaction");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UrlTransaction",
                schema: "Transactions",
                table: "LiensSystempayTransactions",
                newName: "LienTransaction");
        }
    }
}
