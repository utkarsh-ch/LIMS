------------------------------------- Import State File Formats from XImports DB ---------------------------

-------------------------------------------------------
------------ validation xStateFileFormat --------------
-------------------------------------------------------

-- NOTE:   Do this for MI or OH 


declare @stateAbbrev nvarchar(50)
set @stateAbbrev = 'MI'

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = @stateAbbrev)

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (cas COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''
and state = @stateAbbrev

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (itemtype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''
and state = @stateAbbrev

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (itemcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSQA].NCLimsQA.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''
and state = @stateAbbrev


select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (testcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSQA].NCLimsQA.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''
and state = @stateAbbrev


select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (potencycategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSQA].NCLimsQA.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''
and state = @stateAbbrev

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (InhalationCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('INHALED', 'NON-INHALED', '', null)
and state = @stateAbbrev

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (SolventCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('SOLVENT', 'NON-SOLVENT', '', null)
and state = @stateAbbrev

select 'Retest is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (Retest COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('RETEST', 'NON-RETEST', null)
and state = @stateAbbrev

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (licensecategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select clc.name from [AZLIMSQA].NCLimsQA.dbo.clientlicensecategory clc
								join [AZLIMSQA].NCLimsQA.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''
and state = @stateAbbrev

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where (licensetype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSQA].NCLimsQA.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''
and state = @stateAbbrev

select 'State is invalid', state
from [AZXIMPORT].ximport.dbo.xstatefileformat
where state not in ('OH', 'MI')



-------------------------------------------------------
-- copy xStateFileFormat to AnalyteStateFileFormat ----
-------------------------------------------------------


---- delete old limits
delete 
from [AZLIMSQA].NCLimsQA.dbo.analytestatefileformat 
where stateid = @stateid

--- import limits from Ximport
insert into [AZLIMSQA].NCLimsQA.dbo.analytestatefileformat
(active, deleted, analyteid, ItemTypeId, ItemCategoryId, stateid, 
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, Retest, ReportFileFormat, ReportPercent)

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
(case xsff.Retest
   when 'RETEST' then 1
   else 0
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
where xsff.cas <> 'Bogus'
and xsff.state = @stateAbbrev


select count(1)
from [AZXIMPORT].ximport.dbo.xstatefileformat
where state = @stateAbbrev


select count(1)
from [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
where stateid = @stateid

