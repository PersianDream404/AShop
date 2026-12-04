using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Settings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Settings");

            migrationBuilder.CreateTable(
                name: "AboutUsSettings",
                schema: "Settings",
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

            migrationBuilder.CreateTable(
                name: "FooterSettings",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    LogoAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LandlinePhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MobilePhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CompanyAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    QuickLinksTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SocialNetworksTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeneralSettings",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    LogoAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SiteTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FooterCompanyDocuments",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ImageAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Link = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FooterSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterCompanyDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FooterCompanyDocuments_FooterSettings_FooterSettingsId",
                        column: x => x.FooterSettingsId,
                        principalSchema: "Settings",
                        principalTable: "FooterSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FooterQuickLinks",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    FooterSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterQuickLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FooterQuickLinks_FooterSettings_FooterSettingsId",
                        column: x => x.FooterSettingsId,
                        principalSchema: "Settings",
                        principalTable: "FooterSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FooterSocialNetworks",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LogoAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    FooterSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterSocialNetworks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FooterSocialNetworks_FooterSettings_FooterSettingsId",
                        column: x => x.FooterSettingsId,
                        principalSchema: "Settings",
                        principalTable: "FooterSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FooterStoreBenefits",
                schema: "Settings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IconName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FooterSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterStoreBenefits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FooterStoreBenefits_FooterSettings_FooterSettingsId",
                        column: x => x.FooterSettingsId,
                        principalSchema: "Settings",
                        principalTable: "FooterSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Settings",
                table: "AboutUsSettings",
                columns: new[] { "Id", "Content", "Deleted", "ImageAddress", "Status", "Title" },
                values: new object[] { 1L, "", false, null, true, "" });

            migrationBuilder.InsertData(
                schema: "Settings",
                table: "FooterSettings",
                columns: new[] { "Id", "CompanyAddress", "Deleted", "LandlinePhone", "LogoAddress", "MobilePhone", "QuickLinksTitle", "SocialNetworksTitle", "Status", "Title" },
                values: new object[] { 1L, null, false, null, null, null, null, null, true, null });

            migrationBuilder.InsertData(
                schema: "Settings",
                table: "GeneralSettings",
                columns: new[] { "Id", "Deleted", "Description", "LogoAddress", "SiteTitle", "Status" },
                values: new object[] { 1L, false, "", null, "", true });

            migrationBuilder.CreateIndex(
                name: "IX_FooterCompanyDocuments_FooterSettingsId",
                schema: "Settings",
                table: "FooterCompanyDocuments",
                column: "FooterSettingsId");

            migrationBuilder.CreateIndex(
                name: "IX_FooterQuickLinks_FooterSettingsId_Order",
                schema: "Settings",
                table: "FooterQuickLinks",
                columns: new[] { "FooterSettingsId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_FooterSocialNetworks_FooterSettingsId_Order",
                schema: "Settings",
                table: "FooterSocialNetworks",
                columns: new[] { "FooterSettingsId", "Order" });

            migrationBuilder.CreateIndex(
                name: "IX_FooterStoreBenefits_FooterSettingsId",
                schema: "Settings",
                table: "FooterStoreBenefits",
                column: "FooterSettingsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutUsSettings",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "FooterCompanyDocuments",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "FooterQuickLinks",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "FooterSocialNetworks",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "FooterStoreBenefits",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "GeneralSettings",
                schema: "Settings");

            migrationBuilder.DropTable(
                name: "FooterSettings",
                schema: "Settings");
        }
    }
}
