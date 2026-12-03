using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFooterCompanyAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyAddress",
                table: "FooterSettings",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "FooterSettings",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CompanyAddress",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyAddress",
                table: "FooterSettings");
        }
    }
}
