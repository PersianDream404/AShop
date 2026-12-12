using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductFeatures",
                columns: new[] { "Id", "Deleted", "Status", "Title" },
                values: new object[,]
                {
                    { 9401L, false, true, "پردازنده" },
                    { 9402L, false, true, "حافظه RAM" },
                    { 9403L, false, true, "حافظه داخلی" },
                    { 9404L, false, true, "سیستم‌عامل" },
                    { 9405L, false, true, "اندازه نمایشگر" },
                    { 9406L, false, true, "وضوح تصویر" },
                    { 9407L, false, true, "نوع پنل" },
                    { 9408L, false, true, "نوع اتصال" },
                    { 9409L, false, true, "سایز" },
                    { 9410L, false, true, "جنس" },
                    { 9411L, false, true, "مناسب برای" },
                    { 9412L, false, true, "توان مصرفی" },
                    { 9413L, false, true, "ظرفیت" },
                    { 9414L, false, true, "نوع پوست" },
                    { 9415L, false, true, "رایحه" }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                columns: new[] { "Id", "Deleted", "Status", "Title" },
                values: new object[,]
                {
                    { 9301L, false, true, "سخت‌افزار و پردازنده" },
                    { 9302L, false, true, "نمایشگر" },
                    { 9303L, false, true, "اتصال و شبکه" },
                    { 9304L, false, true, "پوشاک" },
                    { 9305L, false, true, "لوازم خانگی" },
                    { 9306L, false, true, "زیبایی و سلامت" }
                });

            migrationBuilder.InsertData(
                schema: "Product",
                table: "FeaturesValues",
                columns: new[] { "Id", "Deleted", "FeatureValue", "ProductFeaturesCategoryId", "ProductFeaturesId", "Status" },
                values: new object[,]
                {
                    { 9501L, false, "Intel Core i5", 9301L, 9401L, true },
                    { 9502L, false, "Intel Core i7", 9301L, 9401L, true },
                    { 9503L, false, "AMD Ryzen 7", 9301L, 9401L, true },
                    { 9504L, false, "4 گیگابایت", 9301L, 9402L, true },
                    { 9505L, false, "8 گیگابایت", 9301L, 9402L, true },
                    { 9506L, false, "16 گیگابایت", 9301L, 9402L, true },
                    { 9507L, false, "32 گیگابایت", 9301L, 9402L, true },
                    { 9508L, false, "64 گیگابایت", 9301L, 9403L, true },
                    { 9509L, false, "128 گیگابایت", 9301L, 9403L, true },
                    { 9510L, false, "256 گیگابایت", 9301L, 9403L, true },
                    { 9511L, false, "512 گیگابایت", 9301L, 9403L, true },
                    { 9512L, false, "Android", 9301L, 9404L, true },
                    { 9513L, false, "iOS", 9301L, 9404L, true },
                    { 9514L, false, "Windows", 9301L, 9404L, true },
                    { 9515L, false, "macOS", 9301L, 9404L, true },
                    { 9516L, false, "6.1 اینچ", 9302L, 9405L, true },
                    { 9517L, false, "6.7 اینچ", 9302L, 9405L, true },
                    { 9518L, false, "13.3 اینچ", 9302L, 9405L, true },
                    { 9519L, false, "15.6 اینچ", 9302L, 9405L, true },
                    { 9520L, false, "HD", 9302L, 9406L, true },
                    { 9521L, false, "Full HD", 9302L, 9406L, true },
                    { 9522L, false, "QHD", 9302L, 9406L, true },
                    { 9523L, false, "4K", 9302L, 9406L, true },
                    { 9524L, false, "LCD", 9302L, 9407L, true },
                    { 9525L, false, "OLED", 9302L, 9407L, true },
                    { 9526L, false, "AMOLED", 9302L, 9407L, true },
                    { 9527L, false, "Wi-Fi", 9303L, 9408L, true },
                    { 9528L, false, "Bluetooth", 9303L, 9408L, true },
                    { 9529L, false, "5G", 9303L, 9408L, true },
                    { 9530L, false, "XS", 9304L, 9409L, true },
                    { 9531L, false, "S", 9304L, 9409L, true },
                    { 9532L, false, "M", 9304L, 9409L, true },
                    { 9533L, false, "L", 9304L, 9409L, true },
                    { 9534L, false, "XL", 9304L, 9409L, true },
                    { 9535L, false, "XXL", 9304L, 9409L, true },
                    { 9536L, false, "پنبه", 9304L, 9410L, true },
                    { 9537L, false, "پلی‌استر", 9304L, 9410L, true },
                    { 9538L, false, "چرم", 9304L, 9410L, true },
                    { 9539L, false, "زنانه", 9304L, 9411L, true },
                    { 9540L, false, "مردانه", 9304L, 9411L, true },
                    { 9541L, false, "یونیسکس", 9304L, 9411L, true },
                    { 9542L, false, "500 وات", 9305L, 9412L, true },
                    { 9543L, false, "1000 وات", 9305L, 9412L, true },
                    { 9544L, false, "1500 وات", 9305L, 9412L, true },
                    { 9545L, false, "2000 وات", 9305L, 9412L, true },
                    { 9546L, false, "1 لیتر", 9305L, 9413L, true },
                    { 9547L, false, "1.5 لیتر", 9305L, 9413L, true },
                    { 9548L, false, "2 لیتر", 9305L, 9413L, true },
                    { 9549L, false, "5 لیتر", 9305L, 9413L, true },
                    { 9550L, false, "معمولی", 9306L, 9414L, true },
                    { 9551L, false, "خشک", 9306L, 9414L, true },
                    { 9552L, false, "چرب", 9306L, 9414L, true },
                    { 9553L, false, "مختلط", 9306L, 9414L, true },
                    { 9554L, false, "گلی", 9306L, 9415L, true },
                    { 9555L, false, "چوبی", 9306L, 9415L, true },
                    { 9556L, false, "مرکباتی", 9306L, 9415L, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9501L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9502L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9503L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9504L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9505L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9506L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9507L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9508L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9509L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9510L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9511L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9512L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9513L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9514L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9515L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9516L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9517L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9518L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9519L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9520L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9521L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9522L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9523L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9524L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9525L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9526L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9527L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9528L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9529L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9530L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9531L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9532L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9533L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9534L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9535L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9536L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9537L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9538L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9539L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9540L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9541L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9542L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9543L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9544L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9545L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9546L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9547L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9548L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9549L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9550L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9551L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9552L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9553L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9554L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9555L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "FeaturesValues",
                keyColumn: "Id",
                keyValue: 9556L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9401L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9402L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9403L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9404L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9405L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9406L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9407L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9408L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9409L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9410L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9411L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9412L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9413L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9414L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeatures",
                keyColumn: "Id",
                keyValue: 9415L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9301L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9302L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9303L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9304L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9305L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductFeaturesCategories",
                keyColumn: "Id",
                keyValue: 9306L);
        }
    }
}
