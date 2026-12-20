using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bagacean_Paul_Mihai_Lab6.Migrations
{
    /// <inheritdoc />
    public partial class BookCategoryModif : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BookCategory",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCategory", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BookCategory_Book_BookID",
                        column: x => x.BookID,
                        principalTable: "Book",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookCategory_Category_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Category",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "ID", "AuthorID", "Price", "PublisherID", "PublishingDate", "Title" },
                values: new object[] { 3, 2, 49.90m, 2, new DateTime(2022, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mântuitorul Dunei" });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "ID", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Literatură română" },
                    { 2, "Fantastic" },
                    { 3, "Science-fiction" },
                    { 4, "Aventură" },
                    { 5, "Istorie" }
                });

            migrationBuilder.InsertData(
                table: "BookCategory",
                columns: new[] { "ID", "BookID", "CategoryID" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 2, 3 },
                    { 4, 2, 4 },
                    { 5, 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookCategory_BookID_CategoryID",
                table: "BookCategory",
                columns: new[] { "BookID", "CategoryID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookCategory_CategoryID",
                table: "BookCategory",
                column: "CategoryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookCategory");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "ID",
                keyValue: 3);
        }
    }
}
