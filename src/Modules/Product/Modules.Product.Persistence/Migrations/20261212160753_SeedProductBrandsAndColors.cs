using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductBrandsAndColors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductBrands",
                columns: new[] { "Id", "Deleted", "Icon", "IsActive", "ParentId", "Status", "Title", "UrlName" },
                values: new object[,]
                {
                    { 9101L, false, null, true, null, true, "سامسونگ", "samsung" },
                    { 9102L, false, null, true, null, true, "اپل", "apple" },
                    { 9103L, false, null, true, null, true, "شیائومی", "xiaomi" },
                    { 9104L, false, null, true, null, true, "هواوی", "huawei" },
                    { 9105L, false, null, true, null, true, "لنوو", "lenovo" },
                    { 9106L, false, null, true, null, true, "ایسوس", "asus" },
                    { 9107L, false, null, true, null, true, "اچ‌پی", "hp" },
                    { 9108L, false, null, true, null, true, "دل", "dell" },
                    { 9109L, false, null, true, null, true, "سونی", "sony" },
                    { 9110L, false, null, true, null, true, "ال‌جی", "lg" },
                    { 9111L, false, null, true, null, true, "نایک", "nike" },
                    { 9112L, false, null, true, null, true, "آدیداس", "adidas" },
                    { 9113L, false, null, true, null, true, "پوما", "puma" },
                    { 9114L, false, null, true, null, true, "بوش", "bosch" },
                    { 9115L, false, null, true, null, true, "فیلیپس", "philips" },
                    { 9116L, false, null, true, null, true, "لورآل", "loreal" }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductColors",
                columns: new[] { "Id", "ColorCode", "ColorName", "Deleted", "Status" },
                values: new object[,]
                {
                    { 9201L, "#000000", "مشکی", false, true },
                    { 9202L, "#FFFFFF", "سفید", false, true },
                    { 9203L, "#808080", "خاکستری", false, true },
                    { 9204L, "#C0C0C0", "نقره‌ای", false, true },
                    { 9205L, "#FF0000", "قرمز", false, true },
                    { 9206L, "#0000FF", "آبی", false, true },
                    { 9207L, "#008000", "سبز", false, true },
                    { 9208L, "#FFFF00", "زرد", false, true },
                    { 9209L, "#FFA500", "نارنجی", false, true },
                    { 9210L, "#FFC0CB", "صورتی", false, true },
                    { 9211L, "#800080", "بنفش", false, true },
                    { 9212L, "#8B4513", "قهوه‌ای", false, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9101L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9102L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9103L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9104L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9105L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9106L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9107L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9108L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9109L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9110L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9111L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9112L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9113L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9114L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9115L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: 9116L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9201L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9202L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9203L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9204L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9205L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9206L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9207L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9208L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9209L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9210L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9211L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductColors",
                keyColumn: "Id",
                keyValue: 9212L);
        }
    }
}
