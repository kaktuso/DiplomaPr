using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diploma1.Infrastructure.Migrations
{
    public partial class AddMedicalCommissionType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CommissionType",
                table: "MedicalCommissions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Периодическая");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommissionType",
                table: "MedicalCommissions");
        }
    }
}
