using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Temporaries
{
    /// <inheritdoc />
    public partial class AjoutRelationProjetTaches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RelationType",
                table: "ProjetNotes");

            migrationBuilder.CreateTable(
                name: "ProjetTaches",
                columns: table => new
                {
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuteurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjetTaches", x => new { x.ParentId, x.RelationId });
                    table.ForeignKey(
                        name: "FK_ProjetTaches_Projets_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Application",
                        principalTable: "Projets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjetTaches_Users_AuteurId",
                        column: x => x.AuteurId,
                        principalSchema: "Application",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjetTaches_AuteurId",
                table: "ProjetTaches",
                column: "AuteurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjetTaches");

            migrationBuilder.AddColumn<string>(
                name: "RelationType",
                table: "ProjetNotes",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }
    }
}
