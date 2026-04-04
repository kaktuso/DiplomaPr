using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diploma1.Infrastructure.Migrations
{
    public partial class AddBriefingType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BriefingType",
                table: "Briefings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Вводный");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BriefingType",
                table: "Briefings");
        }
    }
}
