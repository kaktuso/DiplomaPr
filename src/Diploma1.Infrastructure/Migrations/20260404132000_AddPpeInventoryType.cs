using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diploma1.Infrastructure.Migrations
{
    public partial class AddPpeInventoryType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InventoryType",
                table: "PpeInventories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Плановая");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InventoryType",
                table: "PpeInventories");
        }
    }
}
