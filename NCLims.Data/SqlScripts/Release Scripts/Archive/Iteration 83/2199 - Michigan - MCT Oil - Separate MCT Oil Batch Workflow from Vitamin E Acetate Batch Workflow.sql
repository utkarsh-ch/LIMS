
begin tran

--commit
--rollback

declare @labid int
declare @parentId int
declare @childId int

set @labid = (select Id from Lab where slug = 'NCTLM')
set @parentId = (select Id from Panel where LabId = @labid and Slug = 'Vape')
set @childId = (select Id from Panel where LabId = @labid and Slug = 'MCT')

insert into PanelPanel(ParentPanelId, ChildPanelId, CreatedOn, ModifiedOn)
values(@parentId, @childId, GETDATE(), GETDATE())

  
--commit
--rollback

