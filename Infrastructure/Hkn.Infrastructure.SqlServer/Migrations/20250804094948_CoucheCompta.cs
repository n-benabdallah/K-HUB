using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class CoucheCompta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Compta");

            migrationBuilder.AddColumn<Guid>(
                name: "DossierId",
                schema: "Transactions",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "QuittanceId",
                schema: "Transactions",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Echeances",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MontantTotal = table.Column<float>(type: "real", nullable: false),
                    RestantDu = table.Column<float>(type: "real", nullable: false),
                    MEDDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SUSPDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RNPPDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EstActif = table.Column<bool>(type: "bit", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Echeances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quittances",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContratId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientSommeTTC = table.Column<float>(type: "real", nullable: false),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quittances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuittancesAssurance",
                schema: "Compta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompagnieHT = table.Column<float>(type: "real", nullable: false),
                    CompagnieTTC = table.Column<float>(type: "real", nullable: false),
                    HokenCommission = table.Column<float>(type: "real", nullable: false),
                    CourtierHonoraires = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuittancesAssurance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuittancesAssurance_Quittances_Id",
                        column: x => x.Id,
                        principalSchema: "Compta",
                        principalTable: "Quittances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_QuittanceId",
                schema: "Transactions",
                table: "Transactions",
                column: "QuittanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Quittances_QuittanceId",
                schema: "Transactions",
                table: "Transactions",
                column: "QuittanceId",
                principalSchema: "Compta",
                principalTable: "Quittances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Quittances_QuittanceId",
                schema: "Transactions",
                table: "Transactions");

            migrationBuilder.DropTable(
                name: "Echeances",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "QuittancesAssurance",
                schema: "Compta");

            migrationBuilder.DropTable(
                name: "Quittances",
                schema: "Compta");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_QuittanceId",
                schema: "Transactions",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DossierId",
                schema: "Transactions",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "QuittanceId",
                schema: "Transactions",
                table: "Transactions");
        }
    }
}
