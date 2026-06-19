-- 2292 - Ohio - Add New Terpenes / Reconfigure Some Existing Terpenes
-- Adds the new terpenes to total terpenes.

begin tran

 --commit
 --rollback

declare @labid int = (select id from lab where slug = 'NCTL')
declare @terpPanelId int = (select id from Panel where slug = 'TERPS' and LabId = @labId)

declare @transitionDate datetime = '1/30/2025'
							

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


declare @computedPanelAnalyteId int = (select pa.id 
								from panelanalyte pa
								join panel p on pa.PanelId = p.Id
						        join analyte an on pa.analyteId = an.Id
							    where an.cas = 'TOTTERP'
								and p.Id = @terpPanelId)

insert into PanelAnalyteConstituent (ComputedPanelAnalyteId, Weighting, ConstituentPanelAnalyteId, EffectiveStartDate, EffectiveEndDate, CreatedOn, ModifiedOn, Active, deleted)
select @computedPanelAnalyteId, 1, comppa.Id, @transitionDate, '1/1/9999', getutcdate(), getutcdate(), 1, 0
from @casTable xcas
join Analyte an on xcas.Cas = an.Cas
join PanelAnalyte comppa on an.Id = comppa.AnalyteId
join Panel p on comppa.PanelId = p.Id
where p.Id = @terpPanelId
and an.Cas != 'TOTFARNESOL'

select compan.Cas, compan.Name, constan.Cas, constan.Name, pac.EffectiveStartDate, pac.EffectiveEndDate
from PanelAnalyteConstituent pac
join PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.Id
join Analyte compan on comppa.AnalyteId = compan.Id
join PanelAnalyte constpa on pac.ConstituentPanelAnalyteId = constpa.Id
join Analyte constan on constpa.AnalyteId = constan.Id
join Panel p on comppa.panelId = p.Id
join Lab l on p.LabId = l.Id
where l.Slug = 'NCTL'
and p.Slug = 'TERPS'
and compan.Cas = 'TOTTERP'
and pac.EffectiveEndDate >= getutcdate()
and comppa.EffectiveEndDate >= getutcdate()
order by constan.Name



