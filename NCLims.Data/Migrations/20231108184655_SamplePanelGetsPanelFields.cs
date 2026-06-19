using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelGetsPanelFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_InstrumentType_InstrumentTypeId",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_InstrumentTypeId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "ParentPanelName",
                table: "SamplePanel");

            migrationBuilder.AddColumn<string>(
                name: "LimitUnits",
                table: "SamplePanel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeasuredUnits",
                table: "SamplePanel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NonPlantSop",
                table: "SamplePanel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlantSop",
                table: "SamplePanel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ScaleFactor",
                table: "SamplePanel",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Units",
                table: "SamplePanel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LimitUnits",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "MeasuredUnits",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "NonPlantSop",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "PlantSop",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "ScaleFactor",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "Units",
                table: "SamplePanel");

            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "SamplePanel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentPanelName",
                table: "SamplePanel",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_InstrumentTypeId",
                table: "SamplePanel",
                column: "InstrumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_InstrumentType_InstrumentTypeId",
                table: "SamplePanel",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id");
        }
    }
}
