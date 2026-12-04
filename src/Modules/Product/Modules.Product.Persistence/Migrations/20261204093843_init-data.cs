using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Product");

            migrationBuilder.CreateTable(
                name: "ProductBrands",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UrlName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBrands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductBrands_ProductBrands_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Product",
                        principalTable: "ProductBrands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategories",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UrlName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductCategories_ProductCategories_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Product",
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductColors",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ColorCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductColors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductDiscounts",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Percentage = table.Column<int>(type: "int", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaxUsageCount = table.Column<int>(type: "int", nullable: true),
                    UsedCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDiscounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductFeatures",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFeatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductFeaturesCategories",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFeaturesCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ViewCount = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeaturesValues",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductFeaturesCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    ProductFeaturesId = table.Column<long>(type: "bigint", nullable: true),
                    FeatureValue = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturesValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturesValues_ProductFeaturesCategories_ProductFeaturesCategoryId",
                        column: x => x.ProductFeaturesCategoryId,
                        principalSchema: "Product",
                        principalTable: "ProductFeaturesCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeaturesValues_ProductFeatures_ProductFeaturesId",
                        column: x => x.ProductFeaturesId,
                        principalSchema: "Product",
                        principalTable: "ProductFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductComments",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StrongPoint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WeakPoint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductComments_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDiscountUses",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductDiscountId = table.Column<long>(type: "bigint", nullable: false),
                    ProductDiscountId1 = table.Column<long>(type: "bigint", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDiscountUses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductDiscountUses_ProductDiscounts_ProductDiscountId",
                        column: x => x.ProductDiscountId,
                        principalSchema: "Product",
                        principalTable: "ProductDiscounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductDiscountUses_ProductDiscounts_ProductDiscountId1",
                        column: x => x.ProductDiscountId1,
                        principalSchema: "Product",
                        principalTable: "ProductDiscounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductDiscountUses_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductFavorites",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFavorites", x => x.Id);
                    table.CheckConstraint("CK_ProductFavorites_Owner", "([UserId] IS NOT NULL AND [SessionId] IS NULL) OR ([UserId] IS NULL AND [SessionId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ProductFavorites_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductGalleries",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    DisplayPriority = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ImageName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductGalleries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductGalleries_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSelectedBrands",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductBrandId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSelectedBrands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSelectedBrands_ProductBrands_ProductBrandId",
                        column: x => x.ProductBrandId,
                        principalSchema: "Product",
                        principalTable: "ProductBrands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductSelectedBrands_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSelectedCategories",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSelectedCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSelectedCategories_ProductCategories_ProductCategoryId",
                        column: x => x.ProductCategoryId,
                        principalSchema: "Product",
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductSelectedCategories_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSelectedColors",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductColorId = table.Column<long>(type: "bigint", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSelectedColors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSelectedColors_ProductColors_ProductColorId",
                        column: x => x.ProductColorId,
                        principalSchema: "Product",
                        principalTable: "ProductColors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductSelectedColors_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSelectedFeatures",
                schema: "Product",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductFeaturesCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    ProductFeaturesId = table.Column<long>(type: "bigint", nullable: true),
                    FeatureValue = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSelectedFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSelectedFeatures_ProductFeaturesCategories_ProductFeaturesCategoryId",
                        column: x => x.ProductFeaturesCategoryId,
                        principalSchema: "Product",
                        principalTable: "ProductFeaturesCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductSelectedFeatures_ProductFeatures_ProductFeaturesId",
                        column: x => x.ProductFeaturesId,
                        principalSchema: "Product",
                        principalTable: "ProductFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductSelectedFeatures_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Product",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesValues_ProductFeaturesCategoryId",
                schema: "Product",
                table: "FeaturesValues",
                column: "ProductFeaturesCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesValues_ProductFeaturesId",
                schema: "Product",
                table: "FeaturesValues",
                column: "ProductFeaturesId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBrands_ParentId",
                schema: "Product",
                table: "ProductBrands",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBrands_Title",
                schema: "Product",
                table: "ProductBrands",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBrands_UrlName",
                schema: "Product",
                table: "ProductBrands",
                column: "UrlName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_ParentId",
                schema: "Product",
                table: "ProductCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_Title",
                schema: "Product",
                table: "ProductCategories",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_UrlName",
                schema: "Product",
                table: "ProductCategories",
                column: "UrlName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductComments_ProductId",
                schema: "Product",
                table: "ProductComments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDiscountUses_ProductDiscountId",
                schema: "Product",
                table: "ProductDiscountUses",
                column: "ProductDiscountId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDiscountUses_ProductDiscountId1",
                schema: "Product",
                table: "ProductDiscountUses",
                column: "ProductDiscountId1");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDiscountUses_ProductId",
                schema: "Product",
                table: "ProductDiscountUses",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_ProductId",
                schema: "Product",
                table: "ProductFavorites",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_SessionId_ProductId",
                schema: "Product",
                table: "ProductFavorites",
                columns: new[] { "SessionId", "ProductId" },
                unique: true,
                filter: "[SessionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_UserId_ProductId",
                schema: "Product",
                table: "ProductFavorites",
                columns: new[] { "UserId", "ProductId" },
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFeaturesCategories_Title",
                schema: "Product",
                table: "ProductFeaturesCategories",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_ProductGalleries_ProductId_DisplayPriority",
                schema: "Product",
                table: "ProductGalleries",
                columns: new[] { "ProductId", "DisplayPriority" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedBrands_ProductBrandId",
                schema: "Product",
                table: "ProductSelectedBrands",
                column: "ProductBrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedBrands_ProductId_ProductBrandId",
                schema: "Product",
                table: "ProductSelectedBrands",
                columns: new[] { "ProductId", "ProductBrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedCategories_ProductCategoryId",
                schema: "Product",
                table: "ProductSelectedCategories",
                column: "ProductCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedCategories_ProductId_ProductCategoryId",
                schema: "Product",
                table: "ProductSelectedCategories",
                columns: new[] { "ProductId", "ProductCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedColors_ProductColorId",
                schema: "Product",
                table: "ProductSelectedColors",
                column: "ProductColorId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedColors_ProductId_ProductColorId",
                schema: "Product",
                table: "ProductSelectedColors",
                columns: new[] { "ProductId", "ProductColorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedFeatures_ProductFeaturesCategoryId",
                schema: "Product",
                table: "ProductSelectedFeatures",
                column: "ProductFeaturesCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedFeatures_ProductFeaturesId",
                schema: "Product",
                table: "ProductSelectedFeatures",
                column: "ProductFeaturesId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSelectedFeatures_ProductId",
                schema: "Product",
                table: "ProductSelectedFeatures",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeaturesValues",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductComments",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductDiscountUses",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductFavorites",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductGalleries",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductSelectedBrands",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductSelectedCategories",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductSelectedColors",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductSelectedFeatures",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductDiscounts",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductBrands",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductCategories",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductColors",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductFeaturesCategories",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "ProductFeatures",
                schema: "Product");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "Product");
        }
    }
}
