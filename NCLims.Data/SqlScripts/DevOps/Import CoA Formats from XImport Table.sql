------------------------------------- Import State File Formats from XImports DB ---------------------------

-------------------------------------------------------
------------ validation xCoAFormat --------------
-------------------------------------------------------

-- NOTE:   Do this for NCTL or NCTLM

declare @labSlug nvarchar(50)
set @labSlug = 'NCTLM'

declare @labid int
set @labid = (select id from [AZLIMSSTAGING].NCLimsStaging.dbo.Lab where Slug = @labslug)

declare @stateid int
set @stateid = (select stateid from [AZLIMSSTAGING].NCLimsStaging.dbo.Lab where id = @labid)

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (cas COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select cas from [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''
and lab = @labSlug

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (itemtype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''
and lab = @labSlug

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (itemcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''
and lab = @labSlug


select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (testcategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''
and lab = @labSlug


select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (potencycategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''
and lab = @labSlug

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (InhalationCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('INHALED', 'NON-INHALED', '', null)
and lab = @labSlug

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (SolventCategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('SOLVENT', 'NON-SOLVENT', '', null)
and lab = @labSlug

select 'Retest is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (Retest COLLATE SQL_Latin1_General_CP1_CS_AS) not in ('RETEST', 'NON-RETEST', null)
and lab = @labSlug

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (licensecategory COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select clc.name from [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensecategory clc
								join [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''
and lab = @labSlug

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where (licensetype COLLATE SQL_Latin1_General_CP1_CS_AS) not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''
and lab = @labSlug

select 'Lab is invalid', Lab
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where lab not in ('NCTL', 'NCTLM')



-------------------------------------------------------
----- copy xAnalyteCoaFormat to AnalyteCoAFormat ------
-------------------------------------------------------


---- delete old limits
delete 
from [AZLIMSSTAGING].NCLimsStaging.dbo.AnalyteCoAFormat
where labid = @labid

--- import limits from Ximport
insert into [AZLIMSSTAGING].NCLimsStaging.dbo.AnalyteCoAFormat
(active, deleted, analyteid, CoaName, CoaOrder, BoldStyle, SuperScript, ItemTypeId, ItemCategoryId, LabId, 
TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, Inhaled, PotencyCategoryId, Solvent, Retest)

select 1, 0, an.id, xsff.CoaName, xsff.CoaOrder, xsff.CoABold, xsff.SuperScript, it.id, ic.id as itemcategory, @labid, tc.id, clt.id, clc.id,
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
end)
--select an.cas, xsff.analyte
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat xsff
left join [AZLIMSSTAGING].NCLimsStaging.dbo.analyte an on xsff.cas = an.cas
left join [AZLIMSSTAGING].NCLimsStaging.dbo.itemtype it on xsff.itemtype = it.name and it.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ItemCategory ic on xsff.ItemCategory = ic.Name and ic.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.TestCategory tc on xsff.TestCategory = tc.Name and tc.StateId  = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.PotencyCategory pc on xsff.PotencyCategory = pc.name and pc.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseType clt on xsff.licensetype = clt.name and clt.StateId = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseCategory clc on xsff.licensecategory = clc.name
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid
where xsff.cas <> 'Bogus'
and lab = @labSlug


select count(1)
from [AZXIMPORT].ximport.dbo.xAnalyteCoaFormat
where lab = @labSlug


select count(1)
from [AZLIMSSTAGING].NCLimsStaging.dbo.AnalyteCoaFormat
where labId = @labId

