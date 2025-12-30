using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace t5_back.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamIdToPoint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TeamId",
                table: "Points",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Points_TeamId",
                table: "Points",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Points_Teams_TeamId",
                table: "Points",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "UUID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Points_Teams_TeamId",
                table: "Points");

            migrationBuilder.DropIndex(
                name: "IX_Points_TeamId",
                table: "Points");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Points");
        }
    }
}
