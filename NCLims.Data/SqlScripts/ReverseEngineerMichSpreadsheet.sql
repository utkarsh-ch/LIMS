declare @stateid int
declare @labid int

set @stateid = (select id from NCLimsMich.dbo.State where Abbreviation = 'MI')

set @labid = (select id from NCLimsMich.dbo.Lab where slug = 'NCTLM')

------ ItemTypes
--select it.name as ItemType
--from NCLimsMich.dbo.ItemType it
--where it.StateId = @stateid
--order by it.name

------ ItemCategories
--select ic.name as ItemCategory, ic.Description, it.name as ItemType, ic.Active
--from NCLimsMich.dbo.ItemCategory ic
--join NCLimsMich.dbo.ItemType it on ic.ItemTypeId = it.id
--where it.stateId = @stateid

------ TestCategories
--select name as TestCategories
--from NCLimsMich.dbo.TestCategory
--where StateId = @stateid

------ Panels
--select p.Name as Panel, p.Slug, p.CcTestPackageId, p.PanelGroupName, p.Sop, p.units, 
--p.SignificantDigits, p.PanelType, p.DefaultExtractionVolumeMl, p.DefaultDilution, p.ScaleFactor, it.Name as InstrumentType, 
--p.CcCategoryName
--from NCLimsMich.dbo.Panel p
--join NCLimsMich.dbo.InstrumentType it on p.InstrumentTypeId = it.Id
--where p.labid = @labid
--and p.PanelType <> 0

------ Composite Panels
--select p.name as Name, pc.Name as PanelName
--from NCLimsMich.dbo.PanelPanel pp
--join NCLimsMich.dbo.Panel p on pp.ParentPanelId = p.id
--join NCLimsMich.dbo.Panel pc on pp.ChildPanelId = pc.id
--where p.LabId = @labid

------ Instrument Type
--select name as Instrumenttype, MeasurementType, DataFolder, InstrumentFileParser
--from NCLimsMich.dbo.InstrumentType
--where LabId = @labid

------ Lab
--select l.name, l.LabToken, s.Name as State, l.MarijuanaCoAUnc, l.MarijuanaCoAWatermarkUnc, l.ReportUnc, l.Slug, l.CcApiKey, l.CcSecretKey 
--from NCLimsMich.dbo.Lab l
--join NCLimsMich.dbo.State s on l.stateId = @stateid


------ Client Type
--select name as ClientType
--from NCLimsMich.dbo.ClientType

---- Client
--select cl.Name, null as DBAName, cll.licensenumber as License, cl.Address1, cl.Address2, cl.City, cl.PostalCode as Zip, cl.ContactFirstName, cl.ContactLastName, cl.Email, cl.Phone, ct.Name as ClientType, cl.CcClientId
--from NCLimsMich.dbo.ClientLicense cll
--join NCLimsMich.dbo.Client cl on cll.ClientId = cl.Id
--join NCLimsMich.dbo.ClientType ct on cl.ClientTypeId = ct.id
--where cl.LabId = @labid
--order by cl.name, cll.LicenseNumber

--select name from client
--where labid = @labid
--order by name

-------  AnalyteSpecs
--select an.Cas, an.Name as Analyte, ita.AnalyteAlias as InstrumentAlias, an.Computed, p.Name as Panel, it.Name as InstrumentType, ancoa.CoaName, ancoa.CoaOrder, ancoa.BoldStyle as CoaBoldStyle 
--from NCLimsMich.dbo.Analyte an
--left join NCLimsMich.dbo.InstrumentTypeAnalyte ita on ita.AnalyteId = an.id
--left join NCLimsMich.dbo.InstrumentType it on ita.InstrumentTypeid = it.Id and it.LabId = @labid
--left join NCLimsMich.dbo.PanelAnalyte pan on pan.AnalyteId = an.id
--left join NCLimsMich.dbo.Panel p on pan.PanelId = p.id and p.LabId = @labid
--left join NCLimsMich.dbo.AnalyteCoAFormat ancoa on ancoa.AnalyteId = an.id and ancoa.LabId = @labid
--order by p.name, an.name

-------- InstrumentAnalyteLoq

--SELECT an.Cas, an.Name as Analyte, iloq.Loq, it.Name as InstrumentType, ity.name as ItemType,  ic.Name as ItemCategory, tc.Name as TestCategory, p.Name as xPanel
--  FROM [NCLimsMich].[dbo].[InstrumentTypeAnalyteLoq] iloq
--  join NCLimsMich.dbo.analyte an on iloq.AnalyteId = an.id
--  left join NCLimsMich.dbo.itemtype ity on iloq.ItemTypeId = ity.id and ity.StateId = @stateid
--  left join NCLimsMich.dbo.ItemCategory ic on iloq.ItemCategoryId = ic.id and ic.StateId = @stateid
--  left join NCLimsMich.dbo.TestCategory tc on iloq.TestCategoryId = tc.id and tc.Stateid = @stateid
--  left join NCLimsMich.dbo.instrumenttype it on iloq.InstrumentTypeId = it.id and it.labid = @labid
--  left join NCLimsMich.dbo.PanelAnalyte pa on pa.AnalyteId = an.id
--  left join NCLimsMich.dbo.Panel p on pa.PanelId = p.id and p.labid = @labid
--  where pa.PanelId = p.id
--  order by p.Name, Analyte

--delete from xinstrumenttypeloq

------ ---- AnalyteLimit
--select an.Cas, an.name as Analyte,  al.Upperlimit, it.Name as ItemType, ic.Name as ItemCategory, tc.Name as TestCategory, p.Name as xPanel
--from NCLimsMich.dbo.AnalyteLimit al
--join NCLimsMich.dbo.Analyte an on al.AnalyteId = an.id
--left join NCLimsMich.dbo.ItemType it on al.ItemTypeId = it.id
--left join NCLimsMich.dbo.ItemCategory ic on al.ItemCategoryId = ic.id and ic.StateId = @stateid
--left join NCLimsMich.dbo.TestCategory tc on al.TestCategoryId = tc.id and tc.StateId = @stateid
--left join NCLimsMich.dbo.PanelAnalyte pa on pa.AnalyteId = an.Id
--left join NCLimsMich.dbo.Panel p on pa.PanelId = p.id and p.LabId = @labid
--where al.StateId = @stateid
--order by p.Name, an.Name

------ StateFileFormat

--select an.Cas, an.name as Analyte, asf.ReportFileFormat, asf.ReportPercent, ic.Name as ItemCategory, it.Name as ItemType, tc.Name as TestCategory, p.name as xPanel
--from NCLimsMich.dbo.AnalyteStateFileFormat asf
--join NCLimsMich.dbo.Analyte an on asf.AnalyteId = an.id
--inner join NCLimsMich.dbo.PanelAnalyte pa on pa.AnalyteId = an.Id
--join NCLimsMich.dbo.Panel p on pa.PanelId = p.id and p.LabId = @labid
--left join NCLimsMich.dbo.ItemType it on asf.ItemTypeId = it.id
--left join NCLimsMich.dbo.ItemCategory ic on asf.ItemCategoryId = ic.id and ic.StateId = @stateid
--left join NCLimsMich.dbo.TestCategory tc on asf.TestCategoryId = tc.id and tc.StateId = @stateid
--where asf.StateId = @stateid
--order by p.Name, an.Name

---- Users

--select Username, Email, PhoneNumber, FirstName, LastName, UserInitials, null as MetrcApiKey
--from NCLimsMich.dbo.AspNetUsers
--where labId = @labid