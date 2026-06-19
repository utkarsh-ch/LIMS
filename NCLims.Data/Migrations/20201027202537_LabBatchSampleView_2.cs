using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class LabBatchSampleView_2 : Migration
	{
        protected override void Up(MigrationBuilder migrationBuilder)
		{
			//ALTER VIEW [dbo].[LabBatchSampleView]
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
								lb.Id as LabBatchId,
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
							LabBatchId,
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

			//CREATE PROCEDURE [dbo].[PagedBatchSamples]
			migrationBuilder.Sql(@"
            CREATE PROCEDURE [dbo].[PagedBatchSamples]
                (
                @labId			int,
                @batchType		int = null,
                @panelGroupName	nvarchar(10) = null,
                @itemCategoryName	int = null,
                @sortColumn		nvarchar(50) = null,
                @pageNumber		int,
                @pageSize		int
                )
                AS
                BEGIN
	                -- SET NOCOUNT ON added to prevent extra result sets from
	                -- interfering with SELECT statements.
	                SET NOCOUNT ON;

	                declare 
		                @firstRec int,
		                @lastRec int,
		                @totalRows int
	                
	                set @firstRec = (@pageNumber - 1) * @pageSize;
	                set @lastRec = (@pageNumber * @pageSize + 1);
	                set @totalRows = @firstRec - @lastRec + 1;

	                with CTE_Results as
	                (
		                select row_number() over (partition by SampleId, PanelGroupName 
								                  order by SamplePanelId
			                ) as rownum,
			                s.Id as SampleId,
			                lb.Id as LabBatchId,
			                lb.LabBatchNr as LabBatchNr,
			                s.LabSampleNr as LabSampleNr,
			                s.MetrcPackageNr as MetrcPackageNr,
			                sp.Id as SamplePanelId,
			                p.PanelGroupName as PanelGroupName,
			                ic.Name as ItemCategoryName,
			                m.ReceivedOn as ReceivedOn,
			                s.NeededBy as NeededBy
		                from samplepanel sp
			                inner join sample s on sp.sampleId = s.id
			                inner join manifest m on s.ManifestId = s.Id
			                inner join panel p on sp.panelid = p.id
			                left join LabBatchSamplePanel lbsp on lbsp.SamplePanelId = sp.Id
			                inner join LabBatch lb on lbsp.LabBatchId = lb.id
			                inner join ItemCategory ic on s.ItemCategoryId = ic.id
		                where s.LabId = @labid
			                and (@batchType is null or lbsp.BatchType = @batchType)
			                and (@panelGroupName is null or p.PanelGroupName = @panelGroupName)
			                and (@itemCategoryName is null or ic.Name = @itemCategoryName)
	                )
	                select
		                SampleId,
		                LabBatchId,
		                LabBatchNr,
		                LabSampleNr,
		                MetrcPackageNr,
		                SamplePanelId,
		                PanelGroupName,
		                ItemCategoryName,
		                ReceivedOn,
		                NeededBy
	                from CTE_Results
	                where CTE_Results.[rownum] = 1
                END            
            ");
        }

		protected override void Down(MigrationBuilder migrationBuilder)
		{

		}
	}
}

