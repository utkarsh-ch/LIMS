            ALTER PROCEDURE [dbo].[PagedBatchSamples]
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