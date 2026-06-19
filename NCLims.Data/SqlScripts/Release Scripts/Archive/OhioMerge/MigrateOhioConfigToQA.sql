use NCLimsQALocal

--------------------- Drop all oldIs  ---------------------

EXEC sp_MSforeachtable '
if exists (select * from sys.columns 
               where object_id = object_id(''?'')
               and name = ''oldId'') 
begin
    ALTER TABLE ? DROP COLUMN oldId;
end';

alter table NCLimsMichLocal.dbo.instrumenttypeanalyte
drop column oldInstrumentTypeId,
oldAnalyteId

alter table NCLimsMichLocal.dbo.panelpanel
drop column oldParentPanelId,
oldChildPanelId

alter table NCLimsMichLocal.dbo.panelanalyte
drop column oldPanelId,
oldAnalyteId

--------------------------------- Add oldIds ---------------------------------------------

EXEC sp_MSforeachtable '
if not exists (select * from sys.columns 
               where object_id = object_id(''?'')
               and name = ''oldId'') 
begin
    ALTER TABLE ? ADD oldId int;
end';

alter table NCLimsMichLocal.dbo.instrumenttypeanalyte
add oldInstrumentTypeId int null,
oldAnalyteId int null

alter table NCLimsMichLocal.dbo.panelpanel
add oldParentPanelId int null,
oldChildPanelId int null

alter table NCLimsMichLocal.dbo.panelanalyte
add oldPanelId int null,
oldAnalyteId int null

go

---------------------------- End Add OldIds ---------------------------------------


declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
set @newStateId = (select id from NCLimsMichLocal.dbo.State where abbreviation = 'OH')

update NCLimsMichLocal.dbo.State
set oldId = @oldStateId
where Id = @newStateId


update NCLimsMichLocal.dbo.Lab
set oldId = @oldLabId
where Id = @newLabId

truncate table NCLimsMichLocal.dbo.systemlog
truncate table NCLimsMichLocal.dbo.FieldAuditLog
delete from NCLimsMichLocal.dbo.LabCounter
where labid = @newLabId

delete lbsp
from NCLimsMichLocal.dbo.labbatchsamplepanel lbsp
join NCLimsMichLocal.dbo.labbatch lb on lbsp.labbatchId = lb.id
where lb.LabId = @newLabId

delete from NCLimsMichLocal.dbo.labbatch
where labId = @newLabId

delete rh
from NCLimsMichLocal.dbo.reporthistory rh
join NCLimsMichLocal.dbo.reportFile rf on rh.reportfileId = rf.Id
join NCLimsMichLocal.dbo.sample s on rf.sampleId = s.id
where s.labid = @newLabId

delete rr
from NCLimsMichLocal.dbo.replicateresult rr
join NCLimsMichLocal.dbo.instrumenttype it on rr.instrumenttypeid = it.id
where it.labid = @newLabId

delete fs
from NCLimsMichLocal.dbo.FileStorage fs
join NCLimsMichLocal.dbo.ReportFile rf on fs.ReportFileId = rf.Id
join NCLimsMichLocal.dbo.Sample s on rf.SampleId = s.Id
where s.LabId = @newLabId

delete fs
from NCLimsMichLocal.dbo.FileStorage fs
join NCLimsMichLocal.dbo.RawDataFile rf on fs.RawDataFileId = rf.Id
join NCLimsMichLocal.dbo.Sample s on rf.SampleId = s.Id
where s.LabId = @newLabId

delete fs
from NCLimsMichLocal.dbo.FileStorage fs
join NCLimsMichLocal.dbo.Client cl on fs.ClientId = cl.Id
where cl.LabId = @newLabId

delete fs
from NCLimsMichLocal.dbo.FileStorage fs
join NCLimsMichLocal.dbo.Sample s on fs.SampleId = s.Id
where s.LabId = @newLabId


delete rf
from NCLimsMichLocal.dbo.reportfile rf
join NCLimsMichLocal.dbo.sample s on rf.sampleId = s.id
where s.labid = @newLabId

delete rr
from NCLimsMichLocal.dbo.rawresult rr
join NCLimsMichLocal.dbo.sample s on rr.sampleId = s.id
where s.labid = @newLabId

delete rfe
from NCLimsMichLocal.dbo.rawdatafileerror rfe
join NCLimsMichLocal.dbo.rawdatafile rf on rfe.rawdatafileid = rf.id
join NCLimsMichLocal.dbo.instrumenttype it on rf.instrumenttypeid = it.id
where it.labid = @newLabId

delete rf
from NCLimsMichLocal.dbo.rawdatafile rf
join NCLimsMichLocal.dbo.instrumenttype it on rf.instrumenttypeid = it.id
where it.labid = @newLabId

delete spa
from NCLimsMichLocal.dbo.SamplePanelAnalyte spa
join NCLimsMichLocal.dbo.SamplePanel sp on spa.samplePanelId = sp.Id
join NCLimsMichLocal.dbo.sample s on sp.sampleId = s.id
where s.labid = @newLabId

delete sp
from NCLimsMichLocal.dbo.samplepanel sp
join NCLimsMichLocal.dbo.sample s on sp.sampleId = s.id
where s.labid = @newLabId

delete im
from NCLimsMichLocal.dbo.Image im
join NCLimsMichLocal.dbo.Sample s on im.SampleId = s.Id
where s.labId = @newLabId

delete from NCLimsMichLocal.dbo.[sample]
where labid = @newLabId

delete from NCLimsMichLocal.dbo.manifest
where labid = @newLabId

delete roles
from NCLimsMichLocal.dbo.AspNetUserRoles roles
join NCLimsMichLocal.dbo.AspNetUsers users on roles.UserId = users.Id
where users.labid = @newLabId

delete tokens
from NCLimsMichLocal.dbo.AspNetUserTokens tokens
join NCLimsMichLocal.dbo.AspNetUsers users on tokens.UserId = users.Id
where users.labid = @newLabId

delete users
from NCLimsMichLocal.dbo.aspnetusers users
where users.labid = @newLabId

delete 
from NCLimsMichLocal.dbo.lablicense
where labid = @newLabId

delete pa
from NCLimsMichLocal.dbo.panelanalyte pa
join NCLimsMichLocal.dbo.panel p on pa.panelId = p.id
where p.labId = @newLabId

delete pp
from NCLimsMichLocal.dbo.panelpanel pp
join NCLimsMichLocal.dbo.Panel p on pp.parentpanelId = p.Id
where p.labId = @newLabId

delete pp
from NCLimsMichLocal.dbo.panelpanel pp
join NCLimsMichLocal.dbo.Panel p on pp.childPanelId = p.Id
where p.labId = @newLabId

delete ita
from NCLimsMichLocal.dbo.instrumenttypeanalyte ita
join NCLimsMichLocal.dbo.instrumentType it on ita.InstrumentTypeId = it.Id
where it.labId = @newLabId

delete 
from NCLimsMichLocal.dbo.analytelimit
where stateid = @newStateId

delete 
from NCLimsMichLocal.dbo.analytecoaformat
where labid = @newLabId

delete 
from NCLimsMichLocal.dbo.analytestatefileformat
where stateId = @newStateId

delete iloq
from NCLimsMichLocal.dbo.InstrumentTypeAnalyteLoq iloq
join NCLimsMichLocal.dbo.InstrumentType it on iloq.InstrumentTypeId = it.Id
where it.labId = @newLabId

delete 
from NCLimsMichLocal.dbo.panel
where labId = @newLabId

delete 
from NCLimsMichLocal.dbo.instrumenttype
where labId = @newLabId

delete ic 
--select ic.*
from NCLimsMichLocal.dbo.itemcategory ic
join NCLimsMichLocal.dbo.itemtype it on ic.ItemTypeId = it.id
where it.stateid = @newStateId

delete from NCLimsMichLocal.dbo.itemtype
where stateId = @newStateId

delete from NCLimsMichLocal.dbo.sample
where labid = @newLabId

delete from NCLimsMichLocal.dbo.testcategory
where stateId = @newStateId

delete csl
from NCLimsMichLocal.dbo.clientstatelicense csl
join NCLimsMichLocal.dbo.client c on csl.clientId = c.Id
where c.labid = @newLabId

delete from NCLimsMichLocal.dbo.client
where labid = @newLabId

delete from NCLimsMichLocal.dbo.clientlicensetype
where stateid = @newStateId

--------------------------------------------- LAB  --------------------------------------------------


--update NCLimsMichLocal.dbo.lab
--set MarijuanaCoAUnc = oldLab.MarijuanaCoAUnc, 
--MarijuanaCoAWatermarkUnc = oldLab.MarijuanaCoAWatermarkUnc, 
--ReportUnc = oldLab.ReportUnc, 
--CcApiKey = oldLab.CcApiKey, 
--CcSecretKey = oldLab.CcSecretKey
--from NCLimsLocal.dbo.Lab oldLab
--where oldLab.Id = @oldLabId

update newlab
set MarijuanaCoAUnc = (select MarijuanaCoAUnc from NCLimsLocal.dbo.Lab where Id = @oldLabId),
MarijuanaCoAWatermarkUnc = (select MarijuanaCoAWatermarkUnc from NCLimsLocal.dbo.Lab where Id = @oldLabId),
ReportUnc = (select ReportUnc from NCLimsLocal.dbo.Lab where Id = @oldLabId),
CcApiKey = (select CcApiKey from NCLimsLocal.dbo.Lab where Id = @oldLabId),
CcSecretKey = (select CcSecretKey from NCLimsLocal.dbo.Lab where Id = @oldLabId)
from NCLimsMichLocal.dbo.lab newLab
where newLab.Id = @newLabId


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.ItemType
(oldId, active, deleted, Name, StateId)
select it.id, it.active, it.deleted, it.Name, st.id
from NCLimsLocal.dbo.ItemType it
join NCLimsLocal.dbo.State oldState on it.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId

select 'ItemType', count(1) 
from NCLimsLocal.dbo.ItemType
where stateid = @oldStateId 

select 'ItemType', count(1)
from NCLimsMichLocal.dbo.ItemType
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.ItemCategory
(oldId, active, deleted, name, description, ItemTypeId, stateid)
select oldIc.Id, oldIc.active, oldIc.deleted, oldIc.name, oldIc.description, it.id, st.id
from NCLimsLocal.dbo.ItemCategory oldIc
join NCLimsLocal.dbo.State oldState on oldIc.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId
join NCLimsLocal.dbo.ItemType oldItemType on oldIc.ItemTypeId = oldItemType.Id
join NCLimsMichLocal.dbo.ItemType it on oldItemType.Id = it.oldId

select 'ItemCategory', count(1) 
from NCLimsLocal.dbo.ItemCategory ic
join NCLimsLocal.dbo.ItemType it on ic.ItemTypeId = it.id
where it.stateid = @oldStateId 

select 'ItemCategory', count(1)
from NCLimsMichLocal.dbo.ItemCategory
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.TestCategory
(oldId, active, deleted, Name, StateId)
select tc.id, tc.active, tc.deleted, tc.Name, st.id
from NCLimsLocal.dbo.TestCategory tc
join NCLimsLocal.dbo.State oldState on tc.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId

select 'TestCategory', count(1) 
from NCLimsLocal.dbo.TestCategory
where stateid = @oldStateId 

select 'TestCategory', count(1)
from NCLimsMichLocal.dbo.TestCategory
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.InstrumentType
(oldId, active, deleted, name, MeasurementType, DataFolder, instrumentloq, labid, InstrumentFileParser)
select it.id, it.active, it.deleted, it.name, it.MeasurementType, it.DataFolder, it.instrumentloq, l.id, it.InstrumentFileParser
from NCLimsLocal.dbo.InstrumentType it
join NCLimsLocal.dbo.Lab oldLab on it.labid = oldLab.Id and oldLab.Id = @oldLabId
join NCLimsMichLocal.dbo.Lab l on oldLab.Id = l.oldId

select 'InstrumentType', count(1) 
from NCLimsLocal.dbo.InstrumentType
where labid = @oldlabid

select 'InstrumentType', count(1)
from NCLimsMichLocal.dbo.InstrumentType
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

--- Correct bogus CAS for Acetonitrile in Ohio DB 
update NCLimsLocal.dbo.Analyte
set cas = '75-05-8'
where cas = '75-05-08'

insert into NCLimsMichLocal.dbo.Analyte
(oldId, active, deleted, name, computed, cas, CcCompoundName)
select an.id, an.active, an.deleted, an.name, an.computed, an.cas, an.CcCompoundName
--select count(1)
from NCLimsLocal.dbo.Analyte an
where an.cas not in (select cas from NCLimsMichLocal.dbo.Analyte)

select 'Analyte', count(1) 
from NCLimsLocal.dbo.Analyte

select 'Analyte', count(1)
from NCLimsMichLocal.dbo.Analyte

update an
set an.oldId = oldAn.Id
from NCLimsLocal.dbo.Analyte oldAn
join NCLimsMichLocal.dbo.Analyte an on an.cas = oldan.cas


----alter table NCLimsMichLocal.dbo.Client
----alter column clienttypeid int null

go

------------------ Bring Ohio Clients ------------------------------
declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.Client
(oldId, active, deleted, name, ContactFirstName, ContactLastName, Address1, Address2, city, PostalCode, email, level, license, logo, CcClientId, 
dbaName, stateid, labid, clientTypeId, createdon, modifiedon)
select cl.id, cl.active, cl.deleted, cl.name, cl.ContactFirstName, cl.ContactLastName, cl.Address1, cl.Address2, cl.city, cl.PostalCode, cl.email, 
cl.level, cl.license, cl.logo, cl.CcClientId, 
cl.dbaName, @newStateId, @newLabId, ct.Id, cl.createdon, cl.modifiedon
from NCLimsLocal.dbo.Client cl
join NCLimsLocal.dbo.ClientType oldct on cl.ClientTypeId = oldct.Id
join NCLimsMichLocal.dbo.ClientType ct on oldct.Name = ct.Name

select 'Clients', count(1)
from NCLimsLocal.dbo.client

select 'Cliens', count(1)
from NCLimsMichLocal.dbo.Client
where labid = @newLabId




------------ Adjust Ohio Clients and Licenses and Manifests

--delete from NCLimsMichLocal.dbo.ClientLicenseType

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

if @newStateId is not null
Begin
	insert into NCLimsMichLocal.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Cultivator', 'Grower', 'MMCPC', @newStateId, 1, 0)

	insert into NCLimsMichLocal.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Processor', 'Processor', 'MMCPP', @newStateId, 1, 0)


	delete from NCLimsMichLocal.dbo.Client where name = 'OPC (Firelands Scientific)'
	delete from NCLimsMichLocal.dbo.Client where name = 'Ohio Green Grow dba Grassroots Cannabis'


	insert into NCLimsMichLocal.dbo.ClientStateLicense
	(Name, LicenseNumber, ClientLicenseTypeId, ClientId, Active, deleted)
	select cl.License, cl.License,
	Case
		When ct.Name = 'Cultivator' Then (select id from NCLimsMichLocal.dbo.ClientLicenseType where name = 'Cultivator' and StateId = @newStateId) 
		When ct.Name = 'Processor' Then (select id from NCLimsMichLocal.dbo.ClientLicenseType where name = 'Processor' and StateId = @newStateId) 
	End,
	cl.id, 1, 0
	from NCLimsMichLocal.dbo.Client cl
	left join NCLimsMichLocal.dbo.ClientType ct on cl.ClientTypeId = ct.id
	where cl.License not in (select licenseNumber from NCLimsMichLocal.dbo.ClientStateLicense)
	order by cl.License

End

  update clt 
  set clt.ClientLicenseCategoryId = (select id from NCLimsMichLocal.dbo.ClientLicenseCategory where name = 'Medical')
  from NCLimsMichLocal.dbo.Clientlicensetype clt 
  where clt.stateid = @newStateId

go
-------------------------------------------- End of Ohio Client and Manifest Adjustements -----------------------------------

------------------------------------------- Migrate Analyte Limits ---------------------------
declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

delete from NCLimsMichLocal.dbo.AnalyteLimit where stateid = @newStateId

insert into NCLimsMichLocal.dbo.AnalyteLimit
(oldId, active, deleted, UpperLimit, ContainerLimitMg, ServingLimitMg, analyteid, itemCategoryId, itemTypeId, stateId, TestCategoryId, ClientLicenseTypeId, PotencyCategoryId, createdon, modifiedon)
select al.id, al.active, al.deleted, al.UpperLimit, null, null
, an.id
, ic.id
, it.Id
, st.Id
, tc.Id
, null
, null, al.createdon, al.modifiedon
from NCLimsLocal.dbo.AnalyteLimit al
join NCLimsLocal.dbo.Analyte oldAn on al.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsLocal.dbo.ItemCategory oldIc on al.ItemCategoryId = oldIc.Id
left join NCLimsMichLocal.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsLocal.dbo.ItemType oldIt on al.ItemTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsLocal.dbo.TestCategory oldTc on al.TestCategoryId = oldTc.Id
left join NCLimsMichLocal.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsLocal.dbo.State oldState on al.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId

select 'AnalyteLimit', count(1) 
from NCLimsLocal.dbo.AnalyteLimit cl
where stateid = @oldStateId 

select 'AnalyteLimit', count(1)
from NCLimsMichLocal.dbo.AnalyteLimit
where oldid is not null

go
------------------------------------------------------------------------------------------------------------------------

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.AnalyteStateFileFormat
(oldId, active, deleted, ReportFileFormat, ReportPercent, analyteid, itemCategoryId, itemTypeId, stateId, TestCategoryId, ClientLicenseTypeId, PotencyCategoryId, createdon, modifiedon)
select asf.id, asf.active, asf.deleted, asf.ReportFileFormat, asf.ReportPercent
, an.id
, ic.id
, it.Id
, st.Id
, tc.Id
, null
, null, asf.createdon, asf.modifiedon
from NCLimsLocal.dbo.AnalyteStateFileFormat asf
join NCLimsLocal.dbo.Analyte oldAn on asf.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsLocal.dbo.ItemCategory oldIc on asf.ItemCategoryId = oldIc.Id
left join NCLimsMichLocal.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsLocal.dbo.ItemType oldIt on asf.ItemTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsLocal.dbo.TestCategory oldTc on asf.TestCategoryId = oldTc.Id
left join NCLimsMichLocal.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsLocal.dbo.State oldState on asf.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId

select 'AnalyteStateFileFormat', count(1) 
from NCLimsLocal.dbo.AnalyteStateFileFormat cl
where stateid = @oldStateId 

select 'AnalyteStateFileFormat', count(1)
from NCLimsMichLocal.dbo.AnalyteStateFileFormat
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.AnalyteCoAFormat
(oldId, active, deleted, CoaName, CoaOrder, BoldStyle, analyteid, itemCategoryId, itemTypeId, labid, TestCategoryId, ClientLicenseTypeId, PotencyCategoryId, createdon, modifiedon)
select acoa.id, acoa.active, acoa.deleted, acoa.CoaName, acoa.CoaOrder, acoa.BoldStyle
, an.id
, ic.id
, it.Id
, @newLabId
, tc.Id
, null
, null, acoa.createdon, acoa.modifiedon
from NCLimsLocal.dbo.AnalyteCoAFormat acoa
join NCLimsLocal.dbo.Analyte oldAn on acoa.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsLocal.dbo.ItemCategory oldIc on acoa.ItemCategoryId = oldIc.Id
left join NCLimsMichLocal.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsLocal.dbo.ItemType oldIt on acoa.ItemTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsLocal.dbo.TestCategory oldTc on acoa.TestCategoryId = oldTc.Id
left join NCLimsMichLocal.dbo.TestCategory tc on oldTc.Id = tc.oldId

select 'AnalyteCoAFormat', count(1) 
from NCLimsLocal.dbo.AnalyteCoAFormat cl
where labid = @oldlabId 

select 'AnalyteCoAFormat', count(1)
from NCLimsMichLocal.dbo.AnalyteCoAFormat
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.InstrumentTypeAnalyte
(oldAnalyteId, oldInstrumentTypeId, AnalyteId, InstrumentTypeId, AnalyteAlias)
select ita.AnalyteId, ita.InstrumentTypeId, an.Id, it.Id, ita.AnalyteAlias
from NCLimsLocal.dbo.InstrumentTypeAnalyte ita
join NCLimsLocal.dbo.Analyte oldAn on ita.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
join NCLimsLocal.dbo.InstrumentType oldIt on ita.InstrumentTypeId = oldIt.Id
join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId

select 'InstrumentTypeAnalyte', count(1) 
from NCLimsLocal.dbo.InstrumentTypeAnalyte ita
join NCLimsLocal.dbo.InstrumentType it on ita.InstrumentTypeId = it.Id
where it.labid = @oldlabid

select 'InstrumentTypeAnalyte', count(1)
from NCLimsMichLocal.dbo.InstrumentTypeAnalyte
where oldAnalyteId is not null
  and oldInstrumentTypeId is not null

  go

--  ------------------ InstrumentTypeAnalyteLoq  ---------------------------------

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.InstrumentTypeAnalyteLoq
(oldId, Active, Deleted, AnalyteId, InstrumentTypeId, StateId, ItemCategoryId, ItemTypeId, Loq, TestCategoryId, ClientLicensetypeId, Inhaled, PotencyCategoryId, Solvent)
select ital.Id, ital.Active, ital.Deleted, ital.AnalyteId, inT.Id, st.Id, ic.Id, it.Id, ital.Loq, tc.Id, null, null, null, null
--select ital.*
from NCLimsLocal.dbo.InstrumentTypeAnalyteLoq ital
join NCLimsLocal.dbo.Analyte oldAn on ital.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
join NCLimsLocal.dbo.InstrumentType oldInT on ital.InstrumentTypeId = oldInT.Id
join NCLimsMichLocal.dbo.InstrumentType inT on oldInT.Id = inT.oldId and inT.LabId = @newLabId
left join NCLimsLocal.dbo.ItemCategory oldIc on ital.ItemCategoryId = oldIc.Id
left join NCLimsMichLocal.dbo.ItemCategory ic on oldIc.Id = ic.oldId
left join NCLimsLocal.dbo.ItemType oldIt on ital.ItemTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.ItemType it on oldIt.Id = it.oldId
left join NCLimsLocal.dbo.TestCategory oldTc on ital.TestCategoryId = oldTc.Id
left join NCLimsMichLocal.dbo.TestCategory tc on oldTc.Id = tc.oldId
join NCLimsLocal.dbo.State oldState on ital.StateId = oldState.Id and oldState.Id = @oldStateId
join NCLimsMichLocal.dbo.State st on oldState.Id = st.oldId
where st.abbreviation = 'OH'

select 'InstrumentTypeAnalyteLoq', count(1) 
from NCLimsLocal.dbo.InstrumentTypeAnalyteLoq cl
where stateid = @oldStateId 

select 'InstrumentTypeAnalyteLoq', count(1)
from NCLimsMichLocal.dbo.InstrumentTypeAnalyteLoq
where oldid is not null


go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.AspNetUsers
(oldId, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, 
PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount, EmployeeId, Signature, LabId, FirstName, LastName, UserInitials)
select us.Id, us.UserName, us.NormalizedUserName, us.Email, us.NormalizedEmail, us.EmailConfirmed, us.PasswordHash, us.SecurityStamp, us.ConcurrencyStamp, 
us.PhoneNumber, us.PhoneNumberConfirmed, us.TwoFactorEnabled, us.LockoutEnabled, us.AccessFailedCount, us.EmployeeId, us.Signature, @newLabid, us.FirstName, us.LastName, us.UserInitials
from NCLimsLocal.dbo.AspNetUsers us
where us.labid = @newLabId

select 'AspNetUsers', count(1) 
from NCLimsLocal.dbo.AspNetUsers cl
where labid = @oldlabId 

select 'AspNetUsers', count(1)
from NCLimsMichLocal.dbo.AspNetUsers
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.Panel
(oldId, active, deleted, Name, CreatedOn, ModifiedOn, LabId, PlantSop, ScaleFactor, SignificantDigits, PanelType, Units, DefaultDilution, InstrumentTypeId,
DefaultExtractionVolumeMl, PanelGroupName, Slug, CcTestPackageId, CcCategoryName, MeasuredUnits, QualitativeFirst, RequiresMoistureContent, DecimalFormatType)
select p.id, 1, 0, p.Name, p.CreatedOn, p.ModifiedOn, @newLabId, p.Sop, p.ScaleFactor, p.SignificantDigits, p.PanelType, p.Units, p.DefaultDilution, it.Id,
p.DefaultExtractionVolumeMl, p.PanelGroupName, p.Slug, p.CcTestPackageId, p.CcCategoryName, p.MeasuredUnits, 0, 0, 1
from NCLimsLocal.dbo.Panel p
left join NCLimsLocal.dbo.InstrumentType oldIt on p.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId
where p.LabId = @newLabId

select 'Panel', count(1) 
from NCLimsLocal.dbo.Panel 
where labid = @oldlabId 

select 'Panel', count(1)
from NCLimsMichLocal.dbo.Panel
where oldid is not null

update NCLimsMichLocal.dbo.Panel
set RequiresMoistureContent = 1
where name = 'Cannabinoids Flower'



go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.PanelPanel
(oldParentPanelId, oldChildPanelId, ParentPanelId, ChildPanelId, CreatedOn, ModifiedOn)
select  oldChildPanel.Id, oldParentPanel.Id, parentPanel.Id, childPanel.Id, pp.createdon, pp.modifiedon
--select *
from NCLimsLocal.dbo.PanelPanel pp
join NCLimsLocal.dbo.Panel oldChildPanel on pp.ChildPanelId = oldChildPanel.Id and oldChildPanel.LabId = @oldLabId
join NCLimsLocal.dbo.Panel oldParentPanel on pp.ParentPanelId = oldParentPanel.Id and oldParentPanel.LabId = @oldLabId
join NCLimsMichLocal.dbo.Panel parentPanel on oldParentPanel.Id = parentPanel.oldId
join NCLimsMichLocal.dbo.Panel childPanel on oldChildPanel.Id = childPanel.oldId


select 'PanelPanel', count(1) 
from NCLimsLocal.dbo.PanelPanel pp
join NCLimsLocal.dbo.Panel oldChildPanel on pp.ChildPanelId = oldChildPanel.Id
where labid = @oldlabId 

select 'PanelPanel', count(1)
from NCLimsMichLocal.dbo.PanelPanel
where oldParentPanelId is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.PanelAnalyte
(oldPanelId, oldAnalyteid, panelid, analyteid, CreatedOn, ModifiedOn)
select  oldPanel.Id, oldAn.Id, p.Id, an.Id, pa.createdon, pa.modifiedon
--select *
from NCLimsLocal.dbo.PanelAnalyte pa
join NCLimsLocal.dbo.Panel oldPanel on pa.PanelId = oldPanel.Id and oldPanel.labid = @oldLabId
join NCLimsMichLocal.dbo.Panel p on oldPanel.Id = p.oldId
join NCLimsLocal.dbo.Analyte oldAn on pa.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId


select 'PanelAnalyte', count(1) 
from NCLimsLocal.dbo.PanelAnalyte pp
join NCLimsLocal.dbo.Panel oldChildPanel on pp.PanelId = oldChildPanel.Id
where labid = @oldlabId 

select 'PanelAnalyte', count(1)
from NCLimsMichLocal.dbo.PanelAnalyte
where oldPanelId is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

update pa 
set pa.Computed = an.Computed
from NCLimsMichLocal.dbo.PanelAnalyte pa
join NCLimsLocal.dbo.Analyte an on pa.AnalyteId = an.Id
join NCLimsMichLocal.dbo.Panel p on pa.panelId = p.id
where p.Labid = @newLabId




/*
Post Migration Notes
- Fix Panel.PlantSop and Panel.NonPlantSop

*/
