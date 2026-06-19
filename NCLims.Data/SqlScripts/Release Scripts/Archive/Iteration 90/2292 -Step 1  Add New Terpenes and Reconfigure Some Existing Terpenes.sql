-- 2292 - Ohio - Add New Terpenes / Reconfigure Some Existing Terpenes

begin tran

--commit
-- rollback

declare @labid int = (select id from lab where slug = 'NCTL')
declare @terpPanelId int = (select id from Panel where slug = 'TERPS' and LabId = @labId)

declare @transitionDate datetime = '1/19/2025'
							
declare @casTable table (Name nvarchar(100), Cas nvarchar(100), Computed bit, HasCoA bit, 
                         CoAName nvarchar(100), SuperScript nvarchar(100), CcCompoundName nvarchar(100),
						 Lloq float, Uloq float, AnalyteAlias nvarchar(100))

delete from @casTable 

insert into @casTable(Name, Cas, Computed, HasCoA, CoAName, SuperScript, CcCompoundName, Lloq, Uloq, AnalyteAlias)
values
('trans-2-pinanol', '4948-29-2', 0, 1, null, null, 'trans-2-pinanol', 1.25, 125, 'trans-2-pinanol'),
('beta-eudesmol', '473-15-4', 0, 1, null, null, 'beta-eudesmol', 1.25, 125, 'beta-eudesmol'),
('beta-elemene', '515-13-9', 0, 1, null, null, 'beta-elemene', 1.25, 125, 'beta-elemene'),
('beta-caryophyllene/beta-cedrene', '87-44-5+546-28-1', 0, 1, 'beta-caryophyllene', '(1)', 'beta-caryophyllene', 1.50, 1500, 'beta-caryophyllene/beta-cedrene'),
('Farnesol', 'TOTFARNESOL', 1, 1, 'Total Farnesol', null, 'farnesol', 1.25, 125, null),
('Farnesol Isomer 1', 'FARNESOL1', 0, 0, null, null, 'Farnesol Isomer 1', 1.25, 31.25, 'Farnesol Isomer 1'),
('Farnesol Isomer 2', 'FARNESOL2', 0, 0, null, null, 'Farnesol Isomer 2', 1.25, 31.25, 'Farnesol Isomer 2')

insert into Analyte (Cas, Name, Computed, CcCompoundName, Active, deleted, CreatedOn, ModifiedOn)
select ct.Cas, ct.Name, ct.Computed, ct.CcCompoundName, 1, 0, getutcdate(), getutcdate()
from @casTable ct

update pa
set pa.EffectiveEndDate = @transitionDate
from PanelAnalyte pa
join Analyte an on pa.AnalyteId = an.Id
where pa.PanelId = @terpPanelId
and an.Cas = '87-44-5' --beta-caryophyllene

update pac
set pac.EffectiveEndDate = '1/19/2025'
--select compan.Name, constan.Name, pac.EffectiveStartDate, pac.EffectiveEndDate
from PanelAnalyteConstituent pac
join PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.Id
join Analyte compan on comppa.analyteid = compan.Id
join PanelAnalyte constpa on pac.ConstituentPanelAnalyteId = constpa.Id
join Analyte constan on constpa.AnalyteId = constan.Id
join Panel p on comppa.PanelId = p.Id
join Lab l on p.Labid = l.Id
where l.Slug = 'NCTL'
and p.Slug = 'TERPS'
and compan.Cas = 'TOTTERP'
and constan.Cas = '87-44-5'  --beta-caryophyllene





insert into PanelAnalyte (PanelId, AnalyteId, ComputeReplicate, ComputeAggregate, EffectiveStartDate, EffectiveEndDate, ForceLoqsToNull, ForceManualPresenceToFalse, Active, deleted, CreatedOn, ModifiedOn)
select @terpPanelId, an.Id, ct.Computed, ct.Computed, @transitionDate, '1/1/9999', 0, 0, 1, 0, getutcdate(), getutcdate()
from @casTable ct
join Analyte an on ct.Cas = an.Cas

declare @computedPanelAnalyteId int = (select pa.id 
								from panelanalyte pa
								join panel p on pa.PanelId = p.Id
						        join analyte an on pa.analyteId = an.Id
							    where an.cas = 'TOTFARNESOL'
								and p.Id = @terpPanelId)

insert into PanelAnalyteConstituent (ComputedPanelAnalyteId, Weighting, ConstituentPanelAnalyteId, EffectiveStartDate, EffectiveEndDate, CreatedOn, ModifiedOn, Active, deleted)
values
(@computedPanelAnalyteId, 1, 
(select pa.id 
    from PanelAnalyte pa
    join Analyte an on pa.AnalyteId = an.Id
    where pa.PanelId = @terpPanelId
    and an.Cas = 'FARNESOL1'),
@transitionDate, '1/1/9999', getutcdate(), getutcdate(), 1, 0),
(@computedPanelAnalyteId, 1, 
(select pa.id 
    from PanelAnalyte pa
    join Analyte an on pa.AnalyteId = an.Id
    where pa.PanelId = @terpPanelId
    and an.Cas = 'FARNESOL2'),
@transitionDate, '1/1/9999', getutcdate(), getutcdate(), 1, 0)

declare @instrumentTypeId int = (select InstrumentTypeId from panel where Id = @terpPanelId)

insert into InstrumentTypeAnalyteLoq (AnalyteId, InstrumentTypeId, InstrumentLLoq, InstrumentULoq, EffectiveOn, Retest, CreatedOn, ModifiedOn, Active, deleted)
select an.Id, @instrumentTypeId, ct.Lloq, ct.Uloq, @transitionDate, 0, getutcdate(), getutcdate(), 1,0
from @casTable ct
join Analyte an on ct.Cas = an.cas

insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedOn)
select an.Id, @instrumentTypeId, ct.AnalyteAlias, getutcdate(), getutcdate()
from @casTable ct
join analyte an on ct.Cas = an.cas
where ct.AnalyteAlias is not null

insert into AnalyteCoAFormat (AnalyteId, CoaName, CoaOrder, BoldStyle, SuperScript, LabId, EffectiveOn, Retest, CreatedOn, ModifiedOn, Active, deleted)
select an.Id, ct.CoAName, 0, 0, ct.SuperScript, @labid, @transitionDate, 0, getutcdate(), getutcdate(), 1, 0
from @casTable ct
join Analyte an on ct.Cas = an.Cas
where ct.HasCoA = 1










