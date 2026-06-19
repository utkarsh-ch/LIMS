using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class panelTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CannabinoidPanel",
                table: "Panel");

            migrationBuilder.AlterColumn<int>(
                name: "PanelType",
                table: "Panel",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PanelType",
                table: "Panel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(int),
                oldMaxLength: 150);

            migrationBuilder.AddColumn<bool>(
                name: "CannabinoidPanel",
                table: "Panel",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
