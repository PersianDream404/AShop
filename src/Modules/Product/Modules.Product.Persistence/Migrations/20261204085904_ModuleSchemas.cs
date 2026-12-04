using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Product");

            migrationBuilder.RenameTable(
                name: "ProductSelectedFeatures",
                newName: "ProductSelectedFeatures",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductSelectedColors",
                newName: "ProductSelectedColors",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductSelectedCategories",
                newName: "ProductSelectedCategories",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductSelectedBrands",
                newName: "ProductSelectedBrands",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "Products",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductGalleries",
                newName: "ProductGalleries",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductFeaturesCategories",
                newName: "ProductFeaturesCategories",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductFeatures",
                newName: "ProductFeatures",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductFavorites",
                newName: "ProductFavorites",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductDiscountUses",
                newName: "ProductDiscountUses",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductDiscounts",
                newName: "ProductDiscounts",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductComments",
                newName: "ProductComments",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductColors",
                newName: "ProductColors",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductCategories",
                newName: "ProductCategories",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "ProductBrands",
                newName: "ProductBrands",
                newSchema: "Product");

            migrationBuilder.RenameTable(
                name: "FeaturesValues",
                newName: "FeaturesValues",
                newSchema: "Product");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ProductSelectedFeatures",
                schema: "Product",
                newName: "ProductSelectedFeatures");

            migrationBuilder.RenameTable(
                name: "ProductSelectedColors",
                schema: "Product",
                newName: "ProductSelectedColors");

            migrationBuilder.RenameTable(
                name: "ProductSelectedCategories",
                schema: "Product",
                newName: "ProductSelectedCategories");

            migrationBuilder.RenameTable(
                name: "ProductSelectedBrands",
                schema: "Product",
                newName: "ProductSelectedBrands");

            migrationBuilder.RenameTable(
                name: "Products",
                schema: "Product",
                newName: "Products");

            migrationBuilder.RenameTable(
                name: "ProductGalleries",
                schema: "Product",
                newName: "ProductGalleries");

            migrationBuilder.RenameTable(
                name: "ProductFeaturesCategories",
                schema: "Product",
                newName: "ProductFeaturesCategories");

            migrationBuilder.RenameTable(
                name: "ProductFeatures",
                schema: "Product",
                newName: "ProductFeatures");

            migrationBuilder.RenameTable(
                name: "ProductFavorites",
                schema: "Product",
                newName: "ProductFavorites");

            migrationBuilder.RenameTable(
                name: "ProductDiscountUses",
                schema: "Product",
                newName: "ProductDiscountUses");

            migrationBuilder.RenameTable(
                name: "ProductDiscounts",
                schema: "Product",
                newName: "ProductDiscounts");

            migrationBuilder.RenameTable(
                name: "ProductComments",
                schema: "Product",
                newName: "ProductComments");

            migrationBuilder.RenameTable(
                name: "ProductColors",
                schema: "Product",
                newName: "ProductColors");

            migrationBuilder.RenameTable(
                name: "ProductCategories",
                schema: "Product",
                newName: "ProductCategories");

            migrationBuilder.RenameTable(
                name: "ProductBrands",
                schema: "Product",
                newName: "ProductBrands");

            migrationBuilder.RenameTable(
                name: "FeaturesValues",
                schema: "Product",
                newName: "FeaturesValues");
        }
    }
}
