
--delete from [dbo].[ximportAnalyteCoAFormat]
--delete from [dbo].[ximportAnalyteLimit]
--delete from [dbo].[ximportAnalytes]
--delete from [dbo].[ximportcompositepanels]
--delete from [dbo].[ximportInstrumentType]
--delete from [dbo].[ximportInstrumentTypeAnalyte]
--delete from [dbo].[ximportInstrumentTypeLoq]
--delete from [dbo].[ximportItemCategory]
--delete from [dbo].[ximportItemType]
--delete from [dbo].[ximportPanelAnalytes]
--delete from [dbo].[ximportPanels]
--delete from [dbo].[ximportstate]
--delete from [dbo].[ximportStateFileFormat]
--delete from [dbo].[ximportClients]
--delete from [dbo].[ximportclienttype]
--delete from [dbo].[ximportUsers]
--delete from [dbo].[ximportlab]

delete from systemlog
delete from FieldAuditLog
delete from LabCounter

delete from labbatchsamplepanel
delete from labbatch
delete from reporthistory
delete from AspNetUserRoles
delete from aspnetusers
delete from aspnetuserroles



delete from replicateresult
delete from reportfile
delete from rawresult
delete from rawdatafileerror
delete from rawdatafile
delete from SamplePanelAnalyte
delete from samplepanel
delete from [sample]
delete from manifest

delete from instrument
delete from lablicense

delete from panelanalyte
delete from panelpanel

delete from instrumenttypeanalyte
delete from fieldauditlog
delete from analytelimit
delete from analytecoaformat
delete from analytestatefileformat
delete from InstrumentTypeAnalyteLoq
delete from analyte
delete from panel

delete from instrumenttype

delete from clientLicense

delete from itemcategory
delete from itemtype
delete from sample

delete from client
delete from clienttype
delete from lab
delete from state

DBCC CHECKIDENT ('reporthistory', RESEED, 1)
GO
DBCC CHECKIDENT ('systemlog', RESEED, 1)
GO
DBCC CHECKIDENT ('FieldAuditLog', RESEED, 1)
GO
DBCC CHECKIDENT ('LabCounter', RESEED, 1)
GO
DBCC CHECKIDENT ('labbatchsamplepanel', RESEED, 1)
GO
DBCC CHECKIDENT ('labbatch', RESEED, 1)
GO
DBCC CHECKIDENT ('replicateresult', RESEED, 1)
GO
DBCC CHECKIDENT ('reportfile', RESEED, 1)
GO
DBCC CHECKIDENT ('rawresult', RESEED, 1)
GO
DBCC CHECKIDENT ('rawdatafileerror', RESEED, 1)
GO
DBCC CHECKIDENT ('rawdatafile', RESEED, 1)
GO
DBCC CHECKIDENT ('SamplePanelAnalyte', RESEED, 1)
GO
DBCC CHECKIDENT ('samplepanel', RESEED, 1)
GO
DBCC CHECKIDENT ('[sample]', RESEED, 1)
GO
DBCC CHECKIDENT ('manifest', RESEED, 1)
GO
DBCC CHECKIDENT ('instrument', RESEED, 1)
GO
DBCC CHECKIDENT ('lablicense', RESEED, 1)
GO

/* No Identity Key
	DBCC CHECKIDENT ('panelanalyte', RESEED, 1)
	GO
	DBCC CHECKIDENT ('panelpanel', RESEED, 1)
	GO
	DBCC CHECKIDENT ('instrumenttypeanalyte', RESEED, 1)
	GO
*/
DBCC CHECKIDENT ('fieldauditlog', RESEED, 1)
GO
DBCC CHECKIDENT ('analytelimit', RESEED, 1)
GO
DBCC CHECKIDENT ('analytecoaformat', RESEED, 1)
GO
DBCC CHECKIDENT ('analytestatefileformat', RESEED, 1)
GO
DBCC CHECKIDENT ('InstrumentTypeAnalyteLoq', RESEED, 1)
GO
DBCC CHECKIDENT ('analyte', RESEED, 1)
GO
DBCC CHECKIDENT ('panel', RESEED, 1)
GO
DBCC CHECKIDENT ('instrumenttype', RESEED, 1)
GO
DBCC CHECKIDENT ('clientLicense', RESEED, 1)
GO
DBCC CHECKIDENT ('itemcategory', RESEED, 1)
GO
DBCC CHECKIDENT ('itemtype', RESEED, 1)
GO
DBCC CHECKIDENT ('sample', RESEED, 1)
GO
DBCC CHECKIDENT ('client', RESEED, 1)
GO
DBCC CHECKIDENT ('clienttype', RESEED, 1)
GO
DBCC CHECKIDENT ('lab', RESEED, 1)
GO
DBCC CHECKIDENT ('state', RESEED, 1)
GO


---------------------------- State ---------------------------------

declare @stateid int

insert into state
(Name, Abbreviation, regulationname, IsDefault, Active, Deleted, createdon, modifiedon)
values
('Ohio', 'OH','OAC-3796', 1, 1, 0, getutcdate(), getutcdate())

set @stateid = SCOPE_IDENTITY()

------------------- ItemType -----------------------------------------------------
insert into itemtype (name, stateid,  active, deleted, createdon, modifiedon)
select itemtype, @stateid, 1, 0, getutcdate(), getutcdate()
from ximportItemType

if (select count(*) from itemtype) != (select count(*) from itemtype)
	 RAISERROR('ItemType: failed',11, 1)

----------------------  ItemCategories ----------------------------------------

insert into ItemCategory (name, description, itemtypeid, stateid, active, deleted, createdon, modifiedon)
select xic.ItemCategory, xic.Description, it.Id, @stateid,  xic.Active, 0, getutcdate(), getutcdate()
from ximportItemCategory xic
join itemtype it on xic.ItemType = it.Name

----------------------- Analytes ----------------------------------------------------------

insert into analyte (cas, name, paneltype, CcCompoundName, coeff1, coeff2, computed, active, deleted, createdon, modifiedon)
select cas, analyte, paneltype, CcCompoundName, coeff1, coeff2, 0, 1, 0, getutcdate(), getutcdate()
from ximportAnalytes xia

------------------------- Analytes (compound) --------------------------------------
update analyte
set analyte1Id = (select id from analyte where name = xia.analyte1),
computed = 1
from ximportAnalytes xia
join analyte as jan on xia.Analyte = jan.Name
where xia.Analyte1 is not null
and jan.Coeff1 is not null
and len(jan.Coeff1) > 0

update analyte
set analyte2Id = (select id from analyte where name = xia.analyte2),
computed = 1
from ximportAnalytes xia
join analyte as jan on xia.Analyte = jan.Name
where xia.Analyte2 is not null
and jan.Coeff2 is not null
and len(jan.Coeff2) > 0

				  
---------------------------  AnalyteLimits ---------------------------------------------------

insert into AnalyteLimit (upperlimit, analyteid, stateid, active, deleted, createdon, modifiedon)
select xal.upperlimit, an.id, @stateid, 1, 0, getutcdate(), getutcdate()
from ximportAnalyteLimit xal
join analyte an on xal.Analyte = an.Name


----------------------------- AnalyteStateFileFormats ---------------------- 

insert into AnalyteStateFileFormat (reportfileformat, reportpercent, analyteid, itemtypeid, itemCategoryId, stateid, active, deleted, createdon, modifiedon)
select xisf.ReportFileFormat, xisf.ReportPercent, an.Id, it.Id, ic.Id, @stateid,  1, 0, getutcdate(), getutcdate()
from ximportStateFileFormat xisf
join analyte an on xisf.Analyte = an.Name
left join itemtype it on xisf.ItemType = it.Name
left join itemCategory ic on xisf.ItemCategory = ic.Name



--===================================================== Lab Related Table =========================================================

declare @state nvarchar(2)
set @state = 'OH'

-- declare @stateid, int
set @stateid = (select id from state where Abbreviation = @state)


----------------- LAB ----------------------
 Set Identity_Insert [dbo].[lab] On

-- declare @labId int
-- set @labId = 1001

--insert into lab
--(Id, LabToken, Name, StateId, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc, ReportUnc, Active, Deleted, CreatedOn, ModifiedOn, CcApiKey, CcSecretKey)
--values
--(@labId,
--'da953998-327a-4dc3-abfe-42fb14a9f79b',
--'North Coast Testing Laboratories, LLC',
--(select id from state where abbreviation = 'OH'),
--'NCTL Marijuana COA Template_b.pdf',
--'NCTL Watermark.png',
--'Reports',
--1, 0, getutcdate(), getutcdate(),
--'e2eb70ba-c69e-4451-a33e-874a1b72bba8',
--'awppC74wm/WHHM2lM45Ik7MQJmO4HOc758sG5Mp2zhJiG9KYkrFd/kzcgjmCav8Z'
--)

insert into lab
(id, name, labtoken, stateid, [MarijuanaCoAUnc], [MarijuanaCoAWatermarkUnc], [ReportUnc], Active, Deleted, CreatedOn, ModifiedOn, [Slug], [ccApiKey], [ccSecretKey])
select xil.id, xil.name, xil.LabToken, @stateid, xil.MarijuanaCoAUnc, xil.MarijuanaCoAWatermarkUnc, xil.ReportUnc, 1, 0, getutcdate(), getutcdate(), xil.Slug, xil.ccApiKey, xil.ccSecretKey
from ximportlab xil

 Set Identity_Insert [dbo].[lab] Off
 
 declare @labId int
 set @labid = SCOPE_IDENTITY()
 -------------------------- Lab License ------------------------

insert into lablicense
(Name, LicenseNumber, stateid, labid, Active, Deleted, CreatedOn, ModifiedOn)
values
('Ohio State License', 'MMCPL00010',  @stateid, @labId, 1, 0, getutcdate(), getutcdate())


--------------------------- InstrumentType ------------------------------------

insert into instrumenttype (name, MeasurementType, datafolder, instrumentfileparser, labid, Active, Deleted, CreatedOn, ModifiedOn)
select InstrumentType, MeasurementType, DataFolder, InstrumentFileParser, @labId, 1, 0, getutcdate(), getutcdate()
from ximportInstrumentType xit


----------------------------- InstrumentAnalyteLoq --------------------------------------------

insert into InstrumentTypeAnalyteLoq (Loq, analyteid, InstrumentTypeId, stateid, ItemCategoryId, ItemTypeId, Active, Deleted, CreatedOn, ModifiedOn)
select xitl.Loq, an.Id, inst.Id, @stateid, ic.Id, it.Id, 1, 0, getutcdate(), getutcdate()
from ximportInstrumentTypeLoq xitl
join analyte an on xitl.Analyte = an.Name
join instrumenttype inst on xitl.InstrumentType = inst.Name
left join ItemCategory ic on xitl.ItemCategory = ic.Name
left join ItemType it on xitl.ItemType = it.Name
where xitl.Loq is not null
and len(xitl.Loq) > 0

----------------------- AnalyteCoAFormat -----------------------------------------------------

insert into AnalyteCoAFormat (coaname, coaorder, boldstyle, analyteid, labid, ItemCategoryId, ItemTypeId, Active, Deleted, CreatedOn, ModifiedOn)
select CoAName, CoaOrder, CoABoldStyle, an.id, @labId, null, null, 1, 0, getutcdate(), getutcdate()
from ximportAnalytecoaformat xif
join analyte an on xif.Analyte = an.Name


-------------------------- InstrumentTypeAnalyte ----------------------------------
insert into InstrumentTypeAnalyte (analytealias, analyteid, instrumenttypeid, CreatedOn, ModifiedOn)
select analytealias, an.Id, it.Id, getutcdate(), getutcdate()
from ximportinstrumenttypeanalyte xita
join analyte an on xita.Analyte = an.Name
join InstrumentType it on xita.instrumenttype = it.Name
where xita.analytealias is not null
and len(xita.analytealias) > 0

----------------------------- Panel --------------------------------------------

insert into Panel (name, slug, CcTestPackageId, CcCategoryName, panelGroupName, sop, panelType, units, significantdigits, scalefactor, defaultDilution, DefaultExtractionVolumemL,  labid, instrumentTypeId, Active, Deleted, CreatedOn, ModifiedOn)
select 
xip.name,
xip.slug,
xip.CcTestPackageId,
xip.CcCategoryName,
xip.PanelGroup,
sop, 
case
	when xip.PanelType = 'Composite' then 0
	when xip.PanelType = 'Cannabinoids' then 1
	when xip.PanelType = 'Foreign Matter' then 2
	when xip.PanelType = 'Heavy Metals' then 3
	when xip.PanelType = 'Microbials' then 4
	when xip.PanelType = 'Moisture Content' then 5
	when xip.PanelType = 'Mycotoxins' then 6
	when xip.PanelType = 'Pesticides' then 7
	when xip.PanelType = 'Water Activity' then 8
	when xip.PanelType = 'Residual Solvents' then 9
	when xip.PanelType = 'Terpenes' then 10
end,

units, SignificantDigits, ScaleFactor , DefaultDilution, DefaultExtractionVolumeML,
@labid, it.Id,
1, 0, getutcdate(), getutcdate()
from ximportPanels xip
left join instrumentType it on xip.InstrumentType = it.Name
and xip.instrumenttype is not null


----------------------------- PanelPanels (for composite panels) ---------------------------------------------------------------------------

insert into PanelPanel (parentpanelid, childpanelid, createdon, modifiedon)
select pa.Id, cpa.Id, getutcdate(), getutcdate()
from ximportCompositePanels xicp
join Panel pa on xicp.Name = pa.Name
join Panel cpa on xicp.PanelName = cpa.Name


------------------------- PanelAnalytes ------------------------------------------------------------------------------------

insert into PanelAnalyte (PanelId, AnalyteId, createdon, ModifiedOn)
select p.id, an.id, getutcdate(), getutcdate()
from ximportPanelAnalytes xpa
join analyte an on xpa.Analyte = an.Name
join panel p on xpa.Panel = p.Name
where xpa.Panel is not null
and len(xpa.Panel) > 0

---------------------------- Client Types -----------------------------------------
insert into clienttype (name, Active, Deleted, createdon, modifiedon)
values
('Cultivator', 1, 0, GETUTCDATE(), GETUTCDATE()),
('Processor', 1, 0, GETUTCDATE(), GETUTCDATE())

declare @cultivatorId int
declare @processorId int
select @cultivatorId = (select top 1 id from clienttype where name = 'Cultivator')
select @processorId = (select top 1 id from clienttype where name = 'Processor')

---------------------- Clients ----------------------------------------

--INSERT [dbo].[Client] ([Active], [Deleted], [Name], [ContactFirstName], [ContactLastName], [Email], [Address1], [City], [PostalCode], [License], [Level], [StateId], [LabId], [CreatedOn], [ModifiedBy], [ModifiedOn], [Address2], [Phone], clienttypeid, ccClientId)
--Values 
--(1, 0, N'Agri-Med', N'Chris', N'Buchanan', N'cbuchanan@agri-medohio.com', N'33590 Salem School Lot Road', N'Langsville', N'45741', N'MMCPC00005', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, 25228),
-- (1, 0, N'Ancient Roots', N'Stephanie', N'Piantanida', N'spiantanida@ancientrootsohio.com', N'2420 S. US Highway 68', N'Wilmington', N'45177', N'MMCPC00009', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, 23102),
-- (1, 0, N'Ascension BioMedical', N'Fadi', N'Boumitri', N'matt@abmohio.com', N'200 Artino St', N'Oberlin', N'44074', N'MMCPC00012', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'AT-CPC (Calyx Peak)', N'Adam', N'Thomarios', N'adam@thomarios.com', N'1055 Home St', N'Akron', N'44310', N'MMCPC00019', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Buckeye Relief ', N'Ed', N'Neimeier', N'ed@buckeyerelief.com', N'33525 Curtis Blvd', N'Eastlake', N'44095', N'MMCPC00021', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Columbia Care Ohio', N'Vita', N'Nichloas', N'nkv@col-care.com', N'223 Homan Way', N'Mt Orab', N'45154', N'MMCPC00024', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Cresco ', N'Ari', N'Greenwald', N'ari.greenwald@crescolabs.com', N'1130 Springs Way', N'Yellow Springs', N'45387', N'MMCPC00017', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Farkas Farms', N'Louie', N'Farkas', N'farkasfarmsllc@gmail.com', N'19021 Vermont St', N'Grafton', N'44044', N'MMCPC00008', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, 25241),
-- (1, 0, N'Fire Rock ', N'Peter', N'Pantelides', N'firerockltd@gmail.com', N'1076 Home Ave', N'Akron', N'44310', N'MMCPC00004', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'FN Group Holdings (Wellspring Fields)', N'Claire', N'Hobson', N'claire@freezernight.com', N'4000 Lake Rockwell Rd', N'Ravenna', N'44266', N'MMCPC00007', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Galenas', N'Geoffrey', N'Korff', N'gkorff@qccast.com', N'1956 S. Main St', N'Akron', N'44301', N'MMCPC00006', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'GreenLeaf Gardens', N'Jonathan', N'Nelson', N'jon@greenleafohio.com', N'15335 Madison Rd', N'Middlefield', N'44062', N'provisional license only', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Grow Ohio', N'Anthony', N'Cieslak', N'anthony@growohio.com', N'6440 Maysville Pike', N'East Fultonham', N'43735', N'MMCPC00016 ', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Harvest Grows, LLC', N'Kay', N'Davidson', N'kdavidson@harvestinc.com', N'1265 County Road', N'Irontown', N'45638', N'MMCPC00018', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Hemma', N'Elizabeth', N'Van Dulman', N'elizabeth@hemmacannabis.com', N'100 Edison Dr', N'Middletown', N'45044', N'MMCPC00014', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Mother Grows Best', N'Marla', N'Dorf', N'sdorf@perelmandorf.com', N'Lot #5 Steinway Blvd SE', N'Canton', N'44707', N'MMCPC00011', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Ohio Clean Leaf', N'David', N'Landis III', N'daveyiii@ohiocleanleaf.com', N'2046 Valley Street', N'Dayton', N'45404', N'MMCPC00013', 2, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'OPC (Firelands Scientific)', N'Greg', N'Cozzens', N'greg.cozzens@ohpatientschoice.com', N'2300 University Drive E', N'Huron', N'44839', N'MMCPC00023', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'PharmaCann Ohio', N'Saida', N'Garcia', N'saida.garcia@pharmacannis.com', N'10767 Mill Dam Rd', N'Hebron', N'43025', N'MMCPC00027', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Pure Ohio Wellness', N'Larry', N'Pegram', N'nick@pureohiowellness.com', N'4020 Dayton Springfield Rd.', N'Springfield', N'45502', N'MMCPC00022', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Riviera Creek Holdings, LLC', N'David', N'Kessler', N'dkessler@rivieracreek.com', N'1275 Crescent St', N'Youngstown', N'44502', N'MMCPC00015', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, 24363),
-- (1, 0, N'Standard Wellness', N'Dennis', N'Depaolo', N'ddepaolo@standardwellness.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPC00020', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),

-- (1, 0, N'Dudley Test', N'Dennis', N'Depaolo', N'chief@thechief.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPC00020', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, null),
-- (1, 0, N'Tester Account Colorado', N'Marie', N'Sell', N'msell@nctl.com', N'10100 Wellman Rd', N'Streetboro', N'44241', N'MMCPC99999', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId, 23665),

-- (1, 0, N'Appalachian Pharm Processing', N'Seth', N'Stockmeister', N'', N'16064 Beaver Pike', N'Jackson', N'45640', N'MMCPP00015', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'AT-CPC (Calyx Peak)', N'Adam', N'Thomarios', N'adam@thomarios.com', N'1055 Home St', N'Akron', N'44310', N'MMCPC00019', 1, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Beneleaves Unlimited', N'Jeff', N'Hollenback', N'jeffcoo@beneleaves.com', N'745 Harrison Drive', N'Columbus', N'43204', N'MMCPP00019', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Buckeye Relief ', N'Ed', N'Neimeier', N'ed@buckeyerelief.com', N'33525 Curtis Blvd', N'Eastlake', N'44095', N'MMCPP00025 ', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Corsa Verde', N'Bryan', N'Hill', N'CorsaVerdeLLC@outlook.com', N'630 N Hague Ave', N'Columbus', N'43204', N'MMCPP00039', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Cure Ohio (Green Investment Partners LLC)', N'Ryan', N'Smith', N'ryan@curecolorado.com', N'1516 Alum Industrial Dr S', N'Columbus', N'43209', N'MMCPP00063', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'FN Group Holdings (Wellspring Fields)', N'Claire', N'Hobson', N'claire@freezernight.com', N'4000 Lake Rockwell Rd', N'Ravenna', N'44266', N'MMCPP00055', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Franklin BioScience Ohio', N'Jeremy', N'Kahn', N'', N'3087 East 14th Ave', N'Columbus', N'43219', N'MMCPP00057', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Grassroots Cannabis (Ohio Green Grow)', N'Rodney', N'Casarez', N'rcasarez@grassrootscannabis.com', N'367 E. State Line Rd', N'Toledo', N'43612', N'MMCPP00100', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'GreenLeaf Therapeutics', N'Jonathan', N'Nelson', N'jon@greenleafohio.com', N'15335 Madison Rd', N'Middlefield', N'44062', N'MMCPP00064', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Grow Ohio', N'Anthony', N'Cieslak', N'anthony@growohio.com', N'6440 Maysville Pike', N'East Fultonham', N'43735', N'MMCPP00068', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'GTI Ohio', N'Robert', N'George', N'bgeorge@corpmg.net', N'Jason St', N'Toledo', N'43611', N'MMCPP00070', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Hundred % Labs (Real Growth Investments II, RGI)', N'Jason', N'Littman', N'jasonlittman4@gmail.com', N'103 Day Rd', N'Mt Orab', N'45154', N'MMCPP00027', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Mother Grows Best', N'Marla', N'Dorf', N'sdorf@perelmandorf.com', N'Lot #5 Steinway Blvd SE', N'Canton', N'44707', N'MMCPP00090 ', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'One Orijin Labs (Schottenstein)', N'Jason', N'Monus', N'jason.monus@madriverremedies.com', N'4308 E Fifth Ave', N'Columbus', N'43219', N'MMCPP00022', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'OPC (Firelands Scientific)', N'Greg', N'Cozzens', N'greg.cozzens@ohpatientschoice.com', N'2300 University Drive E', N'Huron', N'44839', N'MMCPP00067', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Purpose Leaf', N'Kim ', N'Farmer', N'km_farmer@yahoo.com', N'6913 Dayton-Springfield Rd', N'Enon', N'45323', N'MMCPP00033', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Solomon Cultivation Corp', N'Jacqueline', N'Solomon', N'Solomonoil@aol.com', N'155 Commerce Blvd', N'Johnstown', N'43031', N'MMCPP00018', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Standard Farms', N'Joe', N'Zannetti', N'joez@standard-farms.com', N'14646 Neo Parkway', N'Cleveland', N'44128', N'MMCPP00011', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Standard Wellness', N'Dennis', N'Depaolo', N'ddepaolo@standardwellness.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPP00009', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null),
-- (1, 0, N'Vireo (Ohio Medical Solutions)', N'Jessica', N'Bennett', N'jessicabennett@vireohealth.com', N'844 E Tallmadge Ave', N'Akron', N'44310', N'MMCPP00102', NULL, @stateid, @labid, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId, null)

 insert into client (name, ContactFirstName, ContactLastName, Address1, Address2, city, PostalCode, email, license, stateid, labid, clienttypeid, active, deleted, CreatedOn, ModifiedOn, ccclientid)
 select xic.Name, xic.ContactFirstName, xic.ContactLastName, xic.Address1, xic.Address2, xic.city, xic.zip, xic.Email, xic.License, @stateId, @labId, ct.id, 1, 0, GETUTCDATE(), GETUTCDATE(), xic.ccClientId
 from ximportclients xic
 left join clienttype ct on xic.ClientType = ct.Name

-- insert into aspnetusers
--(username, firstname, lastname, userInitials, normalizedusername, email, normalizedemail, emailconfirmed, passwordhash, securitystamp, concurrencystamp, phonenumberconfirmed, twofactorenabled, lockoutenabled, accessfailedcount)
--values
--('jdonofrio@mainsailgroup.com', 'Joe', 'Donofrio', 'JD', 'JDONOFRIO@MAINSAILGROUP.COM', 'jdonofrio@mainsailgroup.com', 'JDONOFRIO@MAINSAILGROUP.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
----,('chief@thechief.com', 'Dudley', 'Chapman',   'CHIEF@THECHIEF.COM', 'chief@thechief.com''CHIEF@THECHIEF.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('ascavone@nctl.com', 'Adam', 'Scavone', 'AS',  'ASCAVONE@NCTL.COM', 'ascavone@nctl.com', 'ASCAVONE@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('friedrich@nctl.com', 'Carolyn', 'Friedrich',  'CF', 'FRIEDRICH@NCTL.COM', 'friedrich@nctl.com', 'FRIEDRICH@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('cturner@nctl.com', 'C.', 'Turner',  'CT',  'CTURNER@NCTL.COM', 'cturner@nctl.com', 'CTURNER@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('msell@nctl.com', 'Marie', 'Sell',  'MS', 'MSELL@NCTL.COM', 'msell@nctl.com', 'MSELL@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('bpolak@nctl.com', 'Brittany', 'Polak', 'BP',  'BPOLAK@NCTL.COM', 'bpolak@nctl.com', 'BPOLAK@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)
--,('dmorrison@nctl.com', 'Dave', 'Morrison',  'DM', 'DMORRISON@NCTL.COM', 'dmorrison@nctl.com', 'DMORRISON@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)

 insert into aspnetusers
(username, firstname, lastname, userInitials, normalizedusername, email, normalizedemail, emailconfirmed, passwordhash, securitystamp, concurrencystamp, phonenumberconfirmed, twofactorenabled, lockoutenabled, accessfailedcount, labid)
select xiu.email, xiu.firstname, xiu.lastname, xiu.userinitials, upper(xiu.email), xiu.email, upper(xiu.email), 1,  'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1, @labid
from ximportusers xiu




update aspnetusers
set labid = @labId