using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Article.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Article");

            migrationBuilder.RenameTable(
                name: "Articles",
                newName: "Articles",
                newSchema: "Article");

            migrationBuilder.RenameTable(
                name: "ArticleCategories",
                newName: "ArticleCategories",
                newSchema: "Article");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Articles",
                schema: "Article",
                newName: "Articles");

            migrationBuilder.RenameTable(
                name: "ArticleCategories",
                schema: "Article",
                newName: "ArticleCategories");
        }
    }
}
