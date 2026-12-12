using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedSampleProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Product",
                table: "Products",
                columns: new[] { "Id", "Code", "Deleted", "Description", "Price", "ShortDescription", "Status", "Title", "ViewCount" },
                values: new object[,]
                {
                    { 9601L, "DEMO-IPHONE15-128", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های گوشی موبایل.", 45000000, "گوشی اپل با حافظه 128 گیگابایت", true, "گوشی موبایل اپل iPhone 15 ظرفیت 128 گیگابایت", 0 },
                    { 9602L, "DEMO-GALAXY-A55-256", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های گوشی موبایل.", 28000000, "گوشی سامسونگ با حافظه 256 گیگابایت", true, "گوشی موبایل سامسونگ Galaxy A55 ظرفیت 256 گیگابایت", 0 },
                    { 9603L, "DEMO-ASUS-VIVOBOOK15", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های لپ‌تاپ.", 35000000, "لپ‌تاپ ایسوس با نمایشگر 15.6 اینچی", true, "لپ‌تاپ ایسوس Vivobook 15", 0 },
                    { 9604L, "DEMO-SONY-WH1000XM5", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های هدفون.", 21000000, "هدفون بی‌سیم سونی با اتصال بلوتوث", true, "هدفون بی‌سیم سونی WH-1000XM5", 0 },
                    { 9605L, "DEMO-NIKE-MENS-TEE", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های پوشاک.", 2500000, "تیشرت نخی مردانه با سایز L", true, "تیشرت نخی مردانه نایک", 0 },
                    { 9606L, "DEMO-PHILIPS-KETTLE", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های لوازم خانگی.", 4000000, "کتری برقی 1.5 لیتری", true, "کتری برقی فیلیپس", 0 },
                    { 9607L, "DEMO-LOREAL-MOISTURIZER", false, "محصول نمونه برای نمایش اطلاعات و ویژگی‌های محصولات مراقبت پوست.", 1200000, "کرم مرطوب‌کننده مناسب پوست خشک", true, "کرم مرطوب‌کننده لورآل", 0 }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductSelectedBrands",
                columns: new[] { "Id", "Deleted", "ProductBrandId", "ProductId", "Status" },
                values: new object[,]
                {
                    { 9801L, false, 9102L, 9601L, true },
                    { 9802L, false, 9101L, 9602L, true },
                    { 9803L, false, 9106L, 9603L, true },
                    { 9804L, false, 9109L, 9604L, true },
                    { 9805L, false, 9111L, 9605L, true },
                    { 9806L, false, 9115L, 9606L, true },
                    { 9807L, false, 9116L, 9607L, true }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductSelectedCategories",
                columns: new[] { "Id", "Deleted", "ProductCategoryId", "ProductId", "Status" },
                values: new object[,]
                {
                    { 9701L, false, 9001L, 9601L, true },
                    { 9702L, false, 9011L, 9601L, true },
                    { 9703L, false, 9001L, 9602L, true },
                    { 9704L, false, 9011L, 9602L, true },
                    { 9705L, false, 9001L, 9603L, true },
                    { 9706L, false, 9012L, 9603L, true },
                    { 9707L, false, 9001L, 9604L, true },
                    { 9708L, false, 9013L, 9604L, true },
                    { 9709L, false, 9002L, 9605L, true },
                    { 9710L, false, 9022L, 9605L, true },
                    { 9711L, false, 9003L, 9606L, true },
                    { 9712L, false, 9032L, 9606L, true },
                    { 9713L, false, 9004L, 9607L, true },
                    { 9714L, false, 9041L, 9607L, true }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductSelectedColors",
                columns: new[] { "Id", "Deleted", "ProductColorId", "ProductId", "Status" },
                values: new object[,]
                {
                    { 9901L, false, 9201L, 9601L, true },
                    { 9902L, false, 9202L, 9601L, true },
                    { 9903L, false, 9201L, 9602L, true },
                    { 9904L, false, 9206L, 9602L, true },
                    { 9905L, false, 9204L, 9603L, true },
                    { 9906L, false, 9201L, 9604L, true },
                    { 9907L, false, 9201L, 9605L, true },
                    { 9908L, false, 9202L, 9606L, true },
                    { 9909L, false, 9202L, 9607L, true }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                columns: new[] { "Id", "Deleted", "FeatureValue", "ProductFeaturesCategoryId", "ProductFeaturesId", "ProductId", "Status" },
                values: new object[,]
                {
                    { 10001L, false, "128 گیگابایت", 9301L, 9403L, 9601L, true },
                    { 10002L, false, "iOS", 9301L, 9404L, 9601L, true },
                    { 10003L, false, "6.1 اینچ", 9302L, 9405L, 9601L, true },
                    { 10004L, false, "8 گیگابایت", 9301L, 9402L, 9602L, true },
                    { 10005L, false, "256 گیگابایت", 9301L, 9403L, 9602L, true },
                    { 10006L, false, "Android", 9301L, 9404L, 9602L, true },
                    { 10007L, false, "Intel Core i5", 9301L, 9401L, 9603L, true },
                    { 10008L, false, "16 گیگابایت", 9301L, 9402L, 9603L, true },
                    { 10009L, false, "512 گیگابایت", 9301L, 9403L, 9603L, true },
                    { 10010L, false, "15.6 اینچ", 9302L, 9405L, 9603L, true },
                    { 10011L, false, "Full HD", 9302L, 9406L, 9603L, true },
                    { 10012L, false, "Bluetooth", 9303L, 9408L, 9604L, true },
                    { 10013L, false, "L", 9304L, 9409L, 9605L, true },
                    { 10014L, false, "پنبه", 9304L, 9410L, 9605L, true },
                    { 10015L, false, "مردانه", 9304L, 9411L, 9605L, true },
                    { 10016L, false, "1500 وات", 9305L, 9412L, 9606L, true },
                    { 10017L, false, "1.5 لیتر", 9305L, 9413L, 9606L, true },
                    { 10018L, false, "خشک", 9306L, 9414L, 9607L, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9801L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9802L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9803L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9804L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9805L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9806L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedBrands",
                keyColumn: "Id",
                keyValue: 9807L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9701L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9702L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9703L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9704L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9705L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9706L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9707L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9708L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9709L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9710L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9711L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9712L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9713L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedCategories",
                keyColumn: "Id",
                keyValue: 9714L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9901L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9902L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9903L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9904L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9905L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9906L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9907L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9908L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedColors",
                keyColumn: "Id",
                keyValue: 9909L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10001L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10002L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10003L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10004L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10005L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10006L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10007L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10008L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10009L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10010L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10011L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10012L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10013L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10014L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10015L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10016L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10017L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductSelectedFeatures",
                keyColumn: "Id",
                keyValue: 10018L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9601L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9602L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9603L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9604L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9605L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9606L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9607L);
        }
    }
}
