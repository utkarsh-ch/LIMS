using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class EffectivePrepBatchSopView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "EffectiveManifestSampleTypePrepBatchSopView",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false),
            //        ManifestSampleTypeId = table.Column<int>(type: "int", nullable: false),
            //        PanelGroupId = table.Column<int>(type: "int", nullable: false),
            //        PrepBatchSopId = table.Column<int>(type: "int", nullable: false),
            //        SopGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        SopName = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        SopVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        LabId = table.Column<int>(type: "int", nullable: false),
            //        EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //    });

            migrationBuilder.Sql(@"
                create or alter view EffectiveManifestSampleTypePrepBatchSopView
                as 
                with rankedRows as (
	                select Id, ManifestSampleTypeId, PanelGroupId, PrepBatchSopId, EffectiveOn,
	                ROW_NUMBER() over(partition by PanelGroupId, ManifestSampleTypeId order by EffectiveOn desc) as rn
	                from ManifestSampleTypePrepBatchSop 
	                where EffectiveOn <= getdate()
	                and Active = 1
	                and Deleted = 0
                )

                select  ranked.Id, ManifestSampleTypeId, PanelGroupId, PrepBatchSopId, EffectiveOn, bsop.SopGroup, bsop.Name as SopName, bsop.Version as SopVersion, bsop.LabId as LabId
                from rankedRows ranked
                join BatchSop bsop on ranked.PrepBatchSopId = bsop.Id
                where ranked.rn = 1
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EffectiveManifestSampleTypePrepBatchSopView");
        }
    }
}
