using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Liaisonutilisateurauxtaches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AffectationUtilisateurId",
                table: "Taches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Taches_AffectationUtilisateurId",
                table: "Taches",
                column: "AffectationUtilisateurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Taches_Users_AffectationUtilisateurId",
                table: "Taches",
                column: "AffectationUtilisateurId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Taches_Users_AffectationUtilisateurId",
                table: "Taches");

            migrationBuilder.DropIndex(
                name: "IX_Taches_AffectationUtilisateurId",
                table: "Taches");

            migrationBuilder.DropColumn(
                name: "AffectationUtilisateurId",
                table: "Taches");
        }
    }
}
