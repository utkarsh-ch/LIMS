using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_LabBatchSampleView2_NeededBy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER view [dbo].[LabBatchSampleView2]
                AS
                    with CTE_Results as
                    (
		                select row_number() over (partition by sp.SampleId, p.PanelGroupName, lbspPrep.BatchType, lbspAnal.BatchType
								                    order by sp.Id
		                ) as rownum,	                
                        uPrep.UserInitials   as PrepAnalystInitials,
	                    lbPrep.Id            as PrepLabBatchId,
	                    lbPrep.LabBatchNr    as PrepLabBatchNr, 
	                    lbspPrep.Status      as PrepBatchStatus,
	                    lbspPrep.BatchType   as PrepBatchType,
	                    lbspPrep.Id          as PrepBatchSamplePanelId,

	                    uAnal.UserInitials   as AnalysisAnalystInitials,
	                    lbAnal.Id            as AnalysisLabBatchId,
	                    lbAnal.LabBatchNr    as AnalysisLabBatchNr, 
	                    lbspAnal.Status      as AnalysisBatchStatus,
	                    lbspAnal.BatchType   as AnalysisBatchType,
	                    lbspAnal.Id          as AnalysisBatchSamplePanelId,

	                    ic.Name              as ItemCategoryName,
	                    it.Name              as ItemTypeName,
	                    l.Id                 as LabId,
                        s.LabSampleNr        as LabSampleNr,
	                    s.MetrcPackageNr     as MetrcPackageNr,
	                    sp.NeededBy          as NeededBy,
                        p.PanelGroupName     as PanelGroupName,
                        p.PanelType          as PanelType,
                        sp.Rush              as Rush,
	                    m.ReceivedOn         as ReceivedOn,
	                    s.Id                 as SampleId,
                        s.Notes              as SampleNotes,
                        sp.Id                as SamplePanelId,
	                    newid()              as LabBatchSampleViewId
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
                        left join (
		                    select distinct -- PanelGroupName, Id,
		                        FIRST_VALUE(Id) OVER (PARTITION BY panelGroupName   
										                        ORDER BY Id ASC  
										                        ROWS UNBOUNDED PRECEDING  
										                        ) AS PanelGroupId 
	                            from Panel 
		                        where NOT ( panelGroupName is NULL OR panelGroupName = '' )
	                    ) as pg on p.Id = pg.PanelGroupId

                        where 1 = 1
                          and sp.Deleted       is null or sp.Deleted = 0       and sp.Active = 1
                          and p.Deleted = 0    and p.Active = 1
                          and lbspPrep.Deleted is null or lbspPrep.Deleted = 0 and lbspPrep.Active = 1
                          and lbspAnal.Deleted is null or lbspAnal.Deleted = 0 and lbspAnal.Active = 1
                          and lbPrep.Deleted   is null or lbPrep.Deleted = 0   and lbPrep.Active = 1
                          and lbAnal.Deleted   is null or lbAnal.Deleted = 0   and lbAnal.Active = 1
                          and ic.Deleted = 0   and ic.Active = 1
                          and it.Deleted = 0   and it.Active = 1
                          and l.Deleted = 0    and l.Active = 1
                          and m.Deleted = 0    and m.Active = 1
                    )
                    select 
                        rownum,

                        PrepAnalystInitials,
                        PrepLabBatchId,
                        PrepLabBatchNr, 
                        PrepBatchStatus,
                        PrepBatchType,
                        PrepBatchSamplePanelId,

                        AnalysisAnalystInitials,
                        AnalysisLabBatchId,
                        AnalysisLabBatchNr, 
                        AnalysisBatchStatus,
                        AnalysisBatchType,
                        AnalysisBatchSamplePanelId,

                        ItemCategoryName,
                        ItemTypeName,
                        LabId,
                        LabSampleNr,
                        MetrcPackageNr,
                        NeededBy,
                        PanelGroupName,
                        PanelType,
                        ReceivedOn,
                        Rush,
                        SampleId,
                        SampleNotes,
                        SamplePanelId,
                        LabBatchSampleViewId
                    from CTE_Results
                    where CTE_Results.[rownum] = 1

                    --and Rush = 1;
                    --and LabSampleNr = '10320'
                    --order by 1, 2, 3

                    --and PrepLabBatchNr = 'PR10343'
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER view [dbo].[LabBatchSampleView2]
                AS
                    with CTE_Results as
                    (
		                select row_number() over (partition by sp.SampleId, p.PanelGroupName, lbspPrep.BatchType, lbspAnal.BatchType
								                    order by sp.Id
		                ) as rownum,	                
                        uPrep.UserInitials   as PrepAnalystInitials,
	                    lbPrep.Id            as PrepLabBatchId,
	                    lbPrep.LabBatchNr    as PrepLabBatchNr, 
	                    lbspPrep.Status      as PrepBatchStatus,
	                    lbspPrep.BatchType   as PrepBatchType,
	                    lbspPrep.Id          as PrepBatchSamplePanelId,

	                    uAnal.UserInitials   as AnalysisAnalystInitials,
	                    lbAnal.Id            as AnalysisLabBatchId,
	                    lbAnal.LabBatchNr    as AnalysisLabBatchNr, 
	                    lbspAnal.Status      as AnalysisBatchStatus,
	                    lbspAnal.BatchType   as AnalysisBatchType,
	                    lbspAnal.Id          as AnalysisBatchSamplePanelId,

	                    ic.Name              as ItemCategoryName,
	                    it.Name              as ItemTypeName,
	                    l.Id                 as LabId,
                        s.LabSampleNr        as LabSampleNr,
	                    s.MetrcPackageNr     as MetrcPackageNr,
	                    s.NeededBy          as NeededBy,
                        p.PanelGroupName     as PanelGroupName,
                        p.PanelType          as PanelType,
                        sp.Rush              as Rush,
	                    m.ReceivedOn         as ReceivedOn,
	                    s.Id                 as SampleId,
                        s.Notes              as SampleNotes,
                        sp.Id                as SamplePanelId,
	                    newid()              as LabBatchSampleViewId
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
                        left join (
		                    select distinct -- PanelGroupName, Id,
		                        FIRST_VALUE(Id) OVER (PARTITION BY panelGroupName   
										                        ORDER BY Id ASC  
										                        ROWS UNBOUNDED PRECEDING  
										                        ) AS PanelGroupId 
	                            from Panel 
		                        where NOT ( panelGroupName is NULL OR panelGroupName = '' )
	                    ) as pg on p.Id = pg.PanelGroupId

                        where 1 = 1
                          and sp.Deleted       is null or sp.Deleted = 0       and sp.Active = 1
                          and p.Deleted = 0    and p.Active = 1
                          and lbspPrep.Deleted is null or lbspPrep.Deleted = 0 and lbspPrep.Active = 1
                          and lbspAnal.Deleted is null or lbspAnal.Deleted = 0 and lbspAnal.Active = 1
                          and lbPrep.Deleted   is null or lbPrep.Deleted = 0   and lbPrep.Active = 1
                          and lbAnal.Deleted   is null or lbAnal.Deleted = 0   and lbAnal.Active = 1
                          and ic.Deleted = 0   and ic.Active = 1
                          and it.Deleted = 0   and it.Active = 1
                          and l.Deleted = 0    and l.Active = 1
                          and m.Deleted = 0    and m.Active = 1
                    )
                    select 
                        rownum,

                        PrepAnalystInitials,
                        PrepLabBatchId,
                        PrepLabBatchNr, 
                        PrepBatchStatus,
                        PrepBatchType,
                        PrepBatchSamplePanelId,

                        AnalysisAnalystInitials,
                        AnalysisLabBatchId,
                        AnalysisLabBatchNr, 
                        AnalysisBatchStatus,
                        AnalysisBatchType,
                        AnalysisBatchSamplePanelId,

                        ItemCategoryName,
                        ItemTypeName,
                        LabId,
                        LabSampleNr,
                        MetrcPackageNr,
                        NeededBy,
                        PanelGroupName,
                        PanelType,
                        ReceivedOn,
                        Rush,
                        SampleId,
                        SampleNotes,
                        SamplePanelId,
                        LabBatchSampleViewId
                    from CTE_Results
                    where CTE_Results.[rownum] = 1

                    --and Rush = 1;
                    --and LabSampleNr = '10320'
                    --order by 1, 2, 3

                    --and PrepLabBatchNr = 'PR10343'
                        ");
        }
    }
}

