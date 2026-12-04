using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Article.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFileIdReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FileId",
                schema: "Article",
                table: "Articles",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileId",
                schema: "Article",
                table: "Articles");
        }
    }
}
