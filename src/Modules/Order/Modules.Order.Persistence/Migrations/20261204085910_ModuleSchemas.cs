using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Order.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Order");

            migrationBuilder.RenameTable(
                name: "ShoppingCarts",
                newName: "ShoppingCarts",
                newSchema: "Order");

            migrationBuilder.RenameTable(
                name: "OrderTransactions",
                newName: "OrderTransactions",
                newSchema: "Order");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "Orders",
                newSchema: "Order");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                newName: "OrderItems",
                newSchema: "Order");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ShoppingCarts",
                schema: "Order",
                newName: "ShoppingCarts");

            migrationBuilder.RenameTable(
                name: "OrderTransactions",
                schema: "Order",
                newName: "OrderTransactions");

            migrationBuilder.RenameTable(
                name: "Orders",
                schema: "Order",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                schema: "Order",
                newName: "OrderItems");
        }
    }
}
