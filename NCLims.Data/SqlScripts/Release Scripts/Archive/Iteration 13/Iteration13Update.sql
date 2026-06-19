---------------- Iteration 13 Update Scripts -----------------------------------

-- 416 - Heavy Metals - CSV parser -Shelved until Mich PP is completed --

------------------------ Update Instrument Type --------------------------

declare @labId int
set @labId = (select id from Lab where slug = 'NCTLM')

declare @instrumentId int
set @instrumentId = (select id from InstrumentType where MeasurementType='ICPMS' and LabId=@labId)

 update InstrumentType
	 set DataFolder='ICPMS',
	 InstrumentFileParser=0
	 where id=@instrumentId

-------------------------------------------------------------------------

go

----------------------pdate Instrument Analyte ---------------------------

declare @labId int
set @labId = (select id from Lab where slug = 'NCTLM')

update ita
	set ita.AnalyteAlias='As'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Inorganic Arsenic' and it.LabId=@labId

update ita
	set ita.AnalyteAlias='Cd'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Cadmium' and it.LabId=@labId
	 
update ita
	set ita.AnalyteAlias='Pb'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Lead' and it.LabId=@labId
	 	 
update ita
	set ita.AnalyteAlias='Hg'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Mercury' and it.LabId=@labId
 
update ita
	set ita.AnalyteAlias='Cu'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Copper' and it.LabId=@labId

update ita
	set ita.AnalyteAlias='Cr'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Total Chromium' and it.LabId=@labId

update ita
	set ita.AnalyteAlias='Ni'
	from InstrumentTypeAnalyte ita
    inner join InstrumentType it on
    ita.InstrumentTypeId=it.Id
	where ita.AnalyteAlias='Nickel' and it.LabId=@labId

-------------------------------------------------------------------------

go

----------------------- Update InstrumentFileParser ------------------------------
declare @labId int
set @labId = (select id from Lab where slug = 'NCTL')

update it
 set InstrumentFileParser = 0
--select it.Name, it.DataFolder, it.LabId, it.InstrumentFileParser, ita.AnalyteAlias, it.*
   from InstrumentTypeAnalyte ita
   join InstrumentType it on ita.InstrumentTypeId = it.Id
   where it.labId = @labId and it.MeasurementType = 'ICPMS'

----------------------------------------------------------------------------------
 go

----------------------------- Update PanelPanel ------------------------------------
/* Already deployed to Michigan DB 

declare @labId int
set @labId = (select id from Lab where slug = 'NCTLM')

insert into PanelPanel
(ParentPanelId, ChildPanelId)
values
(
(select id from Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from Panel where slug = 'HM' and labid = @labid)
),
(
(select id from Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from Panel where slug = 'CRLC1' and labid = @labid)
),
(
(select id from Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from Panel where slug = 'CRLC2' and labid = @labid)
),(
(select id from Panel where slug = 'NONEDIBLE' and labid = @labid),
(select id from Panel where slug = 'RSA' and labid = @labid)
)
-------------------------------------------------------------------------------------------------------------------------------
go
*/


----------------------- Run this on release to Staging and Production.   Change the destination tables as appropriate ---------------------
-- Ximport.xStateFileFormat is up to date as of 2/1/22   DMC

declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

---- delete old formats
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
