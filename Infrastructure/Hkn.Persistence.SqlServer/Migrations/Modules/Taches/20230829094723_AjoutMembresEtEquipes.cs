using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Taches
{
    /// <inheritdoc />
    public partial class AjoutMembresEtEquipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AffectationUtilisateurId",
                schema: "Taches",
                table: "Taches",
                newName: "AffectationMembreId");

            migrationBuilder.AddColumn<string>(
                name: "RelatedType",
                schema: "Taches",
                table: "Taches",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RelatedType",
                schema: "Notes",
                table: "Notes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Equipes",
                schema: "Taches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Membres",
                schema: "Taches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DerniereModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EquipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Membres_Equipes_EquipeId",
                        column: x => x.EquipeId,
                        principalSchema: "Taches",
                        principalTable: "Equipes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Taches_AffectationMembreId",
                schema: "Taches",
                table: "Taches",
                column: "AffectationMembreId");

            migrationBuilder.CreateIndex(
                name: "IX_Membres_EquipeId",
                schema: "Taches",
                table: "Membres",
                column: "EquipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Taches_Membres_AffectationMembreId",
                schema: "Taches",
                table: "Taches",
                column: "AffectationMembreId",
                principalSchema: "Taches",
                principalTable: "Membres",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Taches_Membres_AffectationMembreId",
                schema: "Taches",
                table: "Taches");

            migrationBuilder.DropTable(
                name: "Membres",
                schema: "Taches");

            migrationBuilder.DropTable(
                name: "Equipes",
                schema: "Taches");

            migrationBuilder.DropIndex(
                name: "IX_Taches_AffectationMembreId",
                schema: "Taches",
                table: "Taches");

            migrationBuilder.DropColumn(
                name: "RelatedType",
                schema: "Taches",
                table: "Taches");

            migrationBuilder.DropColumn(
                name: "RelatedType",
                schema: "Notes",
                table: "Notes");

            migrationBuilder.RenameColumn(
                name: "AffectationMembreId",
                schema: "Taches",
                table: "Taches",
                newName: "AffectationUtilisateurId");
        }
    }
}
