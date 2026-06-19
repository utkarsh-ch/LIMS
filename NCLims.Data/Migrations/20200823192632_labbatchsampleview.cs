using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class labbatchsampleview : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@" 
                    create view dbo.LabBatchSampleView
                    AS
	                    with CTE_Results as
	                    (
		                    select row_number() over (partition by sp.SampleId, p.PanelGroupName 
								                      order by sp.Id
			                    ) as rownum,
			                    s.Id as SampleId,
			                    s.LabSampleNr as LabSampleNr,
			                    s.MetrcPackageNr as MetrcPackageNr,
			                    s.NeededBy as NeededBy,
			                    lb.LabBatchNr as LabBatchNr,
			                    lbsp.BatchType as BatchType,
			                    lbsp.Status as BatchStatus,
			                    sp.Id as SamplePanelId,
			                    p.PanelGroupName as PanelGroupName,
			                    ic.name as ItemCategoryName,
			                    m.ReceivedOn as ReceivedOn,
			                    l.id as LabId
		                    from samplepanel sp
			                     join sample s on sp.sampleId = s.id
			                     join panel p on sp.panelid = p.id
			                     join Lab l on s.LabId = l.id
			                     left join LabBatchSamplePanel lbsp on lbsp.SamplePanelId = sp.Id
			                     left join LabBatch lb on lbsp.LabBatchId = lb.id
			                     join ItemCategory ic on s.ItemCategoryId = ic.id
			                     join Manifest m on s.manifestId = m.id
	                    )
	                    select
		                    SampleId,
		                    LabSampleNr,
		                    MetrcPackageNr,
		                    ReceivedOn,
		                    NeededBy,
		                    SamplePanelId,
		                    PanelGroupName,
		                    ItemCategoryName,
		                    LabBatchNr,
		                    BatchType,
		                    BatchStatus,
		                    LabId
	                    from CTE_Results
	                    where CTE_Results.[rownum] = 1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
