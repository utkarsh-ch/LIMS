begin tran

declare @labid int = (select id from lab where slug = 'NCTLM')
declare @panelid int = (select id from panel where slug = 'TERPS' and labid = @labid)
declare @analyteid int = (select id from analyte where cas = '150-86-7')

insert into PanelAnalyte (PanelId, AnalyteId, ComputeReplicate, ComputeAggregate, EffectiveStartDate, 
                         EffectiveEndDate, ForceLoqsToNull, ForceManualPresenceToFalse, Active, Deleted)
select @panelId, @analyteId, 0, 0, '5/20/2024', '1/1/9999', 0, 0, 1, 0 


-- commit
-- rollback