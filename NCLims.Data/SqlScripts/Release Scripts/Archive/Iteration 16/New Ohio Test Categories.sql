---------------- Setup New Ohio TestCategories  ---------------------------


declare @stateid int
set @stateid = (select id from state where Abbreviation = 'OH')
--select * from testcategory
--begin tran

-- This insert is in the Iteration15.sql file.
--insert into testcategory (Active, deleted, name, description, stateid)
--values (1, 0, '<null>', 'Produces empty row in testcategory selector for Ohio.', @stateid)

/* -- Original test categories */
--insert into testcategory (active, deleted, name, description, stateid)
--values
--(1, 0, 'Dispensary Plant Material', null, @stateid),
--(1, 0, 'Non-Solvent Marijuana Ingredient', null, @stateid),
--(1, 0, 'Non-Solvent Product (Not Previously Tested)', null, @stateid),
--(1, 0, 'Processor Plant Material', null, @stateid),
--(1, 0, 'Solvent Based Marijuana Ingredient', null, @stateid),
--(1, 0, 'Solvent Based Product (Not Previously Tested)', null, @stateid),
--(1, 0, 'Processed Product (Previously Tested)', null, @stateid),
--(1, 0, 'Research/Development', null, @stateid)

insert into testcategory (active, deleted, name, description, stateid)
values
(1, 0, 'Dispensary Plant Material', null, @stateid),
(1, 0, 'Non-Solvent Marijuana Ingredient', null, @stateid),
(1, 0, 'Non-Solvent Product (Not Previously Tested)', null, @stateid),
(1, 0, 'Processed Product (Previously Tested)', null, @stateid),
(1, 0, 'Processor Plant Material', null, @stateid),
(1, 0, 'Solvent Based Marijuana Ingredient', null, @stateid),
(1, 0, 'Solvent Based Product (Not Previously Tested)', null, @stateid)

select * from testcategory
--commit

go


------------------------------------------------------------ Composite Panels for Ohio New TestCategories ---------------------------------------------
declare @stateid int
set @stateid = (select id from State where abbreviation = 'OH')

declare @labid int
set @labid = (select id from lab where slug = 'NCTL')

select * from Panel
--begin tran
insert into panel 
( active, deleted, name, slug, labid, scalefactor, significantdigits, paneltype, panelgroupname, qualitativefirst, requiresmoisturecontent, decimalformattype,
TestCategoryId)
values 
(1, 0, 'Dispensary Plant Material', 'DPM', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Dispensary Plant Material' and StateId = @stateid)),
(1, 0, 'Processor Plant Material', 'PPM', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Processor Plant Material' and StateId = @stateid)),
(1, 0, 'Non-Solvent Marijuana Ingredient', 'NSMI', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Non-Solvent Marijuana Ingredient' and StateId = @stateid)),
(1, 0, 'Non-Solvent Product (Not Previously Tested)', 'NSPNPT', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Non-Solvent Product (Not Previously Tested)' and StateId = @stateid)),
(1, 0, 'Processed Product (Previously Tested)', 'PPPT', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Processed Product (Previously Tested)' and StateId = @stateid)),
(1, 0, 'Solvent Based Marijuana Ingredient', 'SBMI', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Solvent Based Marijuana Ingredient' and StateId = @stateid)),
(1, 0, 'Solvent Based Product (Not Previously Tested)', 'SBPNPT', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Solvent Based Product (Not Previously Tested)' and StateId = @stateid))

select * from Panel


select * from PanelPanel
insert into panelpanel (parentpanelid, childpanelid)
values

--'Plant Material for Dispensary', 'DPM'
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids Flower')),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'MC' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),
((select id from panel where slug = 'DPM' and labid = @labid),(select id from panel where slug = 'WA' and labid = @labid)),

--'Plant Material for Processor', 'PPM' 
((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids Flower')),
((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'MC' and labid = @labid)),
--((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
--((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
--((select id from panel where slug = 'PPM' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),

--'Non-Solvent Marijuana Ingredient', 'NSMI'
((select id from panel where slug = 'NSMI' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'NSMI' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
((select id from panel where slug = 'NSMI' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
--((select id from panel where slug = 'NSMI' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'NSMI' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),

--'Non-Solvent Product (Not Previously Tested)', 'NSPNPT'
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'NSPNPT' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),

--'Processed Product (Previously Tested)', 'PPPT'
((select id from panel where slug = 'PPPT' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'PPPT' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'PPPT' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),

--'Solvent Based Marijuana Ingredient', 'SBMI'
((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
--((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),
((select id from panel where slug = 'SBMI' and labid = @labid),(select id from panel where slug = 'RSA' and labid = @labid)),

--'Solvent Based Product (Not Previously Tested)', 'SBPNPT'
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'PEST' and labid = @labid)),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'MYCO' and labid = @labid)),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'HM' and labid = @labid)),
((select id from panel where slug = 'SBPNPT' and labid = @labid),(select id from panel where slug = 'RSA' and labid = @labid))

select * from PanelPanel

--commit
go

------------------------------------- Rename CAS for Total Aflatoxin -----------------------------



update analyte
set cas = 'TOTAFLA'
where cas = '1402-68-2'

------------------------------------- State File Formats for Ohio ---------------------------

-------------------------------------------------------
------------ validation xStateFileFormat --------------
-------------------------------------------------------

-- NOTE:   Do this for MI and OH  - Two places 

declare @stateAbbrev nvarchar(50)
set @stateAbbrev = 'MI'

declare @stateid int
set @stateid = (select id from [AZLIMSSTAGING].NCLimsStaging.dbo.state where Abbreviation = @stateAbbrev)

select 'analyte is not in target', cas, analyte
from [AZXIMPORT].ximport.dbo.xstatefileformat
where cas not in (select cas from [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte )
and trim(analyte) is not null
and analyte <> ''
and state = @stateAbbrev

select 'itemtype is not in target', cas, itemtype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where itemtype not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.ItemType where stateid = @stateid)
and trim(itemtype) is not null
and itemtype <> ''
and state = @stateAbbrev

select 'itemcategory is not in target', cas, itemcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where itemcategory not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.itemcategory where stateid = @stateid)
and trim(itemcategory) is not null
and itemcategory <> ''
and state = @stateAbbrev


select 'testcategory is not in target', cas, testcategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where testcategory not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.testcategory where stateid = @stateid)
and trim(testcategory) is not null
and testcategory <> ''
and state = @stateAbbrev


select 'potencycategory is not in target', cas, potencycategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where potencycategory not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.potencycategory where stateid = @stateid)
and trim(potencycategory) is not null
and potencycategory <> ''
and state = @stateAbbrev

select 'InhalationCategory is not in target', cas, InhalationCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where InhalationCategory not in ('INHALED', 'NON-INHALED', '', null)
and state = @stateAbbrev

select 'SolventCategory is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where SolventCategory not in ('SOLVENT', 'NON-SOLVENT', '', null)
and state = @stateAbbrev

select 'Retest is not in target', cas, SolventCategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where Retest not in ('RETEST', 'NON-RETEST', null)
and state = @stateAbbrev

select 'licensecategory is not in target', cas, licensecategory
from [AZXIMPORT].ximport.dbo.xstatefileformat
where licensecategory not in (select clc.name from [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensecategory clc
								join [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensetype clt on clt.clientlicensecategoryid = clc.id
										and clt.stateid = @stateid)
and trim(licensecategory) is not null
and licensecategory <> ''
and state = @stateAbbrev

select 'licensetype is not in target', cas, licensetype
from [AZXIMPORT].ximport.dbo.xstatefileformat
where licensetype not in (select name from [AZLIMSSTAGING].NCLimsStaging.dbo.clientlicensetype where stateid = @stateid)
and trim(licensetype) is not null
and licensetype <> ''
and state = @stateAbbrev

go


-------------------------------------------------------
-- copy xStateFileFormat to AnalyteStateFileFormat ----
-------------------------------------------------------

declare @stateAbbrev nvarchar(50)
set @stateAbbrev = 'MI'

declare @stateid int
set @stateid = (select id from [AZLIMSSTAGING].NCLimsStaging.dbo.state where Abbreviation = @stateAbbrev)

---- delete old limits
delete 
from [AZLIMSSTAGING].NCLimsStaging.dbo.analytestatefileformat 
where stateid = @stateid

--- import limits from Ximport
insert into [AZLIMSSTAGING].NCLimsStaging.dbo.analytestatefileformat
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
left join [AZLIMSSTAGING].NCLimsStaging.dbo.analyte an on xsff.cas = an.cas
left join [AZLIMSSTAGING].NCLimsStaging.dbo.itemtype it on xsff.itemtype = it.name and it.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ItemCategory ic on xsff.ItemCategory = ic.Name and ic.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.TestCategory tc on xsff.TestCategory = tc.Name and tc.StateId  = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.PotencyCategory pc on xsff.PotencyCategory = pc.name and pc.stateid = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseType clt on xsff.licensetype = clt.name and clt.StateId = @stateid
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseCategory clc on xsff.licensecategory = clc.name
left join [AZLIMSSTAGING].NCLimsStaging.dbo.ClientLicenseType clt_clc on clt.ClientLicenseCategoryId = clt_clc.id and clt_clc.StateId = @stateid
where xsff.cas <> 'Bogus'
and xsff.state = @stateAbbrev


select count(1)
from [AZXIMPORT].ximport.dbo.xstatefileformat
where state = @stateAbbrev


select count(1)
from [AZLIMSSTAGING].NCLimsStaging.dbo.AnalyteStateFileFormat
where stateid = @stateid


--commit
go
-----------------------------------------------------------------------------------------------------------------------
