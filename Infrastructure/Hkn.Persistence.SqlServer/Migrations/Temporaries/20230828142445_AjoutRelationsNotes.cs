using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Temporaries
{
    /// <inheritdoc />
    public partial class AjoutRelationsNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjetNotes",
                columns: table => new
                {
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjetNotes", x => new { x.ParentId, x.RelationId });
                    table.ForeignKey(
                        name: "FK_ProjetNotes_Projets_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Application",
                        principalTable: "Projets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjetNotes_Users_AuteurId",
                        column: x => x.AuteurId,
                        principalSchema: "Application",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjetNotes_AuteurId",
                table: "ProjetNotes",
                column: "AuteurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjetNotes");
        }
    }
}
