using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Product.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestProductFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductFavorites_UserId_ProductId",
                table: "ProductFavorites");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "ProductFavorites",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<Guid>(
                name: "SessionId",
                table: "ProductFavorites",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_SessionId_ProductId",
                table: "ProductFavorites",
                columns: new[] { "SessionId", "ProductId" },
                unique: true,
                filter: "[SessionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_UserId_ProductId",
                table: "ProductFavorites",
                columns: new[] { "UserId", "ProductId" },
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProductFavorites_Owner",
                table: "ProductFavorites",
                sql: "([UserId] IS NOT NULL AND [SessionId] IS NULL) OR ([UserId] IS NULL AND [SessionId] IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductFavorites_SessionId_ProductId",
                table: "ProductFavorites");

            migrationBuilder.DropIndex(
                name: "IX_ProductFavorites_UserId_ProductId",
                table: "ProductFavorites");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProductFavorites_Owner",
                table: "ProductFavorites");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "ProductFavorites");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "ProductFavorites",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductFavorites_UserId_ProductId",
                table: "ProductFavorites",
                columns: new[] { "UserId", "ProductId" },
                unique: true);
        }
    }
}
