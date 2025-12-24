using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdevDagitimPortali.Migrations
{
    /// <inheritdoc />
    public partial class OdevDagitimPortali : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GithubLinki",
                table: "Odevler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TeslimEdildi",
                table: "Odevler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "TeslimEdilmeTarihi",
                table: "Odevler",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GithubLinki",
                table: "Odevler");

            migrationBuilder.DropColumn(
                name: "TeslimEdildi",
                table: "Odevler");

            migrationBuilder.DropColumn(
                name: "TeslimEdilmeTarihi",
                table: "Odevler");
        }
    }
}
