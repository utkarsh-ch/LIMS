-- 2260 - Michigan - Adding a New Batch Workflow - "Conversion Oil"
-- Ran on QA already

begin tran

--commit
--rollback

insert into analytelimit (Active, deleted, upperlimit, AnalyteId, StateId, CreatedOn, ModifiedOn, EffectiveOn, Retest)
select 1, 0, 0, 
(select id from Analyte where cas = 'CONVOIL'),
(select id from state where Abbreviation = 'MI'),
getutcdate(), getutcdate(), '1/1/2000', 0
