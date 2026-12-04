using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Payment.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Payment");

            migrationBuilder.RenameTable(
                name: "Payments",
                newName: "Payments",
                newSchema: "Payment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Payments",
                schema: "Payment",
                newName: "Payments");
        }
    }
}
