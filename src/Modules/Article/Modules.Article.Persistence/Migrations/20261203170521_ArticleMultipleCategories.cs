using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Article.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ArticleMultipleCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArticleCategories",
                columns: table => new
                {
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCategories", x => new { x.ArticleId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_ArticleCategories_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArticleCategories_CategoryId",
                table: "ArticleCategories",
                column: "CategoryId");

            migrationBuilder.Sql(
                """
                INSERT INTO [ArticleCategories] ([ArticleId], [CategoryId])
                SELECT [Id], [CategoryId]
                FROM [Articles];
                """);

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Articles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CategoryId",
                table: "Articles",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.Sql(
                """
                UPDATE article
                SET [CategoryId] = category.[CategoryId]
                FROM [Articles] AS article
                CROSS APPLY
                (
                    SELECT TOP (1) [CategoryId]
                    FROM [ArticleCategories]
                    WHERE [ArticleId] = article.[Id]
                    ORDER BY [CategoryId]
                ) AS category;
                """);

            migrationBuilder.DropTable(
                name: "ArticleCategories");
        }
    }
}
