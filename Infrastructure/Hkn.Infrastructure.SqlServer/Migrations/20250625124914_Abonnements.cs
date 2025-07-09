using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Abonnements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Abonnements",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontantInitial = table.Column<float>(type: "real", nullable: false),
                    MontantRecurrent = table.Column<float>(type: "real", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Frequence = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PrelevementJour = table.Column<int>(type: "int", nullable: false),
                    CBInfosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abonnements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Abonnements_CBInfos_CBInfosId",
                        column: x => x.CBInfosId,
                        principalSchema: "Transactions",
                        principalTable: "CBInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Abonnements_CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                column: "CBInfosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Abonnements",
                schema: "Transactions");
        }
    }
}
