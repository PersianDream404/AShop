using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Article.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ArticleAuthorId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AuthorId",
                table: "Articles",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Articles");
        }
    }
}
