------------------------------------ Import Limits from XImports ---------------------------------
-- Clean up ximport table

update [AZXIMPORT].ximport.dbo.xanalytelimit
set itemtype = null
where trim(itemtype) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set itemcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set testcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set potencycategory = null
where trim(potencycategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set inhalationcategory = null
where trim(inhalationcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set solventcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set licensecategory = null
where trim(licensecategory) is null

update [AZXIMPORT].ximport.dbo.xanalytelimit
set licensetype = null
where trim(licensetype) is null

go


---- validation 
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xanalytelimit
where cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xanalytelimit
where itemtype not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where itemcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''

select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where testcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''

select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where potencycategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where InhalationCategory not in ('INHALED', 'NON-INHALED', '', null)

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where SolventCategory not in ('SOLVENT', 'NON-SOLVENT', '', null)

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xanalytelimit
where licensecategory not in (select clc.name from [AZLIMSQA].NCLimsQA.dbo.clientlicensecategory clc
								join [AZLIMSQA].NCLimsQA.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xanalytelimit
where licensetype not in (select name from [AZLIMSQA].NCLimsQA.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''

go

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

---- delete old limits

delete 
from [AZLIMSQA].NCLimsQA.dbo.analytelimit 
where stateid = @stateid

--- import limits from Ximport

insert into [AZLIMSQA].NCLimsQA.dbo.analytelimit
(active, deleted, upperlimit, analyteid, ItemTypeId, ItemCategoryId, stateid, 
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, ContainerLimitMg, ServingLimitMg)
select 1, 0, xalim.upperlimit, an.id, it.id, ic.id, @stateid, tc.id, clt.id, clc.id,
(case xalim.InhalationCategory
   when 'INHALED' then 1 
   when 'NON-INHALED' then 0
   else null
end),
pc.id, 
(case xalim.SolventCategory
   when 'SOLVENT' then 1 
   when 'NON-SOLVENT' then 0
   else null
end),
xalim.ContainerLimitMg,
xalim.ServingLimtMg
--select an.cas, xalim.analyte
from [AZXIMPORT].ximport.dbo.xanalytelimit xalim
join [AZLIMSQA].NCLimsQA.dbo.analyte an on xalim.cas = an.cas
left join [AZLIMSQA].NCLimsQA.dbo.itemtype it on xalim.itemtype = it.name and it.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on xalim.ItemCategory = ic.Name 
left join [AZLIMSQA].NCLimsQA.dbo.ItemType itic on ic.ItemTypeId = itic.id and itic.StateId = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on xalim.TestCategory = tc.Name and tc.StateId  = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on xalim.PotencyCategory = pc.name and pc.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on xalim.licensetype = clt.name and clt.StateId = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on xalim.licensecategory = clc.name
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid


select count(1)
from [AZXIMPORT].ximport.dbo.xanalytelimit


select count(1)
from [AZLIMSQA].NCLimsQA.dbo.analytelimit
where stateid = @stateid

go

-------------------------------------------- Import LOQs from XImport ------------------------------------------------------------------

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

-- Validate ximport

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq
where cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''

select 'InstrumentType is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq
where itemtype not in (select name from [AZLIMSQA].NCLimsQA.dbo.itemtype where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''

select 'InstrumentType is not in target', cas, InstrumentType
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq
where InstrumentType not in (select name from [AZLIMSQA].NCLimsQA.dbo.InstrumentType where labid = @labid)
and trim(InstrumentType) is not null
and InstrumentType <> ''

go

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')


delete iloq
--select *
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on iloq.InstrumentTypeId = it.id
where it.labid = @labid


insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
(active, deleted, analyteid, instrumenttypeid, itemtypeid, stateid, loq)
select 1, 0, an.id, it.id, itemtype.id, @stateid, xloq.loq
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq xloq
join [AZLIMSQA].NCLimsQA.dbo.analyte an on xloq.cas = an.cas
join [AZLIMSQA].NCLimsQA.dbo.instrumenttype it on xloq.instrumenttype = it.name and it.labid = @labid
left join [AZLIMSQA].NCLimsQA.dbo.itemtype itemtype on xloq.ItemType = itemtype.Name and itemtype.stateid = @stateid
where xloq.loq is not null
and xloq.loq <> ''

go

------------------------------- Import CoAFormats from XImports --------------------------------------------

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set itemtype = null
where trim(itemtype) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set itemcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set testcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set potencycategory = null
where trim(potencycategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set inhalationcategory = null
where trim(inhalationcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set solventcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set licensecategory = null
where trim(licensecategory) is null

update [AZXIMPORT].ximport.dbo.xanalytecoaformat
set licensetype = null
where trim(licensetype) is null

go


---- validation 
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where itemtype not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where itemcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''

select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where testcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''

select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where potencycategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where InhalationCategory not in ('INHALED', 'NON-INHALED', '', null)

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where SolventCategory not in ('SOLVENT', 'NON-SOLVENT', '', null)

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where licensecategory not in (select clc.name from [AZLIMSQA].NCLimsQA.dbo.clientlicensecategory clc
								join [AZLIMSQA].NCLimsQA.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xanalytecoaformat
where licensetype not in (select name from [AZLIMSQA].NCLimsQA.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''

go

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

---- delete old coaformats

delete 
from [AZLIMSQA].NCLimsQA.dbo.analytecoaformat
where labid = @labid

--- import coaformats from Ximport

insert into [AZLIMSQA].NCLimsQA.dbo.analytecoaformat
(active, deleted, analyteid, CoaName, CoaOrder, BoldStyle, ItemTypeId, ItemCategoryId,
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, Labid)
select 1, 0, an.id, xcoa.CoaName, xcoa.CoaOrder, xcoa.CoaBold, it.id, ic.id, tc.id, clt.id, clc.id,
(case xcoa.InhalationCategory
   when 'INHALED' then 1 
   when 'NON-INHALED' then 0
   else null
end),
pc.id, 
(case xcoa.SolventCategory
   when 'SOLVENT' then 1 
   when 'NON-SOLVENT' then 0
   else null
end),
@labid
--select an.cas, xcoa.analyte
from [AZXIMPORT].ximport.dbo.xanalytecoaformat xcoa
join [AZLIMSQA].NCLimsQA.dbo.analyte an on xcoa.cas = an.cas
left join [AZLIMSQA].NCLimsQA.dbo.itemtype it on xcoa.itemtype = it.name and it.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on xcoa.ItemCategory = ic.Name 
left join [AZLIMSQA].NCLimsQA.dbo.ItemType itic on ic.ItemTypeId = itic.id and itic.StateId = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on xcoa.TestCategory = tc.Name and tc.StateId  = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on xcoa.PotencyCategory = pc.name and pc.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on xcoa.licensetype = clt.name and clt.StateId = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on xcoa.licensecategory = clc.name
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid



select count(1)
from [AZXIMPORT].ximport.dbo.xanalytecoaformat


select count(1)
from [AZLIMSQA].NCLimsQA.dbo.analytecoaformat
where labid = 1003

--select xcoa.cas
--from [AZXIMPORT].ximport.dbo.xanalytecoaformat xcoa
--where xcoa.cas not in 
--(select an.cas
--from [AZLIMSQA].NCLimsQA.dbo.analytecoaformat coaf
--join [AZLIMSQA].NCLimsQA.dbo.analyte an on coaf.AnalyteId = an.id
--where coaf.labId = 1003
--)

--select an.cas
--from [AZLIMSQA].NCLimsQA.dbo.analytecoaformat coaf
--join [AZLIMSQA].NCLimsQA.dbo.analyte an on coaf.AnalyteId = an.id
--where coaf.labId = 1003
--and an.cas not in 
--( select cas from [AZXIMPORT].ximport.dbo.xanalytecoaformat)


go

------------------------------------------------------------ Import State File Formats from XImports

update [AZXIMPORT].ximport.dbo.xstatefileformat
set itemcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set testcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set potencycategory = null
where trim(potencycategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set inhalationcategory = null
where trim(inhalationcategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set solventcategory = null
where trim(itemcategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set licensecategory = null
where trim(licensecategory) is null

update [AZXIMPORT].ximport.dbo.xstatefileformat
set licensetype = null
where trim(licensetype) is null

go

-------------------------------------------------------
------------ validation xStateFileFormat --------------
-------------------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xstatefileformat
where cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where itemtype not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where itemcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''

select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where testcategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''

select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where potencycategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where InhalationCategory not in ('INHALED', 'NON-INHALED', '', null)

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where SolventCategory not in ('SOLVENT', 'NON-SOLVENT', '', null)

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where licensecategory not in (select clc.name from [AZLIMSQA].NCLimsQA.dbo.clientlicensecategory clc
								join [AZLIMSQA].NCLimsQA.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where licensetype not in (select name from [AZLIMSQA].NCLimsQA.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''

go

-------------------------------------------------------
-- copy xStateFileFormat to AnalyteStateFileFormat ----
-------------------------------------------------------

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

---- delete old limits
delete 
from [AZLIMSQA].NCLimsQA.dbo.analytestatefileformat 
where stateid = @stateid

--- import limits from Ximport
insert into [AZLIMSQA].NCLimsQA.dbo.analytestatefileformat
(active, deleted, analyteid, ItemTypeId, ItemCategoryId, stateid, 
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, ReportFileFormat, ReportPercent)

select 1, 0, an.id, it.id, ic.id as itemcategory, @stateid, tc.id, clt.id, clc.id,
(case xsff.InhalationCategory
   when 'INHALED' then 1 
   when 'NON-INHALED' then 0
   else null
end),
pc.id, 
(case xsff.SolventCategory
   when 'SOLVENT' then 1 
   when 'NON-SOLVENT' then 0
   else null
end),
xsff.ReportFileFormat,
xsff.ReportPercent
--select an.cas, xsff.analyte
from [AZXIMPORT].ximport.dbo.xstatefileformat xsff
left join [AZLIMSQA].NCLimsQA.dbo.analyte an on xsff.cas = an.cas
left join [AZLIMSQA].NCLimsQA.dbo.itemtype it on xsff.itemtype = it.name and it.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on xsff.ItemCategory = ic.Name and ic.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on xsff.TestCategory = tc.Name and tc.StateId  = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on xsff.PotencyCategory = pc.name and pc.stateid = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on xsff.licensetype = clt.name and clt.StateId = @stateid
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on xsff.licensecategory = clc.name
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid


select count(1)
from [AZXIMPORT].ximport.dbo.xstatefileformat


select count(1)
from [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
where stateid = @stateid
