using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameGeneralSettingsHomepageOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShowRecommendedProducts",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "HomePageShowRecommendedProducts");

            migrationBuilder.RenameColumn(
                name: "ShowLatestProducts",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "HomePageShowLatestProducts");

            migrationBuilder.RenameColumn(
                name: "ShowCategories",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "HomePageShowCategories");

            migrationBuilder.RenameColumn(
                name: "ShowBrands",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "HomePageShowBrands");

            migrationBuilder.RenameColumn(
                name: "ShowArticles",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "HomePageShowArticles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HomePageShowRecommendedProducts",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "ShowRecommendedProducts");

            migrationBuilder.RenameColumn(
                name: "HomePageShowLatestProducts",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "ShowLatestProducts");

            migrationBuilder.RenameColumn(
                name: "HomePageShowCategories",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "ShowCategories");

            migrationBuilder.RenameColumn(
                name: "HomePageShowBrands",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "ShowBrands");

            migrationBuilder.RenameColumn(
                name: "HomePageShowArticles",
                schema: "Settings",
                table: "GeneralSettings",
                newName: "ShowArticles");
        }
    }
}
