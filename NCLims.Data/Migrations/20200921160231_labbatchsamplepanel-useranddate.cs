using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class labbatchsamplepaneluseranddate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusModifiedBy",
                table: "LabBatchSamplePanel",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusModifiedOn",
                table: "LabBatchSamplePanel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusModifiedBy",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropColumn(
                name: "StatusModifiedOn",
                table: "LabBatchSamplePanel");
        }
    }
}
