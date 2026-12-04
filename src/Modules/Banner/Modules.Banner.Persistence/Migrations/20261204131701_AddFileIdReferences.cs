using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Banner.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFileIdReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Banner",
                table: "Banners",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Banner",
                table: "Banners");
        }
    }
}
