using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bagacean_Paul_Mihai_Lab6.Migrations
{
    /// <inheritdoc />
    public partial class Publishers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PublisherID",
                table: "Book",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Publisher",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PublisherName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publisher", x => x.ID);
                });

            migrationBuilder.InsertData(
                table: "Publisher",
                columns: new[] { "ID", "PublisherName" },
                values: new object[,]
                {
                    { 1, "Humanitas" },
                    { 2, "Nemira" },
                    { 3, "Arthur" }
                });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "ID", "Author", "Price", "PublisherID", "PublishingDate", "Title" },
                values: new object[,]
                {
                    { 1, "Mircea Cărtărescu", 79.90m, 1, new DateTime(2015, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Solenoid" },
                    { 2, "Frank Herbert", 69.99m, 2, new DateTime(2021, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dune" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Book_PublisherID",
                table: "Book",
                column: "PublisherID");

            migrationBuilder.AddForeignKey(
                name: "FK_Book_Publisher_PublisherID",
                table: "Book",
                column: "PublisherID",
                principalTable: "Publisher",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Book_Publisher_PublisherID",
                table: "Book");

            migrationBuilder.DropTable(
                name: "Publisher");

            migrationBuilder.DropIndex(
                name: "IX_Book_PublisherID",
                table: "Book");

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "PublisherID",
                table: "Book");
        }
    }
}
