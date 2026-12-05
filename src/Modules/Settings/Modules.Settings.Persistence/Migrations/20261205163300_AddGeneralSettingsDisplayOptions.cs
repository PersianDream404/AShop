using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGeneralSettingsDisplayOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowArticles",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowBrands",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowCategories",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowLatestProducts",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowRecommendedProducts",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.UpdateData(
                schema: "Settings",
                table: "GeneralSettings",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "ShowArticles", "ShowBrands", "ShowCategories", "ShowLatestProducts", "ShowRecommendedProducts" },
                values: new object[] { true, true, true, true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowArticles",
                schema: "Settings",
                table: "GeneralSettings");

            migrationBuilder.DropColumn(
                name: "ShowBrands",
                schema: "Settings",
                table: "GeneralSettings");

            migrationBuilder.DropColumn(
                name: "ShowCategories",
                schema: "Settings",
                table: "GeneralSettings");

            migrationBuilder.DropColumn(
                name: "ShowLatestProducts",
                schema: "Settings",
                table: "GeneralSettings");

            migrationBuilder.DropColumn(
                name: "ShowRecommendedProducts",
                schema: "Settings",
                table: "GeneralSettings");
        }
    }
}
