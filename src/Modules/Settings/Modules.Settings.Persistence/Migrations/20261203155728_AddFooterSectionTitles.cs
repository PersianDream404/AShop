using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFooterSectionTitles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuickLinksTitle",
                table: "FooterSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SocialNetworksTitle",
                table: "FooterSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "FooterSettings",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "QuickLinksTitle", "SocialNetworksTitle" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuickLinksTitle",
                table: "FooterSettings");

            migrationBuilder.DropColumn(
                name: "SocialNetworksTitle",
                table: "FooterSettings");
        }
    }
}
