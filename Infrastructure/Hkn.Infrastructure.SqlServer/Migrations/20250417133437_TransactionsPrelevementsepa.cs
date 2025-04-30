using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class TransactionsPrelevementsepa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Mandats",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RumId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ICS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HokenRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientRibId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DernierPrelevementDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstActif = table.Column<bool>(type: "bit", nullable: false),
                    DebutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModificationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EstSupprime = table.Column<bool>(type: "bit", nullable: false),
                    SuppressionDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SuppressionToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mandats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransactionsPrelevementSepa",
                schema: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MandatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTransfert = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DatePrelevement = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionsPrelevementSepa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionsPrelevementSepa_Transactions_Id",
                        column: x => x.Id,
                        principalSchema: "Transactions",
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Mandats",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionsPrelevementSepa",
                schema: "Transactions");
        }
    }
}
