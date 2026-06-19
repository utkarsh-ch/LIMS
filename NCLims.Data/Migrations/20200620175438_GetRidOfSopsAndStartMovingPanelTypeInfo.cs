using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class GetRidOfSopsAndStartMovingPanelTypeInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Panel_Sop_SopId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelType_Sop_SopId",
                table: "PanelType");

            migrationBuilder.DropTable(
                name: "Sop");

            migrationBuilder.DropIndex(
                name: "IX_PanelType_SopId",
                table: "PanelType");

            migrationBuilder.DropIndex(
                name: "IX_Panel_SopId",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "SopId",
                table: "PanelType");

            migrationBuilder.DropColumn(
                name: "SopId",
                table: "Panel");

            migrationBuilder.AddColumn<bool>(
                name: "CannabinoidPanel",
                table: "Panel",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SignificantFigures",
                table: "Panel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Sop",
                table: "Panel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CannabinoidPanel",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "SignificantFigures",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "Sop",
                table: "Panel");

            migrationBuilder.AddColumn<int>(
                name: "SopId",
                table: "PanelType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SopId",
                table: "Panel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Sop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sop_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_SopId",
                table: "PanelType",
                column: "SopId");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_SopId",
                table: "Panel",
                column: "SopId");

            migrationBuilder.CreateIndex(
                name: "IX_Sop_LabId",
                table: "Sop",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Sop_Name",
                table: "Sop",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_Sop_SopId",
                table: "Panel",
                column: "SopId",
                principalTable: "Sop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PanelType_Sop_SopId",
                table: "PanelType",
                column: "SopId",
                principalTable: "Sop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
