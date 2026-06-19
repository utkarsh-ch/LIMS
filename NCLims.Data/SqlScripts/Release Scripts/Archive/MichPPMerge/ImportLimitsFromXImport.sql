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

-------------------------------------------------------
-------------- validation xAnalyteLimit ---------------
-------------------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xanalytelimit
where cas not in (select cas from dbo.Analyte )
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


-------------------------------------------------------
--------- copy xAnalyteLimit to AnalyteLimit ----------
-------------------------------------------------------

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
