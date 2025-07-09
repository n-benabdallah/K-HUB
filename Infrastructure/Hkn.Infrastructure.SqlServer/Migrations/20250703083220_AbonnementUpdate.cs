using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hkn.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AbonnementUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abonnements_CBInfos_CBInfosId",
                schema: "Transactions",
                table: "Abonnements");

            migrationBuilder.AlterColumn<Guid>(
                name: "CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Abonnements_CBInfos_CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                column: "CBInfosId",
                principalSchema: "Transactions",
                principalTable: "CBInfos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abonnements_CBInfos_CBInfosId",
                schema: "Transactions",
                table: "Abonnements");

            migrationBuilder.AlterColumn<Guid>(
                name: "CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Abonnements_CBInfos_CBInfosId",
                schema: "Transactions",
                table: "Abonnements",
                column: "CBInfosId",
                principalSchema: "Transactions",
                principalTable: "CBInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
