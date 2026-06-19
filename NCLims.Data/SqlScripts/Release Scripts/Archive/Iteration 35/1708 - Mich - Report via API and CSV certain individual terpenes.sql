declare @AnalyteId as int
declare @LabId as int = (select Id from Lab where Slug='NCTLM')
declare @TerpPanelId as int = (select Id from Panel where Slug='TERPS' and LabId=@LabId)

insert into Analyte (Active,Deleted,Cas,Name,Computed)
values (1,0,'150-86-7','Phytol',0)

set @AnalyteId=SCOPE_IDENTITY()

insert into PanelAnalyte(AnalyteId,Computed,PanelId)
values(@AnalyteId,1,@TerpPanelId)