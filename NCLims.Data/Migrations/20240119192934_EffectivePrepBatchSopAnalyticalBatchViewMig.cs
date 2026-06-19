using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class EffectivePrepBatchSopAnalyticalBatchViewMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                create or alter view EffectivePrepBatchSopAnalyticalBatchSopView
                as
                with rankedRows as (
	                Select Id, PrepBatchSopId, AnalyticalBatchSopId, EffectiveOn, ROW_NUMBER()
		                over (partition by PrepBatchSopId order by EffectiveOn desc) as rn
	                from PrepBatchSopAnalyticalBatchSop
	                where EffectiveOn <= getdate()
	                and Active = 1
	                and Deleted = 0
                )
                select ranked.Id, PrepBatchSopId, AnalyticalBatchSopId, EffectiveOn, bsop.Name as AnalyticalSopName, bsop.Version as AnalyticalSopVersion, bsop.LabId as LabId
                from rankedRows ranked
                join BatchSop bsop on ranked.AnalyticalBatchSopId = bsop.Id
                where ranked.rn = 1
            ");
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EffectivePrepBatchSopAnalyticalBatchSopView");
        }
    }
}
