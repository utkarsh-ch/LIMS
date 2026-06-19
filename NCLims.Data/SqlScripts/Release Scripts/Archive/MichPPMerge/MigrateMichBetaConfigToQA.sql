
--------------------------------------------- LAB  --------------------------------------------------

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.State
(oldId, Name, Abbreviation, RegulationName, IsDefault, Active, Deleted, createdon, modifiedon)
select id, name, Abbreviation, RegulationName, IsDefault, Active, Deleted, createdon, modifiedon
from NCLimsMichLocal.dbo.State st
where st.Id = @oldStateId

select 'State', count(1) 
from NCLimsMichLocal.dbo.State st
where st.Id = @oldStateId 

select 'State', count(1)
from [AZLIMSQA].NCLimsQA.dbo.State
where oldid is not null


insert into [AZLIMSQA].NCLimsQA.dbo.Lab
(oldId, Active, Deleted, Name, LabToken, StateId, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc, ReportUnc, Slug, CcApiKey, CcSecretKey)
select l.Id, l.Active, l.Deleted, l.Name, l.LabToken, st.id, l.MarijuanaCoAUnc, l.MarijuanaCoAWatermarkUnc, l.ReportUnc, l.Slug, l.CcApiKey, l.CcSecretKey
from NCLimsMichLocal.dbo.Lab l
join NCLimsMichLocal.dbo.State oldState on l.StateId = oldState.Id
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId
where l.Id = @oldLabId


select 'Lab', count(1) 
from NCLimsMichLocal.dbo.Lab
where id = @oldLabId

select 'Lab', count(1)
from [AZLIMSQA].NCLimsQA.dbo.Lab
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.ItemType
(oldId, active, deleted, Name, StateId)
select it.id, it.active, it.deleted, it.Name, st.id
from NCLimsMichLocal.dbo.ItemType it
join NCLimsMichLocal.dbo.State oldState on it.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'ItemType', count(1) 
from NCLimsMichLocal.dbo.ItemType
where stateid = @oldStateId 

select 'ItemType', count(1)
from [AZLIMSQA].NCLimsQA.dbo.ItemType
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.ItemCategory
(oldId, active, deleted, name, description, ItemTypeId, stateid)
select oldIc.Id, oldIc.active, oldIc.deleted, oldIc.name, oldIc.description, it.id, st.id
from NCLimsMichLocal.dbo.ItemCategory oldIc
join NCLimsMichLocal.dbo.State oldState on oldIc.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId
join NCLimsMichLocal.dbo.ItemType oldItemType on oldIc.ItemTypeId = oldItemType.Id
join [AZLIMSQA].NCLimsQA.dbo.ItemType it on oldItemType.Id = it.oldId

select 'ItemCategory', count(1) 
from NCLimsMichLocal.dbo.ItemCategory ic
join NCLimsMichLocal.dbo.ItemType it on ic.ItemTypeId = it.id
where it.stateid = @oldStateId 

select 'ItemCategory', count(1)
from [AZLIMSQA].NCLimsQA.dbo.ItemCategory
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.TestCategory
(oldId, active, deleted, Name, StateId)
select tc.id, tc.active, tc.deleted, tc.Name, st.id
from NCLimsMichLocal.dbo.TestCategory tc
join NCLimsMichLocal.dbo.State oldState on tc.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'TestCategory', count(1) 
from NCLimsMichLocal.dbo.TestCategory
where stateid = @oldStateId 

select 'TestCategory', count(1)
from [AZLIMSQA].NCLimsQA.dbo.TestCategory
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PotencyCategory
(oldId, active, deleted, Name, StateId)
select oc.id, oc.active, oc.deleted, oc.Name, st.id
from NCLimsMichLocal.dbo.OtherCategory oc
join NCLimsMichLocal.dbo.State oldState on oc.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'OtherCategory', count(1) 
from NCLimsMichLocal.dbo.OtherCategory
where stateid = @oldStateId 

select 'PotencyCategory', count(1)
from [AZLIMSQA].NCLimsQA.dbo.PotencyCategory
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentType
(oldId, active, deleted, name, MeasurementType, DataFolder, instrumentloq, labid, InstrumentFileParser)
select it.id, it.active, it.deleted, it.name, it.MeasurementType, it.DataFolder, it.instrumentloq, l.id, it.InstrumentFileParser
from NCLimsMichLocal.dbo.InstrumentType it
join NCLimsMichLocal.dbo.Lab oldLab on it.labid = oldLab.Id and oldLab.Id = @oldLabId
join [AZLIMSQA].NCLimsQA.dbo.Lab l on oldLab.Id = l.oldId

select 'InstrumentType', count(1) 
from NCLimsMichLocal.dbo.InstrumentType
where labid = @oldlabid

select 'InstrumentType', count(1)
from [AZLIMSQA].NCLimsQA.dbo.InstrumentType
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.Analyte
(oldId, active, deleted, name, computed, cas, CcCompoundName)
select an.id, an.active, an.deleted, an.name, an.computed, an.cas, an.CcCompoundName
--select count(1)
from NCLimsMichLocal.dbo.Analyte an
where an.cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte)

select 'Analyte', count(1) 
from NCLimsMichLocal.dbo.Analyte

select 'Analyte', count(1)
from [AZLIMSQA].NCLimsQA.dbo.Analyte

update an
set an.oldId = oldAn.Id
from NCLimsMichLocal.dbo.Analyte oldAn
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on an.cas = oldan.cas


--alter table [AZLIMSQA].NCLimsQA.dbo.Client
--alter column clienttypeid int null


------------ Adjust Ohio Clients and Licenses and Manifests

--delete from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

declare @ohioId int
Set @ohioId = (select id from [AZLIMSQA].NCLimsQA.dbo.State where Abbreviation = 'OH')

if @ohioId is not null
Begin
	insert into [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Cultivator', 'Grower', 'MMCPC', @ohioId, 1, 0)

	insert into [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Processor', 'Processor', 'MMCPP', @ohioId, 1, 0)


	delete from [AZLIMSQA].NCLimsQA.dbo.Client where name = 'OPC (Firelands Scientific)'
	delete from [AZLIMSQA].NCLimsQA.dbo.Client where name = 'Ohio Green Grow dba Grassroots Cannabis'

	delete from [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense

	insert into [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense
	(Name, LicenseNumber, ClientLicenseTypeId, ClientId, Active, deleted)
	select cl.License, cl.License,
	Case
		When ct.Name = 'Cultivator' Then (select id from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType where name = 'Cultivator' and StateId = @ohioId) 
		When ct.Name = 'Processor' Then (select id from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType where name = 'Processor' and StateId = @ohioId) 
	End,
	cl.id, 1, 0
	from [AZLIMSQA].NCLimsQA.dbo.Client cl
	left join [AZLIMSQA].NCLimsQA.dbo.ClientType ct on cl.ClientTypeId = ct.id
	where cl.License not in (select license from [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense)
	order by cl.License

	update m
	set m.ClientStateLicenseId = csl.id
	from [AZLIMSQA].NCLimsQA.dbo.Manifest m
	join [AZLIMSQA].NCLimsQA.dbo.Client cl on m.clientlicense = cl.license
	join [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense csl on m.clientlicense = csl.licensenumber

End


------------------------------------------ End of Ohio Client and Manifest Adjustements -----------------------------------
 
 go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.Client
(oldId, active, deleted, name, ContactFirstName, ContactLastName, Address1, Address2, city, PostalCode, email, level, license, logo, CcClientId, 
dbaName, stateid, labid, createdon, modifiedon)
select cl.id, cl.active, cl.deleted, cl.name, cl.ContactFirstName, cl.ContactLastName, cl.Address1, cl.Address2, cl.city, cl.PostalCode, cl.email, cl.level, cl.license, cl.logo, cl.CcClientId, 
cl.dbaName, st.id, l.id, cl.createdon, cl.modifiedon
from NCLimsMichLocal.dbo.Client cl
join NCLimsMichLocal.dbo.Lab oldLab on cl.labid = oldLab.Id and oldLab.Id = @oldLabId
join [AZLIMSQA].NCLimsQA.dbo.Lab l on oldLab.Id = l.oldId
join NCLimsMichLocal.dbo.State oldState on cl.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'Client', count(1) 
from NCLimsMichLocal.dbo.Client
where labid = @oldlabid

select 'Client', count(1)
from [AZLIMSQA].NCLimsQA.dbo.Client
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType
(oldid, active, deleted, name, description, LicenseFormat, stateid)
select clt.id, clt.active, clt.deleted, clt.name, clt.description, clt.LicenseFormat, st.id
from NCLimsMichLocal.dbo.ClientLicenseType clt
join NCLimsMichLocal.dbo.State oldState on clt.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'ClientLicenseType', count(1) 
from NCLimsMichLocal.dbo.ClientLicenseType
where stateId = @oldstateId

select 'ClientLicenseType', count(1)
from [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense
(oldId, active, deleted, name, LicenseNumber, ClientLicenseTypeId, clientId, createdon, modifiedon)
select csl.id, csl.active, csl.deleted, csl.name, csl.LicenseNumber, clt.Id, cl.id, csl.createdon, csl.modifiedon
from NCLimsMichLocal.dbo.ClientStateLicense csl
join NCLimsMichLocal.dbo.ClientLicenseType oldClt on csl.ClientLicenseTypeId = oldClt.Id
join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on oldClt.Id = clt.oldId
join NCLimsMichLocal.dbo.Client oldClient on csl.ClientId = oldClient.Id
join [AZLIMSQA].NCLimsQA.dbo.Client cl on oldClient.Id = cl.oldId
where oldClient.StateId = @oldStateId


select 'ClientStateLicense', count(1) 
from NCLimsMichLocal.dbo.ClientStateLicense cl
join NCLimsMichLocal.dbo.ClientLicenseType clt on cl.ClientLicenseTypeId = clt.Id
where stateid = @oldStateId 

select 'ClientStateLicense', count(1)
from [AZLIMSQA].NCLimsQA.dbo.ClientStateLicense
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
(oldId, active, deleted, ReportFileFormat, ReportPercent, analyteid, itemCategoryId, itemTypeId, stateId, TestCategoryId, ClientLicenseTypeId, PotencyCategoryId, createdon, modifiedon)
select asf.id, asf.active, asf.deleted, asf.ReportFileFormat, asf.ReportPercent
, an.id
, ic.id
, it.Id
, st.Id
, tc.Id
, null
, null, asf.createdon, asf.modifiedon
from NCLimsMichLocal.dbo.AnalyteStateFileFormat asf
join NCLimsMichLocal.dbo.Analyte oldAn on asf.AnalyteId = oldAn.Id
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsMichLocal.dbo.ItemCategory oldIc on asf.ItemCategoryId = oldIc.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsMichLocal.dbo.ItemType oldIt on asf.ItemTypeId = oldIt.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsMichLocal.dbo.TestCategory oldTc on asf.TestCategoryId = oldTc.Id
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsMichLocal.dbo.State oldState on asf.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId

select 'AnalyteStateFileFormat', count(1) 
from NCLimsMichLocal.dbo.AnalyteStateFileFormat cl
where stateid = @oldStateId 

select 'AnalyteStateFileFormat', count(1)
from [AZLIMSQA].NCLimsQA.dbo.AnalyteStateFileFormat
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat
(oldId, active, deleted, CoaName, CoaOrder, BoldStyle, analyteid, itemCategoryId, itemTypeId, labid, TestCategoryId, ClientLicenseTypeId, PotencyCategoryId, createdon, modifiedon)
select acoa.id, acoa.active, acoa.deleted, acoa.CoaName, acoa.CoaOrder, acoa.BoldStyle
, an.id
, ic.id
, it.Id
, l.Id
, tc.Id
, null
, null, acoa.createdon, acoa.modifiedon
from NCLimsMichLocal.dbo.AnalyteCoAFormat acoa
join NCLimsMichLocal.dbo.Analyte oldAn on acoa.AnalyteId = oldAn.Id
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsMichLocal.dbo.ItemCategory oldIc on acoa.ItemCategoryId = oldIc.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsMichLocal.dbo.ItemType oldIt on acoa.ItemTypeId = oldIt.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsMichLocal.dbo.TestCategory oldTc on acoa.TestCategoryId = oldTc.Id
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsMichLocal.dbo.Lab oldLab on acoa.LabId = oldLab.id and oldLab.slug = 'NCTLM'
join [AZLIMSQA].NCLimsQA.dbo.Lab l on oldLab.Id = l.oldId

select 'AnalyteCoAFormat', count(1) 
from NCLimsMichLocal.dbo.AnalyteCoAFormat cl
where labid = @oldlabId 

select 'AnalyteCoAFormat', count(1)
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
(oldAnalyteId, oldInstrumentTypeId, AnalyteId, InstrumentTypeId, AnalyteAlias)
select ita.AnalyteId, ita.InstrumentTypeId, an.Id, it.Id, ita.AnalyteAlias
from NCLimsMichLocal.dbo.InstrumentTypeAnalyte ita
join NCLimsMichLocal.dbo.Analyte oldAn on ita.AnalyteId = oldAn.Id
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on oldAn.Id = an.oldId
join NCLimsMichLocal.dbo.InstrumentType oldIt on ita.InstrumentTypeId = oldIt.Id
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on oldIt.Id = it.oldId

select 'InstrumentTypeAnalyte', count(1) 
from NCLimsMichLocal.dbo.InstrumentTypeAnalyte ita
join NCLimsMichLocal.dbo.InstrumentType it on ita.InstrumentTypeId = it.Id
where it.labid = @oldlabid

select 'InstrumentTypeAnalyte', count(1)
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
where oldAnalyteId is not null
  and oldInstrumentTypeId is not null

  go

  ------------------ InstrumentTypeAnalyteLoq  ---------------------------------

  declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

delete iloq
--select *
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSQA].NCLimsQA.dbo.State s on iloq.stateid = s.id
where s.abbreviation = 'MI'

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
(oldId, Active, Deleted, AnalyteId, InstrumentTypeId, StateId, ItemCategoryId, ItemTypeId, Loq, TestCategoryId, ClientLicensetypeId, Inhaled, PotencyCategoryId, Solvent)
select ital.Id, ital.Active, ital.Deleted, ital.AnalyteId, ital.InstrumentTypeId, st.Id, ic.Id, it.Id, ital.Loq, tc.Id, null, null, null, null
--select *
from NCLimsMichLocal.dbo.InstrumentTypeAnalyteLoq ital
join NCLimsMichLocal.dbo.Analyte oldAn on ital.AnalyteId = oldAn.Id
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on oldAn.Id = an.oldId
join NCLimsMichLocal.dbo.InstrumentType oldInT on ital.InstrumentTypeId = oldInT.Id
join [AZLIMSQA].NCLimsQA.dbo.InstrumentType inT on oldInT.Id = inT.oldId
left join NCLimsMichLocal.dbo.ItemCategory oldIc on ital.ItemCategoryId = oldIc.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsMichLocal.dbo.ItemType oldIt on ital.ItemTypeId = oldIt.Id
left join [AZLIMSQA].NCLimsQA.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsMichLocal.dbo.TestCategory oldTc on ital.TestCategoryId = oldTc.Id
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsMichLocal.dbo.State oldState on ital.StateId = oldState.Id and oldState.Id = @oldStateId
join [AZLIMSQA].NCLimsQA.dbo.State st on oldState.Id = st.oldId
where st.abbreviation = 'MI'

select 'InstrumentTypeAnalyteLoq', count(1) 
from NCLimsMichLocal.dbo.InstrumentTypeAnalyteLoq cl
where stateid = @oldStateId 

select 'InstrumentTypeAnalyteLoq', count(1)
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
where oldid is not null
go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.AspNetUsers
(oldId, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, 
PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount, EmployeeId, Signature, LabId, FirstName, LastName, UserInitials)
select us.Id, us.UserName, us.NormalizedUserName, us.Email, us.NormalizedEmail, us.EmailConfirmed, us.PasswordHash, us.SecurityStamp, us.ConcurrencyStamp, 
us.PhoneNumber, us.PhoneNumberConfirmed, us.TwoFactorEnabled, us.LockoutEnabled, us.AccessFailedCount, us.EmployeeId, us.Signature, l.Id, us.FirstName, us.LastName, us.UserInitials
from NCLimsMichLocal.dbo.AspNetUsers us
join NCLimsMichLocal.dbo.Lab oldLab on us.LabId = oldLab.id and oldLab.slug = 'NCTLM'
join [AZLIMSQA].NCLimsQA.dbo.Lab l on oldLab.Id = l.oldId

select 'AspNetUsers', count(1) 
from NCLimsMichLocal.dbo.AspNetUsers cl
where labid = @oldlabId 

select 'AspNetUsers', count(1)
from [AZLIMSQA].NCLimsQA.dbo.AspNetUsers
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.Panel
(oldId, active, deleted, Name, CreatedOn, ModifiedOn, LabId, Sop, ScaleFactor, SignificantDigits, PanelType, Units, DefaultDilution, InstrumentTypeId,
DefaultExtractionVolumeMl, PanelGroupName, Slug, CcTestPackageId, CcCategoryName, MeasuredUnits, QualitativeFirst, RequiresMoistureContent, DecimalFormatType)
select p.id, 1, 0, p.Name, p.CreatedOn, p.ModifiedOn, l.Id, p.Sop, p.ScaleFactor, p.SignificantDigits, p.PanelType, p.Units, p.DefaultDilution, it.Id,
p.DefaultExtractionVolumeMl, p.PanelGroupName, p.Slug, p.CcTestPackageId, p.CcCategoryName, p.MeasuredUnits, p.QualitativeFirst, p.RequiresMoistureContent, p.DecimalFormatType
from NCLimsMichLocal.dbo.Panel p
left join NCLimsMichLocal.dbo.InstrumentType oldIt on p.InstrumentTypeId = oldIt.Id
left join [AZLIMSQA].NCLimsQA.dbo.InstrumentType it on oldIt.Id = it.oldId
join NCLimsMichLocal.dbo.Lab oldLab on p.LabId = oldLab.id and oldLab.slug = 'NCTLM'
join [AZLIMSQA].NCLimsQA.dbo.Lab l on oldLab.Id = l.oldId

select 'Panel', count(1) 
from NCLimsMichLocal.dbo.Panel 
where labid = @oldlabId 

select 'Panel', count(1)
from [AZLIMSQA].NCLimsQA.dbo.Panel
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PanelPanel
(oldParentPanelId, oldChildPanelId, ParentPanelId, ChildPanelId, CreatedOn, ModifiedOn)
select  oldChildPanel.Id, oldParentPanel.Id, parentPanel.Id, childPanel.Id, pp.createdon, pp.modifiedon
--select *
from NCLimsMichLocal.dbo.PanelPanel pp
join NCLimsMichLocal.dbo.Panel oldChildPanel on pp.ChildPanelId = oldChildPanel.Id and oldChildPanel.LabId = @oldLabId
join NCLimsMichLocal.dbo.Panel oldParentPanel on pp.ParentPanelId = oldParentPanel.Id and oldParentPanel.LabId = @oldLabId
join [AZLIMSQA].NCLimsQA.dbo.Panel parentPanel on oldParentPanel.Id = parentPanel.oldId
join [AZLIMSQA].NCLimsQA.dbo.Panel childPanel on oldChildPanel.Id = childPanel.oldId


select 'PanelPanel', count(1) 
from NCLimsMichLocal.dbo.PanelPanel pp
join NCLimsMichLocal.dbo.Panel oldChildPanel on pp.ChildPanelId = oldChildPanel.Id
where labid = @oldlabId 

select 'PanelPanel', count(1)
from [AZLIMSQA].NCLimsQA.dbo.PanelPanel
where oldParentPanelId is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'MI')

declare @oldLabId int
set @oldLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSQA].NCLimsQA.dbo.PanelAnalyte
(oldPanelId, oldAnalyteid, panelid, analyteid, Computed, CreatedOn, ModifiedOn)
select  oldPanel.Id, oldAn.Id, p.Id, an.Id, pa.computed, pa.createdon, pa.modifiedon
--select *
from NCLimsMichLocal.dbo.PanelAnalyte pa
join NCLimsMichLocal.dbo.Panel oldPanel on pa.PanelId = oldPanel.Id and oldPanel.labid = @oldLabId
join [AZLIMSQA].NCLimsQA.dbo.Panel p on oldPanel.Id = p.oldId
join NCLimsMichLocal.dbo.Analyte oldAn on pa.AnalyteId = oldAn.Id
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on oldAn.Id = an.oldId


select 'PanelAnalyte', count(1) 
from NCLimsMichLocal.dbo.PanelAnalyte pp
join NCLimsMichLocal.dbo.Panel oldChildPanel on pp.PanelId = oldChildPanel.Id
where labid = @oldlabId 

select 'PanelAnalyte', count(1)
from [AZLIMSQA].NCLimsQA.dbo.PanelAnalyte
where oldPanelId is not null



