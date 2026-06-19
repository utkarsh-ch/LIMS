begin tran

declare @AnalyteId as int = (select id from analyte where cas = 'MI_OTHERTERPS')
declare @LabId as int = (select Id from Lab where Slug='NCTLM')
declare @TerpPanelId as int = (select Id from Panel where Slug='TERPS' and Panel.LabId=@LabId)

update analyte
set name = 'Metrc Other Terpenes'
where id = @AnalyteId

insert into PanelAnalyte(AnalyteId,Computed,PanelId)
values (@AnalyteId,1,@TerpPanelId)

--commit
--rollback