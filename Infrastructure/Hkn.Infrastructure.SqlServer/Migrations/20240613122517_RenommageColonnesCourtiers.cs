using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RenommageColonnesCourtiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Moment",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                newName: "Evenement");

            migrationBuilder.RenameColumn(
                name: "Date",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                newName: "MomentDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MomentDate",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "Evenement",
                schema: "Courtiers",
                table: "AgenceMomentsCles",
                newName: "Moment");
        }
    }
}
