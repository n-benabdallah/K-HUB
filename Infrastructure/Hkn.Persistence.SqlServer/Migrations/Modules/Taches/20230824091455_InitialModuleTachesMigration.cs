using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Persistence.SqlServer.Migrations.Modules.Taches
{
    /// <inheritdoc />
    public partial class InitialModuleTachesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Taches");

            migrationBuilder.CreateTable(
                name: "Procedures",
                schema: "Taches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccessLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PointClefs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Titre = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Synopsis = table.Column<string>(type: "nvarchar(max)", maxLength: 4096, nullable: false),
                    Corpus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelatedTacheType = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValue: new DateTimeOffset(new DateTime(2023, 8, 24, 9, 5, 42, 269, DateTimeKind.Unspecified).AddTicks(4445), new TimeSpan(0, 0, 0, 0, 0))),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procedures_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalSchema: "Application",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Taches",
                schema: "Taches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccessLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Related = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AffectationUtilisateurId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValue: new DateTimeOffset(new DateTime(2023, 8, 24, 9, 5, 42, 271, DateTimeKind.Unspecified).AddTicks(4788), new TimeSpan(0, 0, 0, 0, 0))),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Taches_Users_AffectationUtilisateurId",
                        column: x => x.AffectationUtilisateurId,
                        principalSchema: "Application",
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Taches_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalSchema: "Application",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_CreatedById",
                schema: "Taches",
                table: "Procedures",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Taches_AffectationUtilisateurId",
                schema: "Taches",
                table: "Taches",
                column: "AffectationUtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Taches_CreatedById",
                schema: "Taches",
                table: "Taches",
                column: "CreatedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Procedures",
                schema: "Taches");

            migrationBuilder.DropTable(
                name: "Taches",
                schema: "Taches");
        }
    }
}
