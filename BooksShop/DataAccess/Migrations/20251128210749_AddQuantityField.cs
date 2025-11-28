using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BooksShop.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantityField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tittle",
                table: "books",
                newName: "Title");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "books",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "books");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "books",
                newName: "Tittle");
        }
    }
}
