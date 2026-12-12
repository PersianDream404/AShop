using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedMegaMenuCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductCategories",
                columns: new[] { "Id", "Deleted", "Icon", "ParentId", "Status", "Title", "UrlName" },
                values: new object[,]
                {
                    { 9001L, false, null, null, true, "کالای دیجیتال", "digital" },
                    { 9002L, false, null, null, true, "مد و پوشاک", "fashion" },
                    { 9003L, false, null, null, true, "خانه و زندگی", "home-lifestyle" },
                    { 9004L, false, null, null, true, "زیبایی و سلامت", "beauty-health" },
                    { 9011L, false, null, 9001L, true, "موبایل", "mobile" },
                    { 9012L, false, null, 9001L, true, "لپتاپ", "laptop" },
                    { 9013L, false, null, 9001L, true, "هدفون و هندزفری", "headphones" },
                    { 9014L, false, null, 9001L, true, "اسپیکر", "speakers" },
                    { 9015L, false, null, 9001L, true, "ساعت هوشمند", "smartwatches" },
                    { 9021L, false, null, 9002L, true, "پوشاک زنانه", "women-clothing" },
                    { 9022L, false, null, 9002L, true, "پوشاک مردانه", "men-clothing" },
                    { 9023L, false, null, 9002L, true, "کفش", "shoes" },
                    { 9024L, false, null, 9002L, true, "کیف", "bags" },
                    { 9025L, false, null, 9002L, true, "ساعت و اکسسوری", "watches-accessories" },
                    { 9031L, false, null, 9003L, true, "لوازم خانه", "home-appliances" },
                    { 9032L, false, null, 9003L, true, "آشپزخانه", "kitchen" },
                    { 9033L, false, null, 9003L, true, "دکوراسیون", "decoration" },
                    { 9034L, false, null, 9003L, true, "نظافت", "cleaning" },
                    { 9035L, false, null, 9003L, true, "ابزار کاربردی", "home-tools" },
                    { 9041L, false, null, 9004L, true, "مراقبت پوست", "skincare" },
                    { 9042L, false, null, 9004L, true, "مراقبت مو", "haircare" },
                    { 9043L, false, null, 9004L, true, "عطر و ادکلن", "perfume" },
                    { 9044L, false, null, 9004L, true, "آرایشی", "makeup" },
                    { 9045L, false, null, 9004L, true, "بهداشت شخصی", "personal-care" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9011L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9012L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9013L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9014L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9015L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9021L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9022L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9023L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9024L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9025L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9031L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9032L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9033L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9034L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9035L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9041L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9042L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9043L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9044L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9045L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9001L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9002L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9003L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9004L);
        }
    }
}
