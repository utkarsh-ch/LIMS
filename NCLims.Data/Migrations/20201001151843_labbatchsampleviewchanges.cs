using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class labbatchsampleviewchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    ALTER view [dbo].[LabBatchSampleView]
                    AS
	                    with CTE_Results as
	                    (
		                    select row_number() over (partition by sp.SampleId, p.PanelGroupName, lbsp.BatchType
								                      order by sp.Id
			                    ) as rownum,
			                    u.UserInitials as AnalystInitials,
			                    lbsp.Status as BatchStatus,
			                    lbsp.BatchType as BatchType,
								lbsp.Id as LabBatchSamplePanelId,
			                    ic.name as ItemCategoryName,
			                    it.name as ItemTypeName,
			                    s.LabSampleNr as LabSampleNr,
			                    lb.LabBatchNr as LabBatchNr,
								(select top 1 id 
									from LabBatchSamplePanel
									where SamplePanelId = sp.Id
									and BatchType = 2  -- PrepBatchType
                                    and Deleted = 0) 
										as PrepBatchSamplePanelId,
								(select top 1 id 
									from LabBatchSamplePanel
									where SamplePanelId = sp.Id
									and BatchType = 3  -- AnalysisBatchType
                                    and Deleted = 0) 
										as AnalysisBatchSamplePanelId,
			                    l.id as LabId,
			                    m.ReceivedOn as ReceivedOn,
			                    s.MetrcPackageNr as MetrcPackageNr,
			                    s.NeededBy as NeededBy,
			                    p.PanelGroupName as PanelGroupName,
			                    s.Id as SampleId,
			                    sp.Id as SamplePanelId
			                    from samplepanel sp
			                     join sample s on sp.sampleId = s.id
			                     join panel p on sp.panelid = p.id
			                     join Lab l on s.LabId = l.id
			                     left join LabBatchSamplePanel lbsp on lbsp.SamplePanelId = sp.Id	
										                    and (lbsp.deleted is null or lbsp.deleted = 0)
			                     left join LabBatch lb on lbsp.LabBatchId = lb.id
			                     join ItemCategory ic on s.ItemCategoryId = ic.id
			                     join ItemType it on ic.ItemTypeId = it.id
			                     join Manifest m on s.manifestId = m.id
			                     left join AspNetUsers u on lb.AnalystId = u.Id
	                    )
	                    select
		                    AnalystInitials,
		                    BatchStatus,
		                    IsNull(BatchType, 1) As BatchType,
							PrepBatchSamplePanelId,
							AnalysisBatchSamplePanelId,
		                    ItemCategoryName,
		                    ItemTypeName,
		                    LabBatchNr,
							LabBatchSamplePanelId,
		                    LabId,
		                    LabSampleNr,
		                    MetrcPackageNr,
		                    NeededBy,
		                    PanelGroupName,
		                    ReceivedOn,
		                    SampleId,
		                    SamplePanelId,
		                    newid() as LabBatchSampleViewId
	                    from CTE_Results
	                    where CTE_Results.[rownum] = 1
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
