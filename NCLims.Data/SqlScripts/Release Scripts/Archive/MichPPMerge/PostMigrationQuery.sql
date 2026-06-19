----/*
---- * Run this script after a Migration from Mich Beta to the target DB
----*/


----------------------------------------------- PotencyCategory -----------------------------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PotencyCategory
(active, deleted, name, description, stateid)
values
(1, 0, 'Gummies/Baked Goods', '', @stateid),
(1, 0, 'Capsules/Tinctures', '', @stateid),
(1, 0, 'Suppositories/Tampons', '', @stateid),
(1, 0, 'Transdermal Patches', '', @stateid),
(1, 0, 'Topicals', '', @stateid),
(1, 0, 'Product Not Listed', '', @stateid),
(1, 0, 'None', '', @stateid)

go


go
---------------------------------------------------------------------------------------------------------------------------------



------------------------------------------------- TestCategory ------------------------------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.TestCategory
(active, deleted, name, stateid)
values
(1, 0, 'Infused Beverages', @stateid),
(1, 0, 'Infused Edible', @stateid),
(1, 0, 'Infused Non-Edible', @stateid),
(1, 0, 'Inhalable Compound Concentrate', @stateid),
(1, 0, 'Inhalable Compound Concentrate (each)', @stateid),
(1, 0, 'Inhalable Concentrate', @stateid),
(1, 0, 'Non-Solvent Concentrate', @stateid),
(1, 0, 'Vape Concentrate', @stateid)

go
---------------------------------------------------------------------------------------------------------------------------------


--------------------------------------------------- Analytes --------------------------------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.Analyte
(active, deleted, name, computed, labid, stateid, Cas)
select 1, 0, 'delta9-THC_', 0, @labid, @stateid,
 (select ConCat((select Cas from [AZLIMSQA].NCLimsQA.dbo.Analyte where Name = 'delta9-THC'),'_'))

 -- remove homogeneity added from Mich-Beta
 delete 
 from [AZLIMSQA].NCLimsQA.dbo.Analyte
 where Id = (select id from [AZLIMSQA].NCLimsQA.dbo.Analyte where Cas = 'HOMOG')

go
---------------------------------------------------------------------------------------------------------------------------------



--------------------------------------  Panels ------------------------------------------------

declare @stateId int
set @stateId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.Panel
set TestCategoryId = (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Raw Plant Material')
  where slug = 'RPM'

insert into [AZLIMSQA].NCLimsQA.dbo.Panel
(active, deleted, name, slug, labid, paneltype, ScaleFactor, SignificantDigits, PanelGroupName, QualitativeFirst, DecimalFormatType, LimitUnits, TestCategoryId, PlantSop, NonPlantSop)
values
--Panels
(1, 0, 'Vitamin E Acetate', 'VEA',  @labid, 13, 1, 2, 'Vitamin E Acetate', 1, 2, null, null, 'SOP-514', 'SOP-514'),
(1, 0, 'Homogeneity', 'HOM',  @labid, 14, 1, 2, 'Homogeneity', 0, 2, '%', null, 'SOP-520', 'SOP-520'),

-- Composite Panels
(1, 0, 'Infused Beverages', 'BEV',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Infused Beverages'), '', ''),
(1, 0, 'Infused Edible', 'EDIBLE',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Infused Edible'), '', ''),
(1, 0, 'Infused Non-Edible', 'NONEDIBLE',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Infused Non-Edible'), '', ''),
(1, 0, 'Inhalable Compound Concentrate', 'COMBO',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Inhalable Compound Concentrate'), '', ''),
(1, 0, 'Inhalable Compound Concentrate (each)', 'COMBOEACH ',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Inhalable Compound Concentrate (each)'), '', ''),
(1, 0, 'Inhalable Concentrate', 'CONC',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Inhalable Concentrate'), '', ''),
(1, 0, 'Non-Solvent Concentrate', 'NSC',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Non-Solvent Concentrate'), '', ''),
(1, 0, 'Vape Concentrate', 'VAPE',  @labid, 0, 0, 0, '', 0, 2, null, (select id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Vape Concentrate'), '', '')

insert into [AZLIMSQA].NCLimsQA.dbo.PanelPanel
(parentpanelid, childpanelid)
values

-- BEV => Infused Beverages (8)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'BEV' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'TERPS' and labid = @labid)
),

-- EDIBLE => Infused Edible (8)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'EDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'WA' and labid = @labid)
),

-- NONEDIBLE => Infused Non-Edible (2)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),


-- COMBO => Inhalable Compound Concentrate (8)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBO' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'WA' and labid = @labid)
),

-- COMBOEACH => Inhalable Compound Concentrate (8)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'COMBOEACH' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'WA' and labid = @labid)
),


-- CONC => Inhalable Concentrate (5)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CONC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CONC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CONC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CONC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CONC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),

-- NSC => Non-Solvent Concentrate (6)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NSC' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'MICRO' and labid = @labid)
),

-- VAPE => Vape Concentratev (6)
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'CRLC2' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'HM' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'RSA' and labid = @labid)
),
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VAPE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'VEA' and labid = @labid)
)


go

-------------------------------------------------------------------------------------------------------------------------------



--------------------------------------------- Panel Analytes ----------------------------------------------------------------

declare @stateId int
set @stateId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PanelAnalyte
(panelid, analyteid)
values
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where name = 'Vitamin E Acetate' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Analyte where name = 'Vitamin E Acetate')
)

insert into [AZLIMSQA].NCLimsQA.dbo.PanelAnalyte
(panelid, analyteid)
values
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where name = 'Homogeneity' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Analyte where name = 'delta9-THC_')
)

go
--------------------------------------------------------------------------------------------------------------------------

---------------------------------------- ClientLicenseCategory -----------------------------------------------

declare @stateId int
set @stateId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

delete from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory

insert into [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory
(active, deleted, name)
values
(1, 0, 'Medical'),
(1, 0, 'Adult')

update [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType
set clientlicenseCategoryId = (select id from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory where name = 'Medical')
where name in ('Cultivator', 'Processor', 'Medical Grower', 'Medical Processor', 'Caregiver', 'Medical SCF', 'Microbusiness')

update [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType
set clientlicenseCategoryId = (select id from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory where name = 'Adult')
where name in ('Adult Use Grower', 'Adult Use Processor', 'Adult Use SCF')

go

---------------------------------------------------  Analyte Limits  --------------------------------------------------------

-- This uses XImport in Azure for the source and a linked server as a target

-- Erroneous cas in analyte table.   CAS must have a single digit in the last field.

update [AZLIMSQA].NCLimsQA.dbo.analyte
set cas = '75-05-8'
where cas = '75-05-08'
or cas = '75-5-8'

update [AZXIMPORT].XImport.dbo.xAnalyteLimit
set LicenseCategory = 'Adult'
where LicenseCategory = 'ADULT'

update [AZXIMPORT].XImport.dbo.xAnalyteLimit
set LicenseCategory = 'Medical'
where LicenseCategory = 'MEDICAL'

declare @stateId int
set @stateId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

select 'Invalid Analyte in XAnalyteLimt', xal.cas, xal.analyte
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte)
and xal.cas is not null
and xal.cas <> ''


select 'Invalid Test Category in XAnalyteLimt', xal.Analyte, xal.TestCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.TestCategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.TestCategory where StateId = @stateid)
and xal.TestCategory is not null
and xal.TestCategory <> ''

select 'Invalid Item Category in XAnalyteLimt', xal.Analyte, xal.ItemCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.ItemCategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where StateId = @stateid)
and xal.ItemCategory is not null
and xal.ItemCategory <> ''

select 'Invalid Item Type in XAnalyteLimt', xal.Analyte, xal.ItemType
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.ItemType not in (select name from [AZLIMSQA].NCLimsQA.dbo.ItemType where StateId = @stateid)
and xal.ItemType is not null
and xal.ItemType <> ''

select 'Invalid License Category in XAnalyteLimt', xal.Analyte, xal.LicenseCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.LicenseCategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory)
and xal.LicenseCategory is not null
and xal.LicenseCategory <> ''

select 'Invalid License Type in XAnalyteLimt', xal.Analyte, xal.LicenseType
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xal
where xal.LicenseType not in (select name from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType  where StateId = @stateid)
and xal.LicenseType is not null
and xal.LicenseType <> ''

select 'Invalid Potency Category in XAnalyteLimt', xpc.Analyte, xpc.PotencyCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xpc
where xpc.PotencyCategory not in (select name from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where StateId = @stateid)
and xpc.PotencyCategory is not null
and xpc.PotencyCategory <> ''

select 'Invalid Inhaled in XAnalyteLimit', xpc.Analyte, xpc.InhalationCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xpc
where xpc.InhalationCategory not in ('INHALED', 'NOT-INHALED', '', null)

select 'Invalid Solvent in XAnalyteLimit', xpc.Analyte, xpc.SolventCategory
from [AZXIMPORT].XImport.dbo.xAnalyteLimit xpc
where xpc.SolventCategory not in ('SOLVENT', 'NON-SOLVENT', '', null)

go

-------------------------------------------------------------------------------------------------------------------------------


----------------------------------------- Analyte State File Format -----------------------------------------------------------

declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
(Active, Deleted, ReportPercent, Inhaled, Solvent, StateId, 
AnalyteId, ReportFileFormat, ItemTypeId, ItemCategoryId, TestCategoryId, PotencyCategoryId)
values
--Infused-Edible
(
    --Homogeneity - Infused-Edible - Additional Tests
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) Additional,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused-Edible' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
(
    --Homogeneity - Infused-Edible - Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) R&D Testing,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused-Edible' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
-- Infused Non-Edible Liquid
(
    --Homogeneity - Infused Non-Edible Liquid - Not Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) Infused Non-Edible,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Non-Edible Liquid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'null' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
(
    --Homogeneity - Infused Non-Edible Liquid - Research/Development -- What should be the Template?
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) R&D Testing,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Non-Edible Liquid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
-- Infused Liquid
(
    --Homogeneity - Infused Liquid - Not Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) Infused Beverages,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Liquid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'null' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
(
    --Homogeneity - Infused Liquid - Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) R&D Testing (Infused Beverages),[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Liquid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
-- Infused Liquid (each)
(
    --Homogeneity - Infused Liquid (each) - Not Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) Infused Beverages,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Liquid (each)' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'null' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
(
    --Homogeneity - Infused Liquid (each) - Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) R&D Testing (Infused Beverages),[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Liquid (each)' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
-- Infused Non-Edible Solid
(
    --Homogeneity - Infused Non-Edible Solid - Not Research/Development
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) Infused Non-Edible,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Non-Edible Solid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'null' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
),
(
    --Homogeneity - Infused Non-Edible Solid - Research/Development -- What should be the Template?
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '1972-08-3_'),  -- delta9-THC_
    '[!date!],[!metrcid!],Homogeneity (%) R&D Testing,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Infused Non-Edible Solid' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId)
)

go

declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

delete asf
from [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat asf
join [AZLIMSQA].NCLimsQA.dbo.analyte an on asf.AnalyteId = an.id
where an.cas = '58-95-7'
and asf.stateid = @stateid



insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
(Active, Deleted, ReportPercent, Inhaled, Solvent, StateId, 
AnalyteId, ReportFileFormat, ItemTypeId, ItemCategoryId, TestCategoryId, PotencyCategoryId, Inhaled)
values
(
    -- Vitamin E Acetate (ppm) Additional
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) Additional,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Concentrate' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	0
),
(
    -- Vitamin E Acetate (ppm) Additional
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) Additional,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Concentrate (Each)' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	0
),


(
    -- Vitamin E Acetate (ppm) Inhalable Concentrate
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) Inhalable Concentrate,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Concentrate' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	1
),
(
    -- Vitamin E Acetate (ppm) Inhalable Concentrate
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) Inhalable Concentrate,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Concentrate (Each)' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	1
),


(
    -- Vitamin E Acetate (ppm) R&D Testing
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) R&D Testing,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Vape Cart' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Research/Development' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	null
),
(
    -- Vitamin E Acetate (ppm) Vape Concentrate
    1, 0, 0, null, null, @stateId,
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    '[!date!],[!metrcid!],Vitamin E Acetate (ppm) Vape Concentrate,[!value!],[!passfail!],[!notes!]',
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemType where Name = 'Non-Plant' and  StateId = @stateId),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.ItemCategory where Name = 'Vape Cart' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.TestCategory where Name = 'Additional Tests' and  StateId = @stateId),
    (Select Id from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory where Name = 'null' and  StateId = @stateId),
	null
)

go
-------------------------------------------------------------------------------------------------------------------------------



----------------------------------------- Analyte CoA Format -----------------------------------------------------------

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

 insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat
 (Active, Deleted, AnalyteId, CoaName, CoaOrder, BoldStyle, LabId, CreatedOn, ModifiedOn)
 values 
 (1, 0, (select id from [AZLIMSQA].NCLimsQA.dbo.Analyte where Cas = '1972-08-3_'), 'delta-9-Tetrahydrocannabinol (delta-9-THC)', 0, 0, @labId, GETUTCDATE(), GETUTCDATE()) -- delta9-THC_

go

-------------------------------------------------------------------------------------------------------------------------------


---------------------------------------------- Instrument Type ----------------------------------------------------------------

declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentType
(Active, Deleted, Name, MeasurementType, DataFolder, LabId,InstrumentFileParser)
values
(
    1, 0, 'Shimadzu HPLCHOMOG', 'HOMOG', 'ShimHplcHomog',  @labId, 0
)
go



-------------------------------------------------------------------------------------------------------------------------------



--------------------------------------------- Instrument Analyte --------------------------------------------------------------

declare @stateId int
set @stateId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
(AnalyteId, InstrumentTypeId, AnalyteAlias)
values
(
    (select a.Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7'),  -- Vitamin E Acetate
    (select it.Id from [AZLIMSQA].NCLimsQA.dbo.InstrumentType it where it.MeasurementType = 'LCMS' and it.LabId =  @labId),
    (select a.Name from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Cas = '58-95-7')  -- Vitamin E Acetate 
)

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
(AnalyteId, InstrumentTypeId, AnalyteAlias)
values
(
    (select Id from [AZLIMSQA].NCLimsQA.dbo.Analyte a where a.Name = 'delta9-THC_'),
    (select Id from [AZLIMSQA].NCLimsQA.dbo.InstrumentType it where it.Name = 'Shimadzu HPLCHOMOG'),    
    'd9-THC'
)
go
----------------------------------------------------------------------------------------------------------------


---------------------------------------- Update Panel for Instrument Type ------------------------------------------------------
declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.Panel
set 
    InstrumentTypeId = (select Id from [AZLIMSQA].NCLimsQA.dbo.InstrumentType it where it.Name = 'Shimadzu HPLCHOMOG' and it.LabId =  @labId),
    MeasuredUnits = 'mg/g',
    Units = 'mg/g'
	where slug = 'HOM'
and labid = @labid

go

--------------------------------------- Update Panel for New Residual Solvent Calculations ------------------------------------------

declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.Panel
  set scalefactor = 1
  where name = 'Residual Solvents'
  and labid = @labid

  go
  ---------------------------------------  Update to Vitamin E -----------------------------------------------

declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

-- Change the instrument type for the VEA panel.
update [AZLIMSQA].NCLimsQA.dbo.Panel 
set instrumenttypeid = (select id from [AZLIMSQA].NCLimsQA.dbo.InstrumentType where name = 'Shimadzu LCMS'),
significantdigits = 3,
units = 'ppm'
where slug = 'VEA'

-- Move the VEA instrumenttype analyte over to the new instrument type.
update ita
set instrumenttypeid = (select id 
				  from [AZLIMSQA].NCLimsQA.dbo.InstrumentType
				  where name = 'Shimadzu LCMS')
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte ita
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on ita.analyteid = an.id
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on ita.InstrumentTypeId = it.id
where an.cas = '58-95-7'
and it.labid = @labid

go

-- Test to see if the queries succeeded
declare @stateId int
set @stateId = (select Id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labId int
set @labId = (select Id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

select it.name as instrumenttype, * 
from [AZLIMSQA].NCLimsQA.dbo.panel p 
left join [AZLIMSQA].NCLimsQA.dbo.instrumenttype it on p.InstrumentTypeId = it.id
where p.slug = 'VEA'

select an.cas, an.name, it.name, *
from [AZLIMSQA].NCLimsQA.dbo.instrumenttypeanalyte ita
join [AZLIMSQA].NCLimsQA.dbo.analyte an on ita.analyteid = an.id
join [AZLIMSQA].NCLimsQA.dbo.instrumenttype it on ita.InstrumentTypeId = it.id
where an.cas = '58-95-7'
and it.labid = @labid

go

-------------- Break up co-eluted  2-methylpentane and 2,3-dimethylbutaneanalyte into separate analytes. --------------------------

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

---- Add analyte 2,3-dimethylbutane and 2-methylpentane

insert into [AZLIMSQA].NCLimsQA.dbo.Analyte
(active, deleted, name, computed, cas)
values
(1, 0, '2,3-dimethylbutane', 0, '79-29-8'),
(1, 0, '2-methylpentane', 0, '107-83-5')

go

----------------- Insert PanelAnalytes -------------------
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

insert into [AZLIMSQA].NCLimsQA.dbo.panelanalyte
(panelid, analyteid)
values
(
(select id from [AZLIMSQA].NCLimsQA.dbo.panel where slug = 'RSA' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '79-29-8') -- 2,3-dimethylbutane
),

(
(select id from [AZLIMSQA].NCLimsQA.dbo.panel where slug = 'RSA' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '107-83-5') -- 2-methylpentane
)

delete pa
from [AZLIMSQA].NCLimsQA.dbo.panelanalyte pa
join [AZLIMSQA].NCLimsQA.dbo.panel p on pa.panelid = p.id
join [AZLIMSQA].NCLimsQA.dbo.analyte an on pa.analyteid = an.id
where p.labid = @labid
and an.cas = '79-29-8 +107-83-5'


go

-- Add InstrumentTypeAnalytes

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
(analyteid, analytealias, instrumenttypeid)
values
	((select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '79-29-8'), -- 2,3-dimethylbutane
	'2,3-dimethylbutane',
	(select ita.InstrumentTypeId 
	   from [AZLIMSQA].NCLimsQA.dbo.instrumenttypeanalyte ita 
	   join [AZLIMSQA].NCLimsQA.dbo.analyte an on ita.AnalyteId = an.id
	   join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on ita.InstrumentTypeId = it.id
	   where it.labid = @labid
	   and an.cas = '79-29-8 +107-83-5')), -- 2-methypentane + 2,3-dimethylbutane

    ((select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '107-83-5'), -- 2-methylpentane
	'2-methylpentane',
	(select ita.InstrumentTypeId 
	   from [AZLIMSQA].NCLimsQA.dbo.instrumenttypeanalyte ita 
	   join [AZLIMSQA].NCLimsQA.dbo.analyte an on ita.AnalyteId = an.id
	   join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on ita.InstrumentTypeId = it.id
	   where it.labid = @labid
	   and an.cas = '79-29-8 +107-83-5')) -- 2-methypentane + 2,3-dimethylbutane))

go

------ Add InstrumentTypeAnalyteLoqs -----------------------

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
(active, deleted, analyteid, loq, instrumenttypeid, stateid, itemcategoryid, itemtypeid, TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, inhaled, solvent)
select 1, 0, 
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '79-29-8'), -- 2,3-dimethylbutane
iloq.loq, iloq.InstrumentTypeId, iloq.stateid, iloq.ItemCategoryId, iloq.ItemTypeId, iloq.TestCategoryId, iloq.ClientLicenseTypeId, iloq.ClientLicenseCategoryId, iloq.inhaled, iloq.Solvent
from [AZLIMSQA].NCLimsQA.dbo.instrumenttypeanalyteloq iloq
join [AZLIMSQA].NCLimsQA.dbo.analyte an on iloq.AnalyteId = an.id
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on iloq.InstrumentTypeId = it.id
where it.labid = @labid
and an.cas = '79-29-8 +107-83-5'  -- 2-methypentane + 2,3-dimethylbutane

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
(active, deleted, analyteid, loq, instrumenttypeid, 
stateid, itemcategoryid, itemtypeid, TestCategoryId, ClientLicenseTypeId, ClientLicenseCategoryId, inhaled, solvent)
select 1, 0, 
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '107-83-5'), -- 2-methypentane
iloq.loq, iloq.InstrumentTypeId, 
iloq.stateid, iloq.ItemCategoryId, iloq.ItemTypeId, iloq.TestCategoryId, iloq.ClientLicenseTypeId, iloq.ClientLicenseCategoryId, iloq.inhaled, iloq.Solvent
from [AZLIMSQA].NCLimsQA.dbo.instrumenttypeanalyteloq iloq
join [AZLIMSQA].NCLimsQA.dbo.analyte an on iloq.AnalyteId = an.id
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on iloq.InstrumentTypeId = it.id
where it.labid = @labid
and an.cas = '79-29-8 +107-83-5'  -- 2-methypentane + 2,3-dimethylbutane

go

------------------------------------  Insert the new AnalyteCoaFormats ----------------------------

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat
(active, deleted, analyteid, coaname, coaorder, boldstyle, labid)
values
(1, 0, 
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '107-83-5'), -- 2-methypentane
'2-methylepentane',
0,
0,
@labid),

(1, 0, 
(select id from [AZLIMSQA].NCLimsQA.dbo.analyte where cas = '79-29-8'), -- 2,3-dimethylbutane
'2,3-dimethylbutane',
0,
0,
@labid)

go

------------------------------- Update SOP in Residual Solvents  -----------------------------------
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

update [AZLIMSQA].NCLimsQA.dbo.panel
set plantSop = 'NCTLM-505', nonPlantSop = 'NCTLM-505'
where slug = 'RSA'
and labid = @labid

go

--------------------------------- Set LC1 and LC2 to be qualitative first panels ---------------------------------------

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.state where Abbreviation = 'MI')

update [AZLIMSQA].NCLimsQA.dbo.panel
set QualitativeFirst = 1
where slug in ('CRLC1', 'CRLC2')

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

go

------------------------------------- Fix Sample Quantities and Weights --------------------------------------------

update [AZLIMSQA].NCLimsQA.dbo.sample
set ShippedQty = ShippedWeightG,
ReceivedQty = ShippedWeightG
where shippedQty is null
 go

--------------------- Add Foreign Matter Panel to NONEDIBLE Composite Panel ----------------------

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PanelPanel
(ParentPanelId, ChildPanelId)
values
(
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from [AZLIMSQA].NCLimsQA.dbo.Panel where slug = 'FM' and labid = @labid)
)

go

-------------------------- Panel - Plant and Non Plant SOPs  --------------------------------------------------

update [AZLIMSQA].NCLimsQA.dbo.panel
set NonPlantSop = PlantSop

update [AZLIMSQA].NCLimsQA.dbo.panel
set NonPlantSop = 'NCTLM SOP-501/510/511/512'
where NonPlantSop = 'NCTLM SOP-501/510/511/516'

go

-------------------------- Panel - Foreign Matter SignificatDigit  --------------------------------------------
declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

update  [AZLIMSQA].NCLimsQA.dbo.panel
set SignificantDigits = 0
where Slug = 'FM' and LabId = @labId

go

---------------------------------- Panel - CcCategoryName  ----------------------------------------------------
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.panel
set CcCategoryName = 'Pesticides'
where Slug in ('CRGC', 'CRLC', 'CRLC1', 'CRLC2') and labid = @labId

update [AZLIMSQA].NCLimsQA.dbo.panel
set CcCategoryName = 'Homogeneity'
where Slug = 'HOM' and labid = @labId

update [AZLIMSQA].NCLimsQA.dbo.panel
set CcCategoryName = 'Solvents'
where Slug = 'VEA' and labid = @labId

go

-------------------------------- Analyte - CcCompoundName --------------------------------------------------=-
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '2_2_dimethyl_butane' where Cas = '75-83-2'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '2_3_dimethyl_butane' where Cas = '79-29-8'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '2_methylbutane' where Cas = '78-78-4'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '2_methylpentane' where Cas = '107-83-5'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '3_methylpentane' where Cas = '96-14-0'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'acequinocyl' where Cas = '57960-19-7'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'aspergillus' where Cas = 'ASPER'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'chlorfenapyr' where Cas = '122453-73-0'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'chloroform' where Cas = '67-66-3'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'copper' where Cas = '7440-50-8'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'homogeneity' where Cas = '1972-08-3_'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'ethylene_oxide' where Cas = '75-21-8'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'hexythiazox' where Cas = '78587-05-0'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'methanol' where Cas = '67-56-1'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'methomyl' where Cas = '16752-77-5'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'methyl_parathion' where Cas = '298-00-2'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'methylene_chloride' where Cas = '75-09-2'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'mgk_264' where Cas = '113-48-4'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'neopentane' where Cas = '463-82-1'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'trans_nerolidol' where Cas = '40716-66-3'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'nickel' where Cas = '7440-02-0'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'propiconazole_1' where Cas = '60207-90-1a'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'propiconazole_2' where Cas = '60207-90-1b'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'pyrethrins' where Cas = '8003-34-7'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '' where Cas = 'SASM'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'chromium' where Cas = '7440-47-3'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'other' where Cas = 'TFMI'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '' where Cas = 'INOGMT'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = '' where Cas = 'TOGMT'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'trans_permethrin' where Cas = '51877-74-8'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'trichloroethene' where Cas = '79-01-6'
update [AZLIMSQA].NCLimsQA.dbo.Analyte set CcCompoundName = 'vitamin_e_acetate' where Cas = '58-95-7'

go

----------------------------------------- Set AllowPartialAnalytesFlag on Heavy Metals   ---------------------------------
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.Panel
set AllowPartialAnalytes = 1
where slug = 'HM'
and labid = @labid

go 

------------------------------------------ Set MeasurementType on InstrumentType Table   ---------------------------------
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

update [AZLIMSQA].NCLimsQA.dbo.InstrumentType set measurementtype = 'Water Activity Meter' where name = 'AquaLab 4TE' and labid = @labid
update [AZLIMSQA].NCLimsQA.dbo.InstrumentType set measurementtype = 'HPLC' where name = 'Shimadzu HPLCHOMOG' and labid = @labid

go