using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurants.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261220081000_UpdateUsers_AddDoBandNationalilty : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "UserId",
            table: "Restaurants",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.AddColumn<DateOnly>(
            name: "DateOfBirth",
            table: "AspNetUsers",
            type: "date",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Nationality",
            table: "AspNetUsers",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Restaurants_UserId",
            table: "Restaurants",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Restaurants_AspNetUsers_UserId",
            table: "Restaurants",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Restaurants_AspNetUsers_UserId",
            table: "Restaurants");

        migrationBuilder.DropIndex(
            name: "IX_Restaurants_UserId",
            table: "Restaurants");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Restaurants");

        migrationBuilder.DropColumn(
            name: "DateOfBirth",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Nationality",
            table: "AspNetUsers");
    }
}
