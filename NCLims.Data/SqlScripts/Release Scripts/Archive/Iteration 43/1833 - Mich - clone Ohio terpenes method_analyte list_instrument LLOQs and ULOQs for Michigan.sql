
begin tran

declare @ohlabId int = 1001
declare @milabid int = 1003
declare @ohPanelId int = (select id from panel where labid = @ohLabid and slug = 'TERPS')
declare @miPanelId int = (select id from panel where labid = @miLabid and slug = 'TERPS')
declare @ohStateId int = (select id from state where Abbreviation = 'OH')
declare @miStateId int = (select id from state where Abbreviation = 'MI')

declare @ohInstrumentTypeId int = (select instrumenttypeid from panel where labid = @ohLabid and slug = 'TERPS')
declare @miInstrumentTypeId int = (select instrumenttypeid from panel where labid = @miLabid and slug = 'TERPS')

-- Gather all possible terpenes.
select pa.AnalyteId into #allTerpenes
from panelanalyte pa
where pa.PanelId = @ohPanelId
or pa.PanelId = @miPanelId

 -- Gather Ohio terpenes.
select pa.analyteid into #ohPanelanalyteIds
from panelanalyte pa 
where pa.PanelId = @ohPanelId


-- Gather Mich terpenes
select pa.analyteid into #miPanelanalyteIds
from panelanalyte pa 
where pa.PanelId = @miPanelId



------------------------------- PanelAnalyte ------------------------------------------
delete pa
--select *
from panelanalyte pa
where pa.panelid = @mipanelid

insert into panelanalyte (PanelId, AnalyteId, CreatedOn, ModifiedBy, ModifiedOn, Computed, oldId, oldPanelId, oldAnalyteId)
select @miPanelId, AnalyteId, CreatedOn, ModifiedBy, ModifiedOn, Computed, oldId, oldPanelId, oldAnalyteId
from panelanalyte pa
where pa.PanelId = @ohpanelid

--------------------------- InstrumentTypeAnalyte --------------------------------------

-- Delete all possible terpene instrumenttypeanalytes from Mich
delete ita
--select *
from InstrumentTypeAnalyte ita
join #allTerpenes allT on ita.AnalyteId = allT.AnalyteId
where ita.InstrumentTypeId = @miInstrumentTypeId


-- Insert Ohio terpene instrumenttypeanalytes into Mich
insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedBy, ModifiedOn, oldId, oldInstrumentTypeId, oldAnalyteId)
select ita.AnalyteId, @miInstrumentTypeId, AnalyteAlias, ita.CreatedOn, ita.ModifiedBy, ita.ModifiedOn, ita.oldId, oldInstrumentTypeId, ita.oldAnalyteId
--select *
from InstrumentTypeAnalyte ita
join #ohPanelanalyteIds opa on ita.AnalyteId = opa.AnalyteId


----------------------------------------------- AnalyteCoaFormat -----------------------------------------------------------------------------
delete acoa
from AnalyteCoaFormat acoa
join #allTerpenes allT on acoa.AnalyteId = allT.AnalyteId
where acoa.LabId = @milabId

insert into AnalyteCoAFormat (Active, Deleted, AnalyteId, CoaName, CoaOrder, BoldStyle, LabId,CreatedOn, ModifiedBy, ModifiedOn, Superscript, EffectiveOn)
select Active, Deleted, acoa.AnalyteId, CoaName, CoaOrder, BoldStyle, @milabid, acoa.CreatedOn, acoa.ModifiedBy, acoa.ModifiedOn, Superscript, EffectiveOn
--select *
from AnalyteCoaFormat acoa
join #ohPanelanalyteIds opa on acoa.AnalyteId = opa.AnalyteId
where acoa.labid = @ohlabid

-------------------------------------------- AnalyteLimit -----------------------------------------------------------------------------
delete ali
from AnalyteLimit ali
join #allTerpenes allT on ali.AnalyteId = allT.AnalyteId
where ali.StateId = @ohStateId

insert into AnalyteLimit (Active, Deleted, UpperLimit, AnalyteId, StateId, CreatedOn, ModifiedBy, ModifiedOn, ContainerLimitMg, ServingLimitMg, EffectiveOn, Retest)
select Active, Deleted, UpperLimit, al.AnalyteId, @miStateId, al.CreatedOn, al.ModifiedBy, al.ModifiedOn, ContainerLimitMg, ServingLimitMg, EffectiveOn, Retest
from AnalyteLimit al
join #ohPanelanalyteIds opa on al.AnalyteId = opa.AnalyteId
where al.StateId = @ohStateId

----------------------------------------------- InstrumentTypeAnalyteLoq --------------------------------------------

delete iloq
from InstrumentTypeAnalyteLoq iloq
join #allTerpenes allT on iloq.AnalyteId = allT.AnalyteId
where iloq.InstrumentTypeId = @miInstrumentTypeId

insert into InstrumentTypeAnalyteLoq (Active, Deleted, AnalyteId, InstrumentTypeId, StateId, CreatedOn, ModifiedBy, ModifiedOn,  InstrumentLLoq, EffectiveOn, InstrumentULoq, Retest)
select Active, Deleted, iloq.AnalyteId, @miInstrumentTypeId, StateId, iloq.CreatedOn, iloq.ModifiedBy, iloq.ModifiedOn, InstrumentLLoq, EffectiveOn, InstrumentULoq, Retest
--select *
from InstrumentTypeAnalyteLoq iloq
join #ohPanelanalyteIds opa on iloq.AnalyteId = opa.AnalyteId
where iloq.InstrumentTypeId = @ohInstrumentTypeId

--------------------------------------------------- Analyte State File Format -----------------------------------------------------------

delete asf
from AnalyteStateFileFormat asf
join #allTerpenes allT on asf.AnalyteId = allT.AnalyteId
where asf.StateId = @miStateId

insert into AnalyteStateFileFormat (Active, Deleted, AnalyteId, ReportFileFormat, ReportPercent, ItemTypeId, CreatedOn, ModifiedBy, ModifiedOn, StateId,  Retest, EffectiveOn)
select asf.Active, asf.Deleted, asf.AnalyteId, ReportFileFormat, ReportPercent, 
(select id from ItemType where name = it.Name and StateId = @miStateId),
asf.CreatedOn, asf.ModifiedBy, asf.ModifiedOn, @miStateId, Retest, EffectiveOn
--select *
from AnalyteStateFileFormat asf
join #ohPanelanalyteIds opa on asf.analyteid = opa.analyteid
join ItemType it on asf.ItemTypeId = it.Id
where asf.stateId = @ohStateId


-- commit
-- rollback
