using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class GetRidOfPanelType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_PanelType_PanelTypeId",
                table: "Analyte");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteSpec_PanelType_PanelTypeId",
                table: "AnalyteSpec");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_PanelType_PanelTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_Panel_PanelType_PanelTypeId",
                table: "Panel");

            migrationBuilder.DropTable(
                name: "PanelType");

            migrationBuilder.DropIndex(
                name: "IX_Panel_PanelTypeId",
                table: "Panel");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_PanelTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteSpec_PanelTypeId",
                table: "AnalyteSpec");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_PanelTypeId",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "PanelTypeId",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "SignificantFigures",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "PanelTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "PanelTypeId",
                table: "AnalyteSpec");

            migrationBuilder.DropColumn(
                name: "PanelTypeId",
                table: "Analyte");

            migrationBuilder.AddColumn<int>(
                name: "ScaleFactor",
                table: "Panel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SignificantDigits",
                table: "Panel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Lab",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Cas",
                table: "Analyte",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Analyte",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Analyte",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_LabId",
                table: "Analyte",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_StateId",
                table: "Analyte",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_Lab_LabId",
                table: "Analyte",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_State_StateId",
                table: "Analyte",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_Lab_LabId",
                table: "Analyte");

            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_State_StateId",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_LabId",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_StateId",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "ScaleFactor",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "SignificantDigits",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Lab");

            migrationBuilder.DropColumn(
                name: "Cas",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "Analyte");

            migrationBuilder.AddColumn<int>(
                name: "PanelTypeId",
                table: "Panel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SignificantFigures",
                table: "Panel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PanelTypeId",
                table: "AnalyteStateFileFormat",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PanelTypeId",
                table: "AnalyteSpec",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PanelTypeId",
                table: "Analyte",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PanelType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CannabinoidPanel = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SignificantDigits = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Panel_PanelTypeId",
                table: "Panel",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_PanelTypeId",
                table: "AnalyteStateFileFormat",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_PanelTypeId",
                table: "AnalyteSpec",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_PanelTypeId",
                table: "Analyte",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_LabId",
                table: "PanelType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_Name",
                table: "PanelType",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_PanelType_PanelTypeId",
                table: "Analyte",
                column: "PanelTypeId",
                principalTable: "PanelType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteSpec_PanelType_PanelTypeId",
                table: "AnalyteSpec",
                column: "PanelTypeId",
                principalTable: "PanelType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_PanelType_PanelTypeId",
                table: "AnalyteStateFileFormat",
                column: "PanelTypeId",
                principalTable: "PanelType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_PanelType_PanelTypeId",
                table: "Panel",
                column: "PanelTypeId",
                principalTable: "PanelType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
