using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFileIdReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Product",
                table: "Products",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Product",
                table: "ProductGalleries",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Product",
                table: "ProductCategories",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Product",
                table: "ProductBrands",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Product",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Product",
                table: "ProductGalleries");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Product",
                table: "ProductCategories");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Product",
                table: "ProductBrands");
        }
    }
}
