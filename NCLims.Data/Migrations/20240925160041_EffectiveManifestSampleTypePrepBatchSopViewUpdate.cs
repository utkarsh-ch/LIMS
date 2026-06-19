using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class EffectiveManifestSampleTypePrepBatchSopViewUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                create or alter  view [dbo].[EffectiveManifestSampleTypePrepBatchSopView]
                as 
                with rankedRows as (
	                select Id, ManifestSampleTypeId, PanelGroupId, PrepBatchSopId, EffectiveOn,
	                ROW_NUMBER() over(partition by PanelGroupId, ManifestSampleTypeId order by EffectiveOn desc) as rn
	                from ManifestSampleTypePrepBatchSop 
	                where EffectiveOn <= getdate()
	                and Active = 1
	                and Deleted = 0
                )

                select  ranked.Id, ManifestSampleTypeId, PanelGroupId, PrepBatchSopId, ranked.EffectiveOn, bsop.SopGroup, bsop.Name as SopName, bsop.Version as SopVersion, bsop.LabId as LabId
                from rankedRows ranked
                join BatchSop bsop on ranked.PrepBatchSopId = bsop.Id
                where ranked.rn = 1
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                create or alter  view [dbo].[EffectiveManifestSampleTypePrepBatchSopView]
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
    }
}
