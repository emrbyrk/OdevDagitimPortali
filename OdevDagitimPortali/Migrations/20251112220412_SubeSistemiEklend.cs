using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdevDagitimPortali.Migrations
{
    /// <inheritdoc />
    public partial class SubeSistemiEklend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubeId",
                table: "Odevler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubeId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Odevler_SubeId",
                table: "Odevler",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_SubeId",
                table: "AspNetUsers",
                column: "SubeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Subeler_SubeId",
                table: "AspNetUsers",
                column: "SubeId",
                principalTable: "Subeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Odevler_Subeler_SubeId",
                table: "Odevler",
                column: "SubeId",
                principalTable: "Subeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Subeler_SubeId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Odevler_Subeler_SubeId",
                table: "Odevler");

            migrationBuilder.DropTable(
                name: "Subeler");

            migrationBuilder.DropIndex(
                name: "IX_Odevler_SubeId",
                table: "Odevler");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_SubeId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SubeId",
                table: "Odevler");

            migrationBuilder.DropColumn(
                name: "SubeId",
                table: "AspNetUsers");
        }
    }
}
