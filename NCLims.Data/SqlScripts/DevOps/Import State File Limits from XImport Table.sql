------------------------------------- Import Limits from XImports DB ---------------------------

-------------------------------------------------------
------------ validation xAnalyteLimits --------------
-------------------------------------------------------



declare @stateAbbrev nvarchar(50)
set @stateAbbrev = 'OH'

declare @stateid int
set @stateid = (select id from  [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = @stateAbbrev)

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (cas COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select cas from  [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''


select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (itemtype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from  [AZLIMSQA].NCLimsQA.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''


select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (itemcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from  [AZLIMSQA].NCLimsQA.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''



select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (testcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from  [AZLIMSQA].NCLimsQA.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''



select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (potencycategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from  [AZLIMSQA].NCLimsQA.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''


select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (InhalationCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('INHALED', 'NON-INHALED', '', null)


select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (SolventCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('SOLVENT', 'NON-SOLVENT', '', null)


select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (licensecategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select clc.name from  [AZLIMSQA].NCLimsQA.dbo.clientlicensecategory clc
								join  [AZLIMSQA].NCLimsQA.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''


select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xAnalyteLimit
where (licensetype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from  [AZLIMSQA].NCLimsQA.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''


go

-------------------------------------------------------
-- copy xAnalyteLimit to target Lims DB----
-------------------------------------------------------
declare @stateAbbrev nvarchar(50)
set @stateAbbrev = 'OH'

declare @stateid int
set @stateid = (select id from  [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = @stateAbbrev)

-- delete old limits
delete 
from  [AZLIMSQA].NCLimsQA.dbo.analytelimit
where stateid = @stateid

-- import limits from Ximport
insert into  [AZLIMSQA].NCLimsQA.dbo.analytelimit
(active, deleted, analyteid, ItemTypeId, ItemCategoryId, stateid, 
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, UpperLimit, ContainerLimitMg, ServingLimitMg)
select 1, 0, an.id, it.id, ic.id as itemcategory, @stateid, tc.id, clt.id, clc.id,
(case xal.InhalationCategory
   when 'INHALED' then 1 
   when 'NON-INHALED' then 0
   else null
end),
pc.id, 
(case xal.SolventCategory
   when 'SOLVENT' then 1 
   when 'NON-SOLVENT' then 0
   else null
end),
xal.UpperLimit,
xal.ContainerLimitMg,
xal.ServingLimtMg
--select an.cas, xsff.analyte
from [AZXIMPORT].ximport.dbo.xAnalyteLimit xal
left join  [AZLIMSQA].NCLimsQA.dbo.analyte an on xal.cas = an.cas
left join  [AZLIMSQA].NCLimsQA.dbo.itemtype it on xal.itemtype = it.name and it.stateid = @stateid
left join  [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on xal.ItemCategory = ic.Name and ic.stateid = @stateid
left join  [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on xal.TestCategory = tc.Name and tc.StateId  = @stateid
left join  [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on xal.PotencyCategory = pc.name and pc.stateid = @stateid
left join  [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on xal.licensetype = clt.name and clt.StateId = @stateid
left join  [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on xal.licensecategory = clc.name
left join  [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid
where xal.cas <> 'Bogus'



select count(1)
from [AZXIMPORT].ximport.dbo.xAnalyteLimit



select count(1)
from  [AZLIMSQA].NCLimsQA.dbo.analytelimit
where stateid = @stateid
