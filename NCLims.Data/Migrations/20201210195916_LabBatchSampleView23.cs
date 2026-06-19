using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class LabBatchSampleView23 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    Create view [dbo].[LabBatchSampleView2]
                        AS
                        select 
	                        uPrep.UserInitials                          as PrepAnalystInitials,
	                        lbPrep.Id                                   as PrepLabBatchId,
	                        lbPrep.LabBatchNr                           as PrepLabBatchNr, 
	                        lbspPrep.Status                             as PrepBatchStatus,
	                        lbspPrep.BatchType                          as PrepBatchType,
	                        lbspPrep.Id                                 as PrepBatchSamplePanelId,

	                        uAnal.UserInitials                          as AnalysisAnalystInitials,
	                        lbAnal.Id                                   as AnalysisLabBatchId,
	                        lbAnal.LabBatchNr                           as AnalysisLabBatchNr, 
	                        lbspAnal.Status                             as AnalysisBatchStatus,
	                        lbspAnal.BatchType                          as AnalysisBatchType,
	                        lbspAnal.Id                                 as AnalysisBatchSamplePanelId,

	                        ic.Name                                     as ItemCategoryName,
	                        it.Name                                     as ItemTypeName,
	                        l.Id                                        as LabId,
                            s.LabSampleNr                               as LabSampleNr,
	                        s.MetrcPackageNr                            as MetrcPackageNr,
	                        s.NeededBy                                  as NeededBy,
                            p.PanelGroupName                            as PanelGroupName,
                            p.PanelType                                 as PanelType,
	                        m.ReceivedOn                                as ReceivedOn,
	                        s.Id                                        as SampleId,
                            sp.Id                                       as SamplePanelId,
	                        newid()                                     as LabBatchSampleViewId
                          from Sample s
                          left join SamplePanel sp on sp.SampleId = s.Id
                          join Panel p on sp.PanelId = p.Id
                          left join LabBatchSamplePanel lbspPrep on lbspPrep.SamplePanelId = sp.Id  and lbspPrep.BatchType = 2 and (lbspPrep.deleted is null or lbspPrep.deleted = 0)
                          left join LabBatchSamplePanel lbspAnal on lbspAnal.SamplePanelId = sp.Id  and lbspAnal.BatchType = 3 and (lbspAnal.deleted is null or lbspAnal.deleted = 0)
                          left join LabBatch lbPrep on lbspPrep.LabBatchId = lbPrep.Id
                          left join LabBatch lbAnal on lbspAnal.LabBatchId = lbAnal.Id
                          left join AspNetUsers uPrep on lbPrep.AnalystId = uPrep.Id
                          left join AspNetUsers uAnal on lbAnal.AnalystId = uAnal.Id
                          join ItemCategory ic on s.ItemCategoryId = ic.id
                          join ItemType it on ic.ItemTypeId = it.id
                          join Lab l on s.LabId = l.id
                          join Manifest m on s.manifestId = m.id

                          /* Needed to force one row for multiple row in PanelGroup */
                          join (
		                        select distinct -- PanelGroupName, Id,
		                          FIRST_VALUE(Id) OVER (PARTITION BY panelGroupName   
										                           ORDER BY Id ASC  
										                           ROWS UNBOUNDED PRECEDING  
										                          ) AS PanelGroupId 
	                              from Panel 
		                         where NOT ( panelGroupName is NULL OR panelGroupName = '' )
	                        ) as pg on p.Id = pg.PanelGroupId
                ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
