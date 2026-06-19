using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class reporthistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ReportFile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ReportFile",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ReportFile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ReportHistoryId",
                table: "ReportFile",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "ReportFile",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReportHistory",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    ReportFileId = table.Column<int>(nullable: false),
                    SamplePanelId = table.Column<int>(nullable: false),
                    ReportedOn = table.Column<DateTime>(nullable: false),
                    ApplicationUserId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportHistory_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportHistory_ReportFile_ReportFileId",
                        column: x => x.ReportFileId,
                        principalTable: "ReportFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportHistory_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistory_ApplicationUserId",
                table: "ReportHistory",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistory_ReportFileId",
                table: "ReportHistory",
                column: "ReportFileId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistory_SamplePanelId",
                table: "ReportHistory",
                column: "SamplePanelId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportHistory");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "ReportHistoryId",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "ReportFile");
        }
    }
}
