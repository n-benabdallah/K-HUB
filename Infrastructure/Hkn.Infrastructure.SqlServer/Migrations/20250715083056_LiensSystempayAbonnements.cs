using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LiensSystempayAbonnements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LienSystempayAbonnement",
                schema: "Transactions",
                table: "LienSystempayAbonnement");

            migrationBuilder.RenameTable(
                name: "LienSystempayAbonnement",
                schema: "Transactions",
                newName: "LiensSystempayAbonnements",
                newSchema: "Transactions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LiensSystempayAbonnements",
                schema: "Transactions",
                table: "LiensSystempayAbonnements",
                columns: new[] { "ModuleId", "SystempayId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LiensSystempayAbonnements",
                schema: "Transactions",
                table: "LiensSystempayAbonnements");

            migrationBuilder.RenameTable(
                name: "LiensSystempayAbonnements",
                schema: "Transactions",
                newName: "LienSystempayAbonnement",
                newSchema: "Transactions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LienSystempayAbonnement",
                schema: "Transactions",
                table: "LienSystempayAbonnement",
                columns: new[] { "ModuleId", "SystempayId" });
        }
    }
}
