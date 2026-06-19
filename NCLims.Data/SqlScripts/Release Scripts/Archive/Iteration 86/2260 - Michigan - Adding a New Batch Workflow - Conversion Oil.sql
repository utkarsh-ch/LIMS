
begin tran

--commit
--rollback

DECLARE @LabId int = (Select Id from Lab where Slug = 'NCTLM')

DECLARE @PanelId int 

DECLARE @AnalyteId int 

Insert Into Panel(Active, Deleted, Name, CreatedOn, LabId, ScaleFactor, SignificantDigits, Slug, PanelType, PlantSop, PanelGroupName)
select 1, 0, 'Conversion Oil', getdate(), @LabId, 0, 0, 'CO', 21, 'SOP-530', 'Conversion Oil'

Set @PanelId = SCOPE_IDENTITY()

Insert Into Analyte(Active, Deleted, Name, Computed, CreatedOn, Cas)
Select 1, 0, 'Synthetic or hemp-derived tetrahydrocannabinol (THC)', 0, getdate(), 'CONVOIL'

Set @AnalyteId = SCOPE_IDENTITY()

Insert into PanelAnalyte(PanelId, AnalyteId, CreatedOn, Active, Deleted)
Select @PanelId, @AnalyteId, getdate(), 1, 0

Insert into AnalyteCoAFormat(Active, Deleted, AnalyteId, CoaName, BoldStyle, CoaOrder, LabId, CreatedOn)
Select 1, 0, @AnalyteId, 'Synthetic or hemp-derived tetrahydrocannabinol (THC)', 0, 0, @LabId, getdate()

  
--commit
--rollback

