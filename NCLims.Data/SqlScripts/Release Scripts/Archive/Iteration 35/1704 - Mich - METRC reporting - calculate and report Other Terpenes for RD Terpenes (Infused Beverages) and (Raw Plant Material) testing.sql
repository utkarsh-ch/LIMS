begin tran

declare @AnalyteId as int
declare @LabId as int = (select Id from Lab where Slug='NCTLM')
declare @TerpPanelId as int = (select Id from Panel where Slug='TERPS' and Panel.LabId=@LabId)
insert into Analyte (Active,Deleted,Cas,Name,Computed)
values (1,0,'MI_OTHERTERPS','MI Other Terpenes',0)

set @AnalyteId=SCOPE_IDENTITY()

set @TerpPanelId= (select Id from Panel
where Slug='TERPS' and LabId=@LabId)

insert into PanelAnalyte(AnalyteId,Computed,PanelId)
values (@AnalyteId,1,@TerpPanelId)

--rollback
--commit



