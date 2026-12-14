using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductImagesAndGalleries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Product",
                table: "ProductGalleries",
                columns: new[] { "Id", "Deleted", "DisplayPriority", "ProductId", "Status", "FileId", "ImageName" },
                values: new object[,]
                {
                    { 10101L, false, 1, 9601L, true, null, "https://placehold.co/600x600?text=iPhone+15+Front" },
                    { 10102L, false, 2, 9601L, true, null, "https://placehold.co/600x600?text=iPhone+15+Back" },
                    { 10103L, false, 1, 9602L, true, null, "https://placehold.co/600x600?text=Galaxy+A55+Front" },
                    { 10104L, false, 2, 9602L, true, null, "https://placehold.co/600x600?text=Galaxy+A55+Back" },
                    { 10105L, false, 1, 9603L, true, null, "https://placehold.co/600x600?text=ASUS+Vivobook+15+Side" },
                    { 10106L, false, 2, 9603L, true, null, "https://placehold.co/600x600?text=ASUS+Vivobook+15+Keyboard" },
                    { 10107L, false, 1, 9604L, true, null, "https://placehold.co/600x600?text=Sony+WH-1000XM5+Side" },
                    { 10108L, false, 2, 9604L, true, null, "https://placehold.co/600x600?text=Sony+WH-1000XM5+Case" },
                    { 10109L, false, 1, 9605L, true, null, "https://placehold.co/600x600?text=Nike+T-Shirt+Front" },
                    { 10110L, false, 2, 9605L, true, null, "https://placehold.co/600x600?text=Nike+T-Shirt+Back" },
                    { 10111L, false, 1, 9606L, true, null, "https://placehold.co/600x600?text=Philips+Kettle+Side" },
                    { 10112L, false, 2, 9606L, true, null, "https://placehold.co/600x600?text=Philips+Kettle+Details" },
                    { 10113L, false, 1, 9607L, true, null, "https://placehold.co/600x600?text=Loreal+Moisturizer+Front" },
                    { 10114L, false, 2, 9607L, true, null, "https://placehold.co/600x600?text=Loreal+Moisturizer+Details" }
                });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9601L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=iPhone+15" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9602L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=Galaxy+A55" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9603L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=ASUS+Vivobook+15" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9604L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=Sony+WH-1000XM5" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9605L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=Nike+T-Shirt" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9606L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=Philips+Kettle" });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9607L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, "https://placehold.co/600x600?text=Loreal+Moisturizer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9601L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9602L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9603L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9604L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9605L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9606L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "Product",
                table: "Products",
                keyColumn: "Id",
                keyValue: 9607L,
                columns: new[] { "FileId", "Image" },
                values: new object[] { null, null });

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10101L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10102L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10103L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10104L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10105L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10106L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10107L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10108L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10109L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10110L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10111L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10112L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10113L);

            migrationBuilder.DeleteData(
                schema: "Product",
                table: "ProductGalleries",
                keyColumn: "Id",
                keyValue: 10114L);
        }
    }
}
