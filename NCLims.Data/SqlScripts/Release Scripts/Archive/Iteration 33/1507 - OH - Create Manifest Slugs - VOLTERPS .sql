begin tran

declare @labid int
declare @stateid int
set @labid = (select Id from lab where slug = 'NCTL')
set @stateid = (select StateId from lab where slug = 'NCTL')


Declare @TerpPanelId int = (select Id from Panel where Slug='TERPS' and LabId=@labid)
Declare @VTestingPMId int =(select Id from TestCategory Where Name='Voluntary Testing - Terpenes (Plant Material)' and StateId=@stateid)
Declare @VTestingPPId int=(select Id from TestCategory Where Name='Voluntary Testing - Terpenes (Processed Products)' and StateId=@stateid)

IF @VTestingPMId is not null and @VTestingPPId is not null

Begin

Insert Into Panel(ACtive, Deleted, Name,LabId, ScaleFactor, SignificantDigits, PanelType, PanelGroupName, Slug, 
QualitativeFirst, RequiresMoistureContent, DecimalFormatType, TestCategoryId)

Select 1, 0, 'Voluntary Testing - Terpenes (Plant Material)',@labid, 0, 0, 0, '', 'VOLTERPF', 
0, 0, 1, @VTestingPMId

Insert into PanelPanel(ParentPanelId, ChildPanelId)
Select (Select SCOPE_IDENTITY()), @TerpPanelId

Insert Into Panel(Active, Deleted, Name,LabId, ScaleFactor, SignificantDigits, PanelType, PanelGroupName, Slug, 
QualitativeFirst, RequiresMoistureContent, DecimalFormatType, TestCategoryId)

Select 1, 0, 'Voluntary Testing - Terpenes (Processed Products)',@labid, 0, 0, 0, '', 'VOLTERPPP', 
0, 0, 1, @VTestingPPId

Insert into PanelPanel(ParentPanelId, ChildPanelId)
Select (Select SCOPE_IDENTITY()), @TerpPanelId

End

--Rollback
--Commit

