using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Settings");

            migrationBuilder.RenameTable(
                name: "GeneralSettings",
                newName: "GeneralSettings",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "FooterStoreBenefits",
                newName: "FooterStoreBenefits",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "FooterSocialNetworks",
                newName: "FooterSocialNetworks",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "FooterSettings",
                newName: "FooterSettings",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "FooterQuickLinks",
                newName: "FooterQuickLinks",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "FooterCompanyDocuments",
                newName: "FooterCompanyDocuments",
                newSchema: "Settings");

            migrationBuilder.RenameTable(
                name: "AboutUsSettings",
                newName: "AboutUsSettings",
                newSchema: "Settings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "GeneralSettings",
                schema: "Settings",
                newName: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "FooterStoreBenefits",
                schema: "Settings",
                newName: "FooterStoreBenefits");

            migrationBuilder.RenameTable(
                name: "FooterSocialNetworks",
                schema: "Settings",
                newName: "FooterSocialNetworks");

            migrationBuilder.RenameTable(
                name: "FooterSettings",
                schema: "Settings",
                newName: "FooterSettings");

            migrationBuilder.RenameTable(
                name: "FooterQuickLinks",
                schema: "Settings",
                newName: "FooterQuickLinks");

            migrationBuilder.RenameTable(
                name: "FooterCompanyDocuments",
                schema: "Settings",
                newName: "FooterCompanyDocuments");

            migrationBuilder.RenameTable(
                name: "AboutUsSettings",
                schema: "Settings",
                newName: "AboutUsSettings");
        }
    }
}
