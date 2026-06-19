--use NCLimsQALocal

EXEC sp_MSforeachtable '
if not exists (select * from sys.columns 
               where object_id = object_id(''?'')
               and name = ''oldId'') 
begin
    ALTER TABLE ? ADD oldId int;
end';

alter table instrumenttypeanalyte
add oldInstrumentTypeId int null,
oldAnalyteId int null

alter table panelpanel
add oldParentPanelId int null,
oldChildPanelId int null

alter table panelanalyte
add oldPanelId int null,
oldAnalyteId int null

---------------------------- End Add OldIds ---------------------------------------

-------------------------  Drop Old Ids -------------------------

EXEC sp_MSforeachtable '
if exists (select * from sys.columns 
               where object_id = object_id(''?'')
               and name = ''oldId'') 
begin
    ALTER TABLE ? DROP COLUMN oldId;
end';

alter table instrumenttypeanalyte
drop column oldInstrumentTypeId,
oldAnalyteId

alter table panelpanel
drop column oldParentPanelId,
oldChildPanelId

alter table panelanalyte
drop column oldPanelId,
oldAnalyteId
