using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAboutUsSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AboutUsSettings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutUsSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AboutUsSettings",
                columns: new[] { "Id", "Content", "Deleted", "ImageAddress", "Status", "Title" },
                values: new object[] { 1L, "", false, null, true, "" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutUsSettings");
        }
    }
}
