using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFileIdReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Settings",
                table: "GeneralSettings",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Settings",
                table: "FooterSocialNetworks",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Settings",
                table: "FooterSettings",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Settings",
                table: "FooterCompanyDocuments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Settings",
                table: "AboutUsSettings",
                type: "bigint",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Settings",
                table: "AboutUsSettings",
                keyColumn: "Id",
                keyValue: 1L,
                column: "FileId",
                value: null);

            migrationBuilder.UpdateData(
                schema: "Settings",
                table: "FooterSettings",
                keyColumn: "Id",
                keyValue: 1L,
                column: "FileId",
                value: null);

            migrationBuilder.UpdateData(
                schema: "Settings",
                table: "GeneralSettings",
                keyColumn: "Id",
                keyValue: 1L,
                column: "FileId",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Settings",
                table: "GeneralSettings");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Settings",
                table: "FooterSocialNetworks");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Settings",
                table: "FooterSettings");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Settings",
                table: "FooterCompanyDocuments");

            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Settings",
                table: "AboutUsSettings");
        }
    }
}
