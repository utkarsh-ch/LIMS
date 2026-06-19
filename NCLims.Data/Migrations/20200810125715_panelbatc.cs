using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class panelbatc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PanelBatchId",
                table: "SamplePanel",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PanelBatch",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    BatchState = table.Column<int>(nullable: false),
                    Analyst = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelBatch", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelBatchId",
                table: "SamplePanel",
                column: "PanelBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_PanelBatch_PanelBatchId",
                table: "SamplePanel",
                column: "PanelBatchId",
                principalTable: "PanelBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_PanelBatch_PanelBatchId",
                table: "SamplePanel");

            migrationBuilder.DropTable(
                name: "PanelBatch");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_PanelBatchId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "PanelBatchId",
                table: "SamplePanel");
        }
    }
}
