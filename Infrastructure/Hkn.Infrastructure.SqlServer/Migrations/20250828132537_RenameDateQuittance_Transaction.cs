using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RenameDateQuittance_Transaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateAffectation",
                schema: "Compta",
                table: "Quittances_Transactions",
                newName: "AffectationDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AffectationDate",
                schema: "Compta",
                table: "Quittances_Transactions",
                newName: "DateAffectation");
        }
    }
}
