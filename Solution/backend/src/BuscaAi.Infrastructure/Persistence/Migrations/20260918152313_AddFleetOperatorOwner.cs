using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuscaAi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFleetOperatorOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "FleetOperators",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FleetOperators_UserId",
                table: "FleetOperators",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FleetOperators_Users_UserId",
                table: "FleetOperators",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FleetOperators_Users_UserId",
                table: "FleetOperators");

            migrationBuilder.DropIndex(
                name: "IX_FleetOperators_UserId",
                table: "FleetOperators");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "FleetOperators");
        }
    }
}
