
--- [AZLIMSMICH].NCLimsMich.dbo.State


------ Import State
insert into [AZLIMSMICH].NCLimsMich.dbo.State
(Name, Abbreviation, RegulationName, isdefault, active, deleted)
select name, Abbreviation, RegulationName, 0, 1, 0 
from xstate

declare @stateid int
select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

select 'stateId:', @stateid

---- Import Lab
insert into [AZLIMSMICH].NCLimsMich.dbo.Lab
(Name, LabToken, slug, stateid, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc, ReportUnc, CcApiKey, ccSecretKey, Active, deleted)
select name, LabToken, slug, @stateid, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc, ReportUnc, ccApiKey, ccSecretKey, 1, 0 
from xlab

declare @labid int
set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')


-------------------------- Move Existing Analyte.Computed to PanelAnalyte.Computed and SamplePanelAnalyte.Computed ---------------

update [AZLIMSMICH].NCLimsMich.dbo.PanelAnalyte
set computed = an.computed
from [AZLIMSMICH].NCLimsMich.dbo.Analyte an
join [AZLIMSMICH].NCLimsMich.dbo.PanelAnalyte pa on pa.AnalyteId = an.id

update [AZLIMSMICH].NCLimsMich.dbo.SamplePanelAnalyte
set computed = an.computed
from [AZLIMSMICH].NCLimsMich.dbo.Analyte an
join [AZLIMSMICH].NCLimsMich.dbo.SamplePanelAnalyte pa on pa.AnalyteId = an.id

---------------------------------------------------------------------------------------------------

---------------- Fix spelling in existing analytes  ------------------------------
update [AZLIMSMICH].NCLimsMich.dbo.Analyte
set name = 'Spiromesifen'
where name = 'Spiromefesin'

update [AZLIMSMICH].NCLimsMich.dbo.Analyte
set cas = 'FM'
where cas = 'TFMI'

-------------------------------------------------------------------


----- Import analytes

insert into [AZLIMSMICH].NCLimsMich.dbo.Analyte
(cas, name, computed, active, deleted)
select cas, analyte, 0, 1, 0
from xanalytespecs xa
where xa.cas not in (select cas from [AZLIMSMICH].NCLimsMich.dbo.Analyte)

----- Import InstrumentType
insert into [AZLIMSMICH].NCLimsMich.dbo.InstrumentType
(Name, MeasurementType, DataFolder, InstrumentFileParser, LabId, active, deleted, CreatedOn, ModifiedOn)
select InstrumentType, MeasurementType, DataFolder, InstrumentFileParser, @labid, 1, 0, GETUTCDATE(), GETUTCDATE()
from xInstrumentType

---- Import ItemType
insert into [AZLIMSMICH].NCLimsMich.dbo.ItemType
(name, stateid, active, deleted, createdon, ModifiedOn)
select itemtype, @stateId, 1, 0, GETUTCDATE(), GETUTCDATE() 
from xtemType

----- Import ItemCategories
select 'Bad ItemType in xitemCategory', itemtype from xitemcategory
where itemtype not in (select itemtype from xtemtype) 

--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSMICH].NCLimsMich.dbo.ItemCategory
(name, description, itemtypeid, stateid, active, deleted, CreatedOn, ModifiedOn)
select 
itemCategory, description,
it.id,
@stateId, xic.active, 0, GETUTCDATE(), GETUTCDATE()
from xitemcategory xic
join [AZLIMSMICH].NCLimsMich.dbo.ItemType it on xic.ItemType = it.Name and it.StateId = @stateid

------- Import TestCategories
insert into [AZLIMSMICH].NCLimsMich.dbo.TestCategory
(name, description, stateid, active, deleted, CreatedOn, ModifiedOn)
select name, '', @stateid, 1, 0, GETUTCDATE(), GETUTCDATE()
from XTestCategory

--------- Import  InstrumentTypeAnalytes   -------------------------

update xanalytespecs
set InstrumentAlias = null
where InstrumentAlias = ''

update xanalytespecs
set panel = null
where panel = ''

update xanalytespecs
set Instrumenttype = null
where Instrumenttype = ''

select 'Bad analyte in XAnalyteSpec', xas.cas, xas.Analyte
from xanalytespecs xas
where xas.cas not in (select cas from [AZLIMSMICH].NCLimsMich.dbo.Analyte)

select 'Bad instrument type  in XAnalyteSpec', xas.Cas, xas.Analyte, xas.InstrumentType
from xanalytespecs xas
where xas.InstrumentType not in (select name from [AZLIMSMICH].NCLimsMich.dbo.InstrumentType)

insert into  [AZLIMSMICH].NCLimsMich.dbo.InstrumentTypeAnalyte
(analyteid, instrumenttypeid, analytealias, CreatedOn, ModifiedOn)
select an.id, it.id, xas.InstrumentAlias, getutcdate(), getutcdate()
from xanalytespecs xas
join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on xas.Cas = an.Cas
join [AZLIMSMICH].NCLimsMich.dbo.InstrumentType it on xas.InstrumentType = it.Name and it.labid = @labid
where xas.InstrumentAlias is not null
and xas.InstrumentType is not null

-----------------------------------------------------------------------------------------------------------

---------------------------- Import Panels  ------------------------------------------------------
update xpanels
set instrumenttype = null
where instrumenttype = ''

select 'Invalid InstrumentType in xinstrumenttype', name, InstrumentType
from xPanels
where InstrumentType not in (select instrumenttype from xInstrumentType)

insert into [AZLIMSMICH].NCLimsMich.dbo.Panel
(name, slug, PanelGroupName, sop, measuredunits, units, significantDigits, paneltype, DefaultExtractionVolumeMl, defaultdilution, scalefactor, 
instrumenttypeId, labid, CcCategoryName, active, deleted, QualitativeFirst, DecimalFormatType)
select xp.name, xp.slug, xp.PanelGroup, xp.sop, xp.measuredunits, xp.units, xp.SignificantDigits, xp.PanelType, xp.DefaultExtractionVolumeMl, xp.DefaultDilution, xp.ScaleFactor,
it.id, @labid, xp.CcCategoryName, 1, 0, xp.QualitativeFirst, xp.DecimalFormatType
from xpanels xp
join [AZLIMSMICH].NCLimsMich.dbo.InstrumentType it on xp.InstrumentType = it.Name and it.labid = @labid

-- Import PanelAnalytes 

update xanalytespecs 
set panel = null
where panel = ''

select 'Invalid Panel in AnalyteSpecs',
xs.cas,
xs.analyte,
xs.panel
from xanalytespecs xs
where xs.Panel is not null
and xs.Panel <> ''
and xs.panel not in (select name from [AZLIMSMICH].NCLimsMich.dbo.Panel)


insert into [AZLIMSMICH].NCLimsMich.dbo.PanelAnalyte
(panelId, analyteId, Computed)
select p.id, an.id, xs.Composite
from xanalytespecs xs
join [AZLIMSMICH].NCLimsMich.dbo.Panel p on xs.Panel = p.Name and p.labid = @labid
join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on xs.Cas = an.Cas
where xs.Panel is not null


-- Import Composite Panels
insert into [AZLIMSMICH].NCLimsMich.dbo.Panel
(name, slug, labid, paneltype, scalefactor, active, deleted, CreatedOn, ModifiedOn)
select distinct xcp.name, 'RPM', @labid, 0, 0, 1, 0, GETUTCDATE(), GETUTCDATE()
from xcompositepanels xcp

select 'Invalid Panel in Composite Panel', *
from xcompositepanels xcp
where xcp.PanelName not in (select name from [AZLIMSMICH].NCLimsMich.dbo.Panel)

select 'Invalid Composite Panel in Composite Panel', *
from xcompositepanels xcp
where xcp.Name not in (select name from [AZLIMSMICH].NCLimsMich.dbo.Panel)

insert into [AZLIMSMICH].NCLimsMich.dbo.PanelPanel
(parentpanelid, childpanelId, CreatedOn, ModifiedOn)
select 
pparent.id, pchild.id, getutcdate(),getutcdate()
from xcompositepanels xcp
join [AZLIMSMICH].NCLimsMich.dbo.Panel pparent on xcp.name = pparent.name and pparent.labid = @labid
join [AZLIMSMICH].NCLimsMich.dbo.Panel pchild on xcp.PanelName = pchild.Name and pparent.labid = @labid

------ Import CoA Alias
update xanalytespecs
set CoaName = null
where coaName = ''

update xanalytespecs
set CoaItemType = null
where CoaItemType = ''

select 'Invalid ItemType in xanalytespecs', analyte, CoaItemType
from xanalytespecs
where CoaItemType not in (select name from [AZLIMSMICH].NCLimsMich.dbo.ItemType)
and CoaItemType is not null



--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

-- delete from [AZLIMSMICH].NCLimsMich.dbo.AnalyteCoAFormat
-- where labid = @labid

insert into [AZLIMSMICH].NCLimsMich.dbo.AnalyteCoAFormat
(analyteid, CoaName, CoaOrder, BoldStyle, ItemTypeId, labid, active, deleted)
select an.id, xas.CoaName, xas.CoAOrder, xas.CoABoldStyle, it.id, @labid, 1, 0
from xanalytespecs xas
join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on xas.Cas = an.Cas
join [AZLIMSMICH].NCLimsMich.dbo.PanelAnalyte pa on pa.AnalyteId = an.id
join [AZLIMSMICH].NCLimsMich.dbo.Panel p on pa.PanelId = p.id and p.LabId = @labid
left join [AZLIMSMICH].NCLimsMich.dbo.ItemType it on xas.CoaItemType = it.name and it.stateid = @stateid
and p.id is not null
where xas.ShowOnCoa = 1



------- Insert into ClientLicenseType

--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

insert into [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
select xlt.Name, xlt.description, xlt.licenseformat, @stateId, 1, 0
from xClientLicenseType xlt



------ Import State File Formats

select 'Invalid Analyte in XStateFileFormat', xsf.Analyte
from xStateFileFormat xsf
where xsf.cas not in (select cas from [AZLIMSMICH].NCLimsMich.dbo.Analyte)

select 'Invalid Test Category in XStateFileFormat', xsf.Analyte, xsf.TestCategory
from xStateFileFormat xsf
where xsf.TestCategory not in (select name from [AZLIMSMICH].NCLimsMich.dbo.TestCategory where stateid = @stateId)

--select distinct(testcategory) from xStateFileFormat
--select name from [AZLIMSMICH].NCLimsMich.dbo.TestCategory where StateId = @stateid




declare @stateid int
select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

delete from [AZLIMSMICH].NCLimsMich.dbo.AnalyteStateFileFormat
where stateid = @stateId

insert into [AZLIMSMICH].NCLimsMich.dbo.AnalyteStateFileFormat
(analyteid, itemtypeid, itemcategoryid, TestCategoryId, stateid, ReportFileFormat, ReportPercent, active, deleted, CreatedOn, ModifiedOn)
select an.id, ity.id, ic.id, tc.id, @stateid, xsf.ReportFileFormat, xsf.ReportPercent, 1, 0, GETUTCDATE(), GETUTCDATE()
from xStateFileFormat xsf
join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on xsf.Cas = an.Cas
left join [AZLIMSMICH].NCLimsMich.dbo.ItemType ity on xsf.ItemType = ity.Name and ity.StateId = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.ItemCategory ic on xsf.ItemCategory = ic.Name and ic.Stateid = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.TestCategory tc on xsf.TestCategory = tc.Name and tc.StateId = @stateid


----- Import State Limits
-- delete from xAnalyteLimit


--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

select 'Invalid Test Category in XAnalyteLimt', xal.Analyte, xal.TestCategory
from xAnalyteLimit xal
where trim(xal.TestCategory) not in (select name from [AZLIMSMICH].NCLimsMich.dbo.TestCategory where StateId = @stateid)

select 'Invalid Item Category in XAnalyteLimt', xal.Analyte, xal.ItemCategory
from xAnalyteLimit xal
where xal.ItemCategory not in (select name from [AZLIMSMICH].NCLimsMich.dbo.ItemCategory where StateId = @stateid)

select 'Invalid Item Type in XAnalyteLimt', xal.Analyte, xal.ItemType
from xAnalyteLimit xal
where xal.ItemType not in (select name from [AZLIMSMICH].NCLimsMich.dbo.ItemType where StateId = @stateid)

select 'Invalid License Type in XAnalyteLimt', xal.Analyte, xal.LicenseType
from xAnalyteLimit xal
where xal.LicenseType not in (select name from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where StateId = @stateid)


--delete from [AZLIMSMICH].NCLimsMich.dbo.AnalyteLimit

select 'Invalid Analyte in XAnalyteLimit', xal.Analyte
from xAnalyteLimit xal
where cas not in (select cas from [AZLIMSMICH].NCLimsMich.dbo.Analyte)

--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

insert into [AZLIMSMICH].NCLimsMich.dbo.AnalyteLimit
(analyteid, upperlimit, stateid, itemtypeid, itemcategoryid, testcategoryid, clientlicensetypeid, othercategoryid, active, deleted)
select
an.id, xal.UpperLimit, @stateid, ity.id, ic.id, tc.id, clc.id, oc.id, 1, 0
from xAnalyteLimit xal
left join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on xal.Cas = an.Cas
left join [AZLIMSMICH].NCLimsMich.dbo.ItemType ity on xal.ItemType = ity.Name and ity.StateId = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.ItemCategory ic on xal.ItemCategory = ic.Name and ic.stateid = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.TestCategory tc on xal.TestCategory = tc.Name and tc.stateid = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType clc on xal.LicenseType = clc.Name and clc.stateid = @stateid
left join [AZLIMSMICH].NCLimsMich.dbo.OtherCategory oc on xal.OtherCategory = oc.Name and oc.StateId = @stateid

---- Import Instrument Loqs

select 'Invalid Analyte in XInstrumentTypeLoq', xit.Analyte
from xInstrumentTypeLoq xit
where cas not in (select cas from [AZLIMSMICH].NCLimsMich.dbo.Analyte)

select 'Invalid InstrumentType in XInstrumentTypeLoq', xit.InstrumentType
from xInstrumentTypeLoq xit
where InstrumentType not in (select name from [AZLIMSMICH].NCLimsMich.dbo.InstrumentType)

update xinstrumenttypeloq
set itemtype = null
where itemtype = ''


declare @stateid int
select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

delete from [AZLIMSMICH].NCLimsMich.dbo.[InstrumentTypeAnalyteLoq]
where stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where abbreviation = 'MI')

insert into [AZLIMSMICH].NCLimsMich.dbo.[InstrumentTypeAnalyteLoq]
(analyteid, InstrumentTypeId, stateId, ItemCategoryId, ItemTypeId, TestCategoryId, loq, active, deleted)
select an.id, inty.id, @stateid, null, it.id, null, xloq.loq, 1, 0
from xInstrumentTypeLoq xloq
join [AZLIMSMICH].NCLimsMich.dbo.Analyte an on trim(xloq.Cas) = trim(an.Cas)
join [AZLIMSMICH].NCLimsMich.dbo.InstrumentType inty on inty.Name = xloq.InstrumentType and inty.LabId = @labid
join [AZLIMSMICH].NCLimsMich.dbo.ItemType it on trim(xloq.ItemType) = trim(it.name) and it.StateId = @stateid
where xloq.Loq is not null
and inty.id is not null
and an.id is not null

select cas, analyte from xInstrumentTypeLoq
where trim(cas) not in 
(select Trim(an.cas)
from [AZLIMSMICH].NCLimsMich.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSMICH].NCLimsMich.dbo.analyte an on iloq.AnalyteId = an.id
join [AZLIMSMICH].NCLimsMich.dbo.InstrumentType it on iloq.InstrumentTypeId = it.id
join [AZLIMSMICH].NCLimsMich.dbo.lab l on it.labid = l.id
where l.slug = 'NCTLM')



-------------- Adjust Ohio Clients and Licenses and Manifests

----delete from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType

declare @ohioId int
Set @ohioId = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'OH')

if @ohioId is not null
Begin
	insert into [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Cultivator', 'Grower', 'MMCPC', @ohioId, 1, 0)

	insert into [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType (Name, Description, LicenseFormat, StateId, Active, deleted)
	values ('Processor', 'Processor', 'MMCPP', @ohioId, 1, 0)


	delete from [AZLIMSMICH].NCLimsMich.dbo.Client where name = 'OPC (Firelands Scientific)'
	delete from [AZLIMSMICH].NCLimsMich.dbo.Client where name = 'Ohio Green Grow dba Grassroots Cannabis'

	delete from [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense

	insert into [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense
	(Name, LicenseNumber, ClientLicenseTypeId, ClientId, Active, deleted)
	select cl.License, cl.License,
	Case
		When ct.Name = 'Cultivator' Then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Cultivator' and StateId = @ohioId) 
		When ct.Name = 'Processor' Then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Processor' and StateId = @ohioId) 
	End,
	cl.id, 1, 0
	from [AZLIMSMICH].NCLimsMich.dbo.Client cl
	left join [AZLIMSMICH].NCLimsMich.dbo.ClientType ct on cl.ClientTypeId = ct.id
	where cl.License not in (select license from [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense)
	order by cl.License

	update m
	set m.ClientStateLicenseId = csl.id
	from [AZLIMSMICH].NCLimsMich.dbo.Manifest m
	join [AZLIMSMICH].NCLimsMich.dbo.Client cl on m.clientlicense = cl.license
	join [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense csl on m.clientlicense = csl.licensenumber

End


-------------------------------------------- End of Ohio Client and Manifest Adjustements -----------------------------------
 

------ Insert Clients


--alter table [AZLIMSMICH].NCLimsMich.dbo.Client
--alter column clienttypeid int null

declare @stateid int
select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')


insert into [AZLIMSMICH].NCLimsMich.dbo.Client
(Name, DbaName, ContactFirstName, ContactLastName, Address1, Address2, city, postalcode, phone, email,  license, stateid, labid, active, deleted, CreatedOn, ModifiedOn)
select  top 1 with ties
xc.MetrcName,
xc.DbaName,
xc.ContactFirstName, xc.ContactLastName, xc.Address1, xc.Address2, xc.city, xc.Zip, xc.Phone, xc.email, xc.License,
@stateid, @labid ,
1, 0, '1/8/2010', '1/8/2010'
from xClients xc
where xc.MetrcName not in (select name from [AZLIMSMICH].NCLimsMich.dbo.Client where labid = @labid)
order by row_number() over (partition by xc.MetrcName order by xc.metrcname)

update cl
set 
cl.ContactFirstName = xcl.ContactFirstName,
cl.ContactLastName = xcl.ContactLastName
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.ContactFirstName is not null and xcl.ContactFirstName <> '')

update cl
set 
cl.email = xcl.email
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.email is not null and xcl.email <> '')

update cl
set 
cl.phone = xcl.phone
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.phone is not null and xcl.email <> '')

--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

------ Insert into Client License
insert into [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense
(Name, LicenseNumber, ClientLicenseTypeId, clientid, active, deleted, CreatedOn, ModifiedOn)
select  top 1 with ties
xc.License,
xc.License,
case 
    when xc.License like 'GR%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical Grower' and StateId = @stateid)
    when xc.License like 'AU-G%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use Grower' and StateId = @stateid)
    when xc.License like 'AU-P%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use Processor' and StateId = @stateid)
    when xc.License like 'PR%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical Processor' and StateId = @stateid)
    when xc.License like 'CA%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Caregiver' and StateId = @stateid)
    when xc.License like 'SC%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical SCF' and StateId = @stateid)
    when xc.License like 'AU-SC%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use SCF' and StateId = @stateid)
    when xc.License like 'AU-MB%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Microbusiness' and StateId = @stateid)
end,
cl.id,
1, 0, GETUTCDATE(), GETUTCDATE()
from xclients xc
left join [AZLIMSMICH].NCLimsMich.dbo.Client cl on xc.MetrcName = cl.Name and cl.labid = @labid
where xc.MetrcName is not null
and xc.License not in (select LicenseNumber from [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense)
order by row_number() over (partition by xc.License order by xc.metrcname)


------ Import Users

--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')


INSERT into [AZLIMSMICH].NCLimsMich.dbo.AspNetUsers
([UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], 
[PasswordHash], 
[SecurityStamp], [ConcurrencyStamp], 
[PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount], [EmployeeId], [Signature], [LabId], [FirstName], 
[LastName], [UserInitials]) 
select xu.Email, upper(xu.email), xu.email, upper(xu.email), 1,
N'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==',
N'5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', N'4d342527-74a1-49b5-9393-1a37da0b1a32',
xu.PhoneNumber, 0, 0, null, 1, 0, 0, null, @labid, xu.firstname, xu.lastname, xu.userinitials
from xusers xu
where xu.username not in (select username from [AZLIMSMICH].NCLimsMich.dbo.AspNetUsers)




























































