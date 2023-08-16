using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Petitescorrections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RelatedTacheType",
                table: "Procedures",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RelatedTacheType",
                table: "Procedures");
        }
    }
}
