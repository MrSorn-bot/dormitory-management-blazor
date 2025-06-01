using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectBlazor.Migrations
{
    /// <inheritdoc />
    public partial class rentalss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomRentals_AspNetUsers_UserId1",
                table: "RoomRentals");

            migrationBuilder.DropIndex(
                name: "IX_RoomRentals_UserId1",
                table: "RoomRentals");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "RoomRentals");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "RoomRentals",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "RoomRentals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "RoomRentals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoomRentals_UserId",
                table: "RoomRentals",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomRentals_AspNetUsers_UserId",
                table: "RoomRentals",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomRentals_AspNetUsers_UserId",
                table: "RoomRentals");

            migrationBuilder.DropIndex(
                name: "IX_RoomRentals_UserId",
                table: "RoomRentals");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "RoomRentals");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "RoomRentals");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "RoomRentals",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "RoomRentals",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoomRentals_UserId1",
                table: "RoomRentals",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomRentals_AspNetUsers_UserId1",
                table: "RoomRentals",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
