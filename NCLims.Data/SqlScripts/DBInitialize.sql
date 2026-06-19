
delete from AspNetUserRoles
delete from aspnetusers
delete from aspnetuserroles
delete from replicateresult
delete from reportfile
delete from rawresult
delete from rawdatafileerror
delete from rawdatafile
delete from instrument

delete from SamplePanelAnalyte
delete from samplepanel
delete from [sample]
delete from manifest
delete from lablicense

delete from panelanalyte
delete from panelpanel

delete from instrumenttypeanalyte
delete from fieldauditlog
delete from analytelimit
delete from analytecoaformat
delete from analytestatefileformat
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


------------------------------ State ---------------------------------
Set Identity_Insert [dbo].[state] On

declare @michiganStateId int
set @michiganStateId = 1

declare @ohioStateId int
set @ohioStateId = 2


insert into state
(Id, Name, Abbreviation, regulationname, IsDefault, Active, Deleted, createdon, modifiedon)
values
(@ohioStateId, 'Ohio', 'OH','OAC-3796', 1, 1, 0, getutcdate(), getutcdate()),
(@michiganStateId, 'Michigan', 'MI','MAC-0000', 0, 1, 0, getutcdate(), getutcdate())

Set Identity_Insert [dbo].[state] Off

----------------- LAB ----------------------
 Set Identity_Insert [dbo].[lab] On

 declare @michicanLabId int
 set @michicanLabId = 1000

 insert into lab
(Id, LabToken, Name, StateId, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc,  ReportUnc, Active, Deleted, CreatedOn, ModifiedOn)
values
(@michicanLabId,
'2f23b4ab-5528-4fd3-92d9-645dd6887c99',
'Michigan Testing Laboratories, LLC',
(select id from state where abbreviation = 'OH'),
'NCTL Marijuana COA Template.pdf',
'NCTL Watermark.png',
'Reports',
1, 0, getutcdate(), getutcdate())

 declare @ohioLabId int
 set @ohioLabId = 1001

insert into lab
(Id, LabToken, Name, StateId, MarijuanaCoAUnc, MarijuanaCoAWatermarkUnc,  ReportUnc, Active, Deleted, CreatedOn, ModifiedOn)
values
(@ohioLabId,
'da953998-327a-4dc3-abfe-42fb14a9f79b',
'North Coast Testing Laboratories, LLC',
(select id from state where abbreviation = 'OH'),
'NCTL Marijuana COA Template.pdf',
'NCTL Watermark.png',
'Reports',
1, 0, getutcdate(), getutcdate())

 Set Identity_Insert [dbo].[lab] Off

-------------------------- Lab License ------------------------

insert into lablicense
(Name, LicenseNumber, stateid, labid, Active, Deleted, CreatedOn, ModifiedOn)
values
('Ohio State License', 'MMCPL00010',  @ohioStateId, @ohioLabId, 1, 0, getutcdate(), getutcdate())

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

INSERT [dbo].[Client] ([Active], [Deleted], [Name], [ContactFirstName], [ContactLastName], [Email], [Address1], [City], [PostalCode], [License], [Level], [StateId], [LabId], [CreatedOn], [ModifiedBy], [ModifiedOn], [Address2], [Phone], clienttypeid)
Values 
(1, 0, N'Agri-Med', N'Chris', N'Buchanan', N'cbuchanan@agri-medohio.com', N'33590 Salem School Lot Road', N'Langsville', N'45741', N'MMCPC00005', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Ancient Roots', N'Stephanie', N'Piantanida', N'spiantanida@ancientrootsohio.com', N'2420 S. US Highway 68', N'Wilmington', N'45177', N'MMCPC00009', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Ascension BioMedical', N'Fadi', N'Boumitri', N'matt@abmohio.com', N'200 Artino St', N'Oberlin', N'44074', N'MMCPC00012', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'AT-CPC (Calyx Peak)', N'Adam', N'Thomarios', N'adam@thomarios.com', N'1055 Home St', N'Akron', N'44310', N'MMCPC00019', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Buckeye Relief ', N'Ed', N'Neimeier', N'ed@buckeyerelief.com', N'33525 Curtis Blvd', N'Eastlake', N'44095', N'MMCPC00021', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Columbia Care Ohio', N'Vita', N'Nichloas', N'nkv@col-care.com', N'223 Homan Way', N'Mt Orab', N'45154', N'MMCPC00024', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Cresco ', N'Ari', N'Greenwald', N'ari.greenwald@crescolabs.com', N'1130 Springs Way', N'Yellow Springs', N'45387', N'MMCPC00017', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Farkas Farms', N'Louie', N'Farkas', N'farkasfarmsllc@gmail.com', N'19021 Vermont St', N'Grafton', N'44044', N'MMCPC00008', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Fire Rock ', N'Peter', N'Pantelides', N'firerockltd@gmail.com', N'1076 Home Ave', N'Akron', N'44310', N'MMCPC00004', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'FN Group Holdings (Wellspring Fields)', N'Claire', N'Hobson', N'claire@freezernight.com', N'4000 Lake Rockwell Rd', N'Ravenna', N'44266', N'MMCPC00007', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Galenas', N'Geoffrey', N'Korff', N'gkorff@qccast.com', N'1956 S. Main St', N'Akron', N'44301', N'MMCPC00006', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'GreenLeaf Gardens', N'Jonathan', N'Nelson', N'jon@greenleafohio.com', N'15335 Madison Rd', N'Middlefield', N'44062', N'provisional license only', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Grow Ohio', N'Anthony', N'Cieslak', N'anthony@growohio.com', N'6440 Maysville Pike', N'East Fultonham', N'43735', N'MMCPC00016 ', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Harvest Grows, LLC', N'Kay', N'Davidson', N'kdavidson@harvestinc.com', N'1265 County Road', N'Irontown', N'45638', N'MMCPC00018', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Hemma', N'Elizabeth', N'Van Dulman', N'elizabeth@hemmacannabis.com', N'100 Edison Dr', N'Middletown', N'45044', N'MMCPC00014', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Mother Grows Best', N'Marla', N'Dorf', N'sdorf@perelmandorf.com', N'Lot #5 Steinway Blvd SE', N'Canton', N'44707', N'MMCPC00011', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Ohio Clean Leaf', N'David', N'Landis III', N'daveyiii@ohiocleanleaf.com', N'2046 Valley Street', N'Dayton', N'45404', N'MMCPC00013', 2, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'OPC (Firelands Scientific)', N'Greg', N'Cozzens', N'greg.cozzens@ohpatientschoice.com', N'2300 University Drive E', N'Huron', N'44839', N'MMCPC00023', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'PharmaCann Ohio', N'Saida', N'Garcia', N'saida.garcia@pharmacannis.com', N'10767 Mill Dam Rd', N'Hebron', N'43025', N'MMCPC00027', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Pure Ohio Wellness', N'Larry', N'Pegram', N'nick@pureohiowellness.com', N'4020 Dayton Springfield Rd.', N'Springfield', N'45502', N'MMCPC00022', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Riviera Creek Holdings, LLC', N'David', N'Kessler', N'dkessler@rivieracreek.com', N'1275 Crescent St', N'Youngstown', N'44502', N'MMCPC00015', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
 (1, 0, N'Standard Wellness', N'Dennis', N'Depaolo', N'ddepaolo@standardwellness.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPC00020', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),
  (1, 0, N'Dudley Test', N'Dennis', N'Depaolo', N'chief@thechief.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPC00020', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @cultivatorId),

 (1, 0, N'Appalachian Pharm Processing', N'Seth', N'Stockmeister', N'', N'16064 Beaver Pike', N'Jackson', N'45640', N'MMCPP00015', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
  (1, 0, N'AT-CPC (Calyx Peak)', N'Adam', N'Thomarios', N'adam@thomarios.com', N'1055 Home St', N'Akron', N'44310', N'MMCPC00019', 1, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
(1, 0, N'Beneleaves Unlimited', N'Jeff', N'Hollenback', N'jeffcoo@beneleaves.com', N'745 Harrison Drive', N'Columbus', N'43204', N'MMCPP00019', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Buckeye Relief ', N'Ed', N'Neimeier', N'ed@buckeyerelief.com', N'33525 Curtis Blvd', N'Eastlake', N'44095', N'MMCPP00025 ', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Corsa Verde', N'Bryan', N'Hill', N'CorsaVerdeLLC@outlook.com', N'630 N Hague Ave', N'Columbus', N'43204', N'MMCPP00039', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Cure Ohio (Green Investment Partners LLC)', N'Ryan', N'Smith', N'ryan@curecolorado.com', N'1516 Alum Industrial Dr S', N'Columbus', N'43209', N'MMCPP00063', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'FN Group Holdings (Wellspring Fields)', N'Claire', N'Hobson', N'claire@freezernight.com', N'4000 Lake Rockwell Rd', N'Ravenna', N'44266', N'MMCPP00055', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Franklin BioScience Ohio', N'Jeremy', N'Kahn', N'', N'3087 East 14th Ave', N'Columbus', N'43219', N'MMCPP00057', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Grassroots Cannabis (Ohio Green Grow)', N'Rodney', N'Casarez', N'rcasarez@grassrootscannabis.com', N'367 E. State Line Rd', N'Toledo', N'43612', N'MMCPP00100', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'GreenLeaf Therapeutics', N'Jonathan', N'Nelson', N'jon@greenleafohio.com', N'15335 Madison Rd', N'Middlefield', N'44062', N'MMCPP00064', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Grow Ohio', N'Anthony', N'Cieslak', N'anthony@growohio.com', N'6440 Maysville Pike', N'East Fultonham', N'43735', N'MMCPP00068', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'GTI Ohio', N'Robert', N'George', N'bgeorge@corpmg.net', N'Jason St', N'Toledo', N'43611', N'MMCPP00070', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Hundred % Labs (Real Growth Investments II, RGI)', N'Jason', N'Littman', N'jasonlittman4@gmail.com', N'103 Day Rd', N'Mt Orab', N'45154', N'MMCPP00027', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Mother Grows Best', N'Marla', N'Dorf', N'sdorf@perelmandorf.com', N'Lot #5 Steinway Blvd SE', N'Canton', N'44707', N'MMCPP00090 ', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'One Orijin Labs (Schottenstein)', N'Jason', N'Monus', N'jason.monus@madriverremedies.com', N'4308 E Fifth Ave', N'Columbus', N'43219', N'MMCPP00022', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'OPC (Firelands Scientific)', N'Greg', N'Cozzens', N'greg.cozzens@ohpatientschoice.com', N'2300 University Drive E', N'Huron', N'44839', N'MMCPP00067', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Purpose Leaf', N'Kim ', N'Farmer', N'km_farmer@yahoo.com', N'6913 Dayton-Springfield Rd', N'Enon', N'45323', N'MMCPP00033', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Solomon Cultivation Corp', N'Jacqueline', N'Solomon', N'Solomonoil@aol.com', N'155 Commerce Blvd', N'Johnstown', N'43031', N'MMCPP00018', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Standard Farms', N'Joe', N'Zannetti', N'joez@standard-farms.com', N'14646 Neo Parkway', N'Cleveland', N'44128', N'MMCPP00011', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Standard Wellness', N'Dennis', N'Depaolo', N'ddepaolo@standardwellness.com', N'105 Commerce Drive', N'Gibsonburg', N'43431', N'MMCPP00009', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId),
 (1, 0, N'Vireo (Ohio Medical Solutions)', N'Jessica', N'Bennett', N'jessicabennett@vireohealth.com', N'844 E Tallmadge Ave', N'Akron', N'44310', N'MMCPP00102', NULL, @ohioStateId, @ohioLabId, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, NULL, @processorId)

 insert into clientlicense (Active, Deleted, name, licensetype, licensenumber, stateid, clientid, createdon, modifiedby, modifiedon)
 select 1, 0, 'OhioMMJ',   'MMJ', License, stateid, id, '02/25/2020', 0, '02/25/2020'
from client


 Insert into InstrumentType (Name, MeasurementType, InstrumentFileParser, labid, DataFolder, instrumentloq, unitType, Active, deleted, CreatedOn, ModifiedOn)
values
('Shimadzu HPLC', 'HPLC', 0,  @ohioLabId, 'ShimHplc', 0.1, 0, 1, 0, getutcdate(), getutcdate()),
('Shimadzu LCMSMS', 'LCMSMS', 3,  @ohioLabId, 'ShimLcmsMs',  null, 1, 1, 0, getutcdate(), getutcdate()),
('Shimadzu ICPMS', 'ICPMS', 4,  @ohioLabId, 'ShimIcpMs',  null, 1, 1, 0, getutcdate(), getutcdate()),
('Shimadzu GCMS', 'GCMS', 1,  @ohioLabId, 'ShimGcMs',  null, 1, 1, 0, getutcdate(), getutcdate()),
('3M Petrifilm', '3M Petrifilm', 5,  @ohioLabId, 'ThreeMPetrifilm',  null, 1, 1, 0, getutcdate(), getutcdate())

declare @instrumentTypeId int
select @instrumentTypeId = (select id from InstrumentType where MeasurementType ='HPLC')

 insert into paneltype (Active, Deleted, name, labid, cannabinoidpanel, significantdigits, CreatedOn, ModifiedOn, Sop)
 values
 (1, 0, 'Cannabinoids', @ohioLabId, 1,  3, getutcdate(), getutcdate(), 'NCTL SOP-104'),
 (1, 0, 'Terpenes', @ohioLabId, 0,  3, getutcdate(), getutcdate(), 'NCTL SOP-106'),
 (1, 0, 'Microbials',  @ohioLabId, 0,  3, getutcdate(), getutcdate(), 'NCTL SOP-101'),
 (1, 0, 'Heavy Metals',  @ohioLabId, 0,  3, getutcdate(), getutcdate(), 'NCTL SOP-103'),
 (1, 0, 'Mycotoxins',  @ohioLabId, 0,  3, getutcdate(), getutcdate(), 'NCTL SOP-102'),
 (1, 0, 'Residual Solvents',  @ohioLabId,  0, 3, getutcdate(), getutcdate(), 'NCTL SOP-105'),
  (1, 0, 'Pesticides',  @ohioLabId, 0,  3, getutcdate(), getutcdate(), 'NCTL SOP-102')


 ----------------------------- Analytes ---------------------------------------------------------
 --- Cannabinoids

 insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'THCa', N'Tetrahydrocannabinolic acid (THCA)', 10, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 declare @thcaid int
 set @thcaid = SCOPE_IDENTITY()

 insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'delta9-THC', N'delta-9-Tetrahydrocannabinol (delta-9-THC)', 20, 0,  id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 declare @thc9id int
 set @thc9id = SCOPE_IDENTITY()

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'delta8-THC', N'delta 8-Tetrahydrocannabinol (delta 8 THC)', 30, 0,  id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'THCV', N'Tetrahydrocannabivarin (THCV)', 40, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBDa', N'Cannabidiolic acid (CBDA)', 50, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 declare @cbdaid int
 set @cbdaid = SCOPE_IDENTITY()

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBD', N'Cannabidiol (CBD)', 60, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

  declare @cbdid int
 set @cbdid = SCOPE_IDENTITY()

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBDV', N'Cannabidivarin (CBDV)', 70, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBN', N'Cannabinol (CBN)', 80, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBGa', N'Cannabigerolic acid (CBGA)', 90, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBG', N'Cannabigerol (CBG)', 100, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'CBC', N'Cannabichromene (CBC)', 110, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total CBD Ohio', N'Total CBD', 130, 1, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 update analyte
 set computed = 1,
 Coeff1 = 0.877,
 Analyte1Id = @cbdaid,
 Coeff2 = 1.0,
 Analyte2Id = @cbdid
 where id = SCOPE_IDENTITY()

 insert into analyte (name, coaName, coaOrder, coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total THC Ohio', N'Total THC', 120, 1, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Cannabinoids'

 update analyte
 set computed = 1,
 Coeff1 = 0.877,
 Analyte1Id = @thcaid,
 Coeff2 = 1.0,
 Analyte2Id = @thc9id
 where id = SCOPE_IDENTITY()

 --- Terpenes
insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'δ-Limonene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'β-Myrcene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'β-Ocimene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'β-Pinene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Pinene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Camphene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Bisabolol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Cedrene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Humulene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Phellandrene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Terpinene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'α-Terpineol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'β-Caryophyllene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'β-Farnesene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Caryophyllene Oxide', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Cedrol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'cis-Nerolidol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'δ-3-Carene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Endo-Fenchyl Alcohol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Eucalyptol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Fenchone', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'gamma-Terpinene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Geraniol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Geranyl Acetate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Guaiol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Isoborneol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Isopulegol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Menthol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Nerol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Nerolidol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'(+)-Borneol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'(1R)-(+)-Camphor', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Pulegone', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'rho--Cymene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Sabinene Hydrate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Sabinene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Terpinolene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Valencene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Terpenes'

 ----- Pesticides
insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'AbamectinB1a', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Acephate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Acetamiprid', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aldicarb', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Azoxystrobin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Bifenazate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Bifenthrin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Boscalid', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Carbaryl', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Carbofuran', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Chloantraniliprole', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Chlorpyrifos', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Clofentezine', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Cyfluthrin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Cypermethrin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Daminozide', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Diazinon', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Dichloros', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Dimethoate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Ethoprophos', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Etofenprox', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Etoxazole', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Fenoxycarb', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Fenpyroximate', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Fipronil', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Flonicamid', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Fludioxonil', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Imazalil', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Imidacloprid', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Kresoxym-methyl', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Malathion', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Metalaxyl', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Methiocarb', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Mycolobutanil', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Naled', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Oxamyl', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Paclobutrazol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Permethrins', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Phosmet', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Piperonyl Butoxide', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Prallethrin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Propiconazole', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Propoxur', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Pyrethrin 1', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Pyridaben', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Spinosyn A', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Spinosyn D', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Spiromefesin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Spirotetramat', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Spiroxamine-1', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Tebuconazole', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Thiacloprid', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Thiamethoxam', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Trifloxystrobin', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Pesticides'

 ---- Microbials

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total Aerobic Bacteria', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Bile-Tolerant Gram-Negative Bacteria', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total Coliforms',  0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'E. Coli', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Salmonella', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total Yeast & Mold', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Microbials'

 ---- Heavy Metals
 insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Arsenic', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Heavy Metals'

 insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Cadmium',  0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Heavy Metals'

 insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Lead', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Heavy Metals'

 insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Mercury', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Heavy Metals'

 ------ Micotoxins

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aatoxins', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aflatoxin B1', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aflatoxin B2', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aflatoxin G1', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Aflatoxin G2', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Ochratoxin A ', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Mycotoxins'

 --- Residual Pesticides 


insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Propane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'N-butane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Isobutane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Heptane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Ethanol', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Acetone', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

 insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Benzene', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Hexane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Isopropyl', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Pentane', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

insert into analyte (name, coaOrder,  coaBoldStyle, paneltypeid, Active, Deleted, createdon, modifiedon, computed)
 select top 1 N'Total Xylenes', 0, 0, id, 1, 0, getutcdate(), getutcdate(), 0 from paneltype where name = 'Residual Solvents'

 ---------------- Product Type --------------------------------------

  insert into itemtype (Name, StateId, active, deleted, createdon, modifiedon)
 values('Plant', @ohioStateId, 1, 0, getutcdate(), getutcdate())

 declare @plantitemtypeid int
 select @plantitemtypeid = SCOPE_IDENTITY()

 insert into itemtype (Name, StateId, active, deleted, createdon, modifiedon)
 values('Non-Plant', @ohioStateId, 1, 0, getutcdate(), getutcdate())

 declare @nonplantitemtypeid int
 select @nonplantitemtypeid = SCOPE_IDENTITY()
 -------------------------------------------------------------------

 ---- AnalyteSpecs

 insert into analytespec (analyteid, paneltypeid, itemtypeid, upperlimit, Active, Deleted, createdon, modifiedon)
 select 
 id, 
 paneltypeid, @plantitemtypeid,  null,  1, 0, GETUTCDATE(), GETUTCDATE()
 from analyte

 insert into analytespec (analyteid, paneltypeid, itemtypeid, upperlimit, Active, Deleted, createdon, modifiedon)
 select 
 id, 
 paneltypeid, @nonplantitemtypeid,  null,  1, 0, GETUTCDATE(), GETUTCDATE()
 from analyte


 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'AbamectinB1a')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Aldicarb')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Bifenazate')
 update analytespec set upperlimit  = 10 where analyteid = (select id from analyte where name = 'Cyfluthrin')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Daminozide')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Diazinon')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Dichlorvos')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Dimethoate')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Etoxazole')
 update analytespec set upperlimit  = 30 where analyteid = (select id from analyte where name = 'Flonicamid')
 update analytespec set upperlimit  = 10 where analyteid = (select id from analyte where name = 'Fludioxonil')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Imidacloprid')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Myclobutanil')
 update analytespec set upperlimit  = 0 where analyteid = (select id from analyte where name = 'Paclobutrazol')
 update analytespec set upperlimit  = 100 where analyteid = (select id from analyte where name = 'Piperonyl Butoxide')
 update analytespec set upperlimit  = 10 where analyteid = (select id from analyte where name = 'Spinosyn A')
 update analytespec set upperlimit  = 10 where analyteid = (select id from analyte where name = 'Spinosyn D')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Spirotetramat')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Thiamethoxam')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Ochratoxin-M+H')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Aflatoxin-B1')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Aflatoxin-B2')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Aflatoxin-G1')
 update analytespec set upperlimit  = 20 where analyteid = (select id from analyte where name = 'Aflatoxin-G2')
 update analytespec set upperlimit  = 0.42 where analyteid = (select id from analyte where name = 'Arsenic')
 update analytespec set upperlimit  = 0.27 where analyteid = (select id from analyte where name = 'Cadmium')
 update analytespec set upperlimit  = 0.87 where analyteid = (select id from analyte where name = 'Lead')
 update analytespec set upperlimit  = 0.87 where analyteid = (select id from analyte where name = 'Mercury')
 update analytespec set upperlimit  = 100000 where analyteid = (select id from analyte where name = 'Total Aerobic Bacteria')
 update analytespec set upperlimit  = 1000 where analyteid = (select id from analyte where name = 'Bile-Tolerant Gram-Negative Bacteria')
 update analytespec set upperlimit  = 1000 where analyteid = (select id from analyte where name = 'Total Coliforms')
 update analytespec set upperlimit  = 1 where analyteid = (select id from analyte where name = 'E. Coli')
 update analytespec set upperlimit  = 1 where analyteid = (select id from analyte where name = 'Salmonella')
 update analytespec set upperlimit  = 10000 where analyteid = (select id from analyte where name = 'Total Yeast and Mold')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Propane')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'N-butane')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Isobutane')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Heptane')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Ethanol')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Acetone')
 update analytespec set upperlimit  = 2 where analyteid = (select id from analyte where name = 'Benzene')
 update analytespec set upperlimit  = 290 where analyteid = (select id from analyte where name = 'Hexane')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Isopropyl')
 update analytespec set upperlimit  = 5000 where analyteid = (select id from analyte where name = 'Pentane')
 update analytespec set upperlimit  = 2170 where analyteid = (select id from analyte where name = 'Total Xylenes')

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBDa'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],CBDA (%)(Plant material),[!value!],[!passfail!],Csv Upload'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBDa'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],CBDA (mg/g)(Non-plant material),[!value!],[!passfail!],Csv Upload'
 )

insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBD'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],CBD (%)(Plant material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBD'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],CBD (mg/g)(Non-plant material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBN'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],CBN (%)(Plant material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'CBN'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],CBN (mg/g)(Non-plant material),[!value!],[!passfail!],[!notes!]'
 )

insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'THCa'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],THCA (%)(Plant Material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'THCa'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],THCA (mg/g) (Non-plant material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'delta9-THC'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],delta9-THC (%)(Plant Material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'delta9-THC'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],delta9-THC (mg/g)(Non-plant material),[!value!],[!passfail!],[!notes!]'
 )

  insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'Total CBD Ohio'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],Total CBD ( [CBDA x 0.877] + CBD ),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'Total CBD Ohio'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],Total CBD ( [CBDA x 0.877] + CBD ),[!value!],[!passfail!],[!notes!]'
 )



 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'Total THC Ohio'),
 @plantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 1, '[!date!],[!mercid!],Total THC (%)(Plant Material),[!value!],[!passfail!],[!notes!]'
 )

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 values 
 (
 (select id from analyte where name = 'Total THC Ohio'),
 @nonplantitemtypeid,
 (select id from paneltype where name = 'Cannabinoids'),
 1, 0, getutcdate(), getutcdate(),
 0, '[!date!],[!mercid!],Total THC (mg/g) (Non-plant material),[!value!],[!passfail!],[!notes!]'
 )


 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 select an.id, @plantitemtypeid, pt.id, 1, 0, getutcdate(), getutcdate(), 0, '[!date!],[!mercid!],' + an.name + ' (ppb),[!value!],[!passfail!],[!notes!]'
 from analyte an
 join paneltype pt on an.PanelTypeId = pt.Id
 where pt.Name = 'Pesticides'

 insert into analytestatefileformat (analyteid, itemtypeid, paneltypeid, active, deleted, createdon, modifiedon, reportpercent, reportfileformat)
 select an.id, @nonplantitemtypeid, pt.id, 1, 0, getutcdate(), getutcdate(), 0, '[!date!],[!mercid!],' + an.name + '(ppb) ,[!value!],[!passfail!],[!notes!]'
 from analyte an
 join paneltype pt on an.PanelTypeId = pt.Id
 where pt.Name = 'Pesticides'


 

 ---- Panels
 insert into panel (name, labid, paneltypeid, sopid, iscomposite, Active, Deleted, createdon, modifiedon)
 values ('Plant Material Ohio', @ohioLabId, null, null, 1, 1, 0, GETUTCDATE(), GETUTCDATE())

 declare @plantpanelid int
 select @plantpanelid = SCOPE_IDENTITY()

insert into panel (name, labid, paneltypeid, sopid, iscomposite, Active, Deleted, createdon, modifiedon)
 values ('Non-plant Material Ohio', @ohioLabId, null, null, 1, 1, 0, GETUTCDATE(), GETUTCDATE())

declare @nonplantpanelid int
 select @nonplantpanelid = SCOPE_IDENTITY()


 insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Cannabinoids', @ohioLabId,
 (select top 1 id from paneltype where name = 'Cannabinoids'),
 (select top 1 id from sop where name like '%104'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 declare @panelid int
 select @panelid = SCOPE_IDENTITY()

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, @panelid, GETUTCDATE(), GETUTCDATE())

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@nonplantpanelid, @panelid, GETUTCDATE(), GETUTCDATE())

 insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Terpenes', @ohioLabId,
 (select top 1 id from paneltype where name = 'Terpenes'), 
 (select top 1 id from sop where name like '%106'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, SCOPE_IDENTITY(), GETUTCDATE(), GETUTCDATE())

  insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Pesticides', @ohioLabId,
 (select top 1 id from paneltype where name = 'Pesticides'), 
 (select top 1 id from sop where name like '%102'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, SCOPE_IDENTITY(), GETUTCDATE(), GETUTCDATE())


 insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Microbials', @ohioLabId,
 (select top 1 id from paneltype where name = 'Microbials'), 
 (select top 1 id from sop where name like '%101'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, SCOPE_IDENTITY(), GETUTCDATE(), GETUTCDATE())


 insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Heavy Metals', @ohioLabId,
 (select top 1 id from paneltype where name = 'Heavy Metals'), 
 (select top 1 id from sop where name like '%103'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, SCOPE_IDENTITY(), GETUTCDATE(), GETUTCDATE())


insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Mycotoxins', @ohioLabId,
 (select top 1 id from paneltype where name = 'Mycotoxins'), 
 (select top 1 id from sop where name like '%102'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 insert into panelpanel (parentpanelid, childpanelid, createdon, modifiedon)
 values
 (@plantpanelid, SCOPE_IDENTITY(), GETUTCDATE(), GETUTCDATE())


insert into panel (name, labid, paneltypeid, sopid, isComposite,  Active, Deleted, createdon, modifiedon)
 values ('Residual Solvents', @ohioLabId,
 (select top 1 id from paneltype where name = 'Residual Solvents'), 
 (select top 1 id from sop where name like '%105'),
 0,
 1, 0, GETUTCDATE(), GETUTCDATE())

 insert into PanelAnalyte (panelid, analyteid, createdon, modifiedon)
 select p.id, ans.id, getutcdate(), getutcdate() 
 from panel p
 join analyte ans on p.PanelTypeId = ans.PanelTypeId
 where p.paneltypeid is not null

 insert into itemcategory (name, description, itemtypeid, stateid, active, deleted, createdon, modifiedon)
 values
 ('Bulk Concentrate', 'Bulk Concentrate', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Bulk Edible', 'Bulk Edible', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Bulk Flower/Buds', 'Bulk Flower/Buds', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Capsule', 'Capsule for Oral Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Edible', 'Edible for Oral Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Lotion/Cream', 'Lotion/Cream for Topical Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Metered Oil/Solid', 'Metered Oil or Solid for Vaporization', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Oil', 'Oil for Oral Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Ointment', 'Ointment for Topical Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Recalled Concentrate', 'Recalled Concentrate', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Seeds', 'Seeds', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Shake/Trim', 'Shake/Trim', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Shake/Trim (By Strain)', 'Shake/Trim (By Strain)', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Tinctures', 'Tinctures for Oral Administration', @nonplantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate()),
 ('Patch', 'Transdermal Patch', @plantitemtypeid, @ohioStateId, 1, 0, getutcdate(), getutcdate())

 declare @floweritemcategoryid int
 select @floweritemcategoryid = (select top 1 id from itemcategory where name = 'Bulk Flower/Buds')

 declare @nonfloweritemcategoryid int
 select @nonfloweritemcategoryid = (select top 1 id from itemcategory where name = 'Tinctures')


 insert into aspnetusers
(username, normalizedusername, email, normalizedemail, emailconfirmed, passwordhash, securitystamp, concurrencystamp, phonenumberconfirmed, twofactorenabled, lockoutenabled, accessfailedcount)
values
('jdonofrio@mainsailgroup.com', 'JDONOFRIO@MAINSAILGROUP.COM', 'jdonofrio@mainsailgroup.com', 'JDONOFRIO@MAINSAILGROUP.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('chief@thechief.com', 'CHIEF@THECHIEF.COM', 'chief@thechief.com', 'CHIEF@THECHIEF.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('ascavone@nctl.com', 'ASCAVONE@NCTL.COM', 'ascavone@nctl.com', 'ASCAVONE@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('friedrich@nctl.com', 'FRIEDRICH@NCTL.COM', 'friedrich@nctl.com', 'FRIEDRICH@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('cturner@nctl.com', 'CTURNER@NCTL.COM', 'cturner@nctl.com', 'CTURNER@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('msell@nctl.com', 'MSELL@NCTL.COM', 'msell@nctl.com', 'MSELL@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('bpolak@nctl.com', 'BPOLAK@NCTL.COM', 'bpolak@nctl.com', 'BPOLAK@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1),
('dmorrison@nctl.com', 'DMORRISON@NCTL.COM', 'dmorrison@nctl.com', 'DMORRISON@NCTL.COM', 1, 'AQAAAAEAACcQAAAAELDA8sShJBUFcnSm7yUGwt/PTFhiA34AE++b7WRPHRzQem6y56+M/X2dJLU7mW7VqQ==', '5O3DZARZK76CSQCUJLLSBU5T2XNVR3W4', '4d342527-74a1-49b5-9393-1a37da0b1a32', 0, 0, 1, 1)

update aspnetusers
set labid = @ohioLabId

-------- InstrumentTypeAnalyte for Cannabinoids

insert into instrumenttypeanalyte (analytealias, instrumentLoq, instrumenttypeid, analyteid, createdon, modifiedon)
values 
('THCA', 0.1, @instrumentTypeId, (select id from analyte where name='THCa'), GETUTCDATE(), GETUTCDATE()),
('d9-THC', 0.1, @instrumentTypeId, (select id from analyte where name='delta9-THC'), GETUTCDATE(), GETUTCDATE()),
('d8-THC', 0.1, @instrumentTypeId, (select id from analyte where name='delta8-THC'), GETUTCDATE(), GETUTCDATE()),
('THCV', 0.1, @instrumentTypeId, (select id from analyte where name='THCV'), GETUTCDATE(), GETUTCDATE()),
('CBDA', 0.1, @instrumentTypeId, (select id from analyte where name='CBDa'), GETUTCDATE(), GETUTCDATE()),
('CBD', 0.1, @instrumentTypeId, (select id from analyte where name='CBD'), GETUTCDATE(), GETUTCDATE()),
('CBDV', 0.1, @instrumentTypeId, (select id from analyte where name='CBDV'), GETUTCDATE(), GETUTCDATE()),
('CBN', 0.1, @instrumentTypeId, (select id from analyte where name='CBN'), GETUTCDATE(), GETUTCDATE()),
('CBGA', 0.1, @instrumentTypeId, (select id from analyte where name='CBGa'), GETUTCDATE(), GETUTCDATE()),
('CBG', 0.1, @instrumentTypeId, (select id from analyte where name='CBG'), GETUTCDATE(), GETUTCDATE()),
('CBC', 0.1, @instrumentTypeId, (select id from analyte where name='CBC'), GETUTCDATE(), GETUTCDATE())

-------------------- InstrumenttypeAnalytes for Pesticides -------------------------
select @instrumenttypeid = (select top 1 id from instrumenttype where MeasurementType = 'LCMSMS')

insert into instrumenttypeanalyte (analytealias, instrumentLoq, instrumenttypeid, analyteid, createdon, modifiedon)
values 
('AbamectinB1a', 5, @instrumentTypeId, (select id from analyte where name='AbamectinB1a'), GETUTCDATE(), GETUTCDATE()),
('Acephate', 0.5, @instrumentTypeId, (select id from analyte where name='Acephate'), GETUTCDATE(), GETUTCDATE()),
('Acetamiprid', 0.5, @instrumentTypeId, (select id from analyte where name='Acetamiprid'), GETUTCDATE(), GETUTCDATE()),
('Aldicarb', 0.5, @instrumentTypeId, (select id from analyte where name='Aldicarb'), GETUTCDATE(), GETUTCDATE()),
('Azoxystrobin', 0.5, @instrumentTypeId, (select id from analyte where name='Azoxystrobin'), GETUTCDATE(), GETUTCDATE()),
('Bifenthrin', 10.0, @instrumentTypeId, (select id from analyte where name='Bifenthrin'), GETUTCDATE(), GETUTCDATE()),
('Boscalid', 1, @instrumentTypeId, (select id from analyte where name='Boscalid'), GETUTCDATE(), GETUTCDATE()),
('Carbaryl', 2, @instrumentTypeId, (select id from analyte where name='Carbaryl'), GETUTCDATE(), GETUTCDATE()),
('Carbofuran', 0.5, @instrumentTypeId, (select id from analyte where name='Carbofuran'), GETUTCDATE(), GETUTCDATE()),
('Chloantraniliprole', 5, @instrumentTypeId, (select id from analyte where name='Chloantraniliprole'), GETUTCDATE(), GETUTCDATE()),
('Chlorpyrifos', 2, @instrumentTypeId, (select id from analyte where name='Chlorpyrifos'), GETUTCDATE(), GETUTCDATE()),
('Clofentezine', 5, @instrumentTypeId, (select id from analyte where name='Clofentezine'), GETUTCDATE(), GETUTCDATE()),
('Cyfluthrin', 5, @instrumentTypeId, (select id from analyte where name='Cyfluthrin'), GETUTCDATE(), GETUTCDATE()),
('Cypermethrin', 10, @instrumentTypeId, (select id from analyte where name='Cypermethrin'), GETUTCDATE(), GETUTCDATE()),
('Diazinon', 0.5, @instrumentTypeId, (select id from analyte where name='Daminozide'), GETUTCDATE(), GETUTCDATE()),
('Dichlorvos', 5, @instrumentTypeId, (select id from analyte where name='Dichloros'), GETUTCDATE(), GETUTCDATE()),
('Ethoprophos', 2, @instrumentTypeId, (select id from analyte where name='Ethoprophos'), GETUTCDATE(), GETUTCDATE()),
('Etofenprox', 5, @instrumentTypeId, (select id from analyte where name='Etofenprox'), GETUTCDATE(), GETUTCDATE()),
('Etoxazole', 1, @instrumentTypeId, (select id from analyte where name='Etoxazole'), GETUTCDATE(), GETUTCDATE()),
('Fenoxycarb', 3, @instrumentTypeId, (select id from analyte where name='Fenoxycarb'), GETUTCDATE(), GETUTCDATE()),
('Fenpyroximate', 3, @instrumentTypeId, (select id from analyte where name='Fenpyroximate'), GETUTCDATE(), GETUTCDATE()),
('Fipronil', 3, @instrumentTypeId, (select id from analyte where name='Fipronil'), GETUTCDATE(), GETUTCDATE()),
('Flonicamid', 3, @instrumentTypeId, (select id from analyte where name='Flonicamid'), GETUTCDATE(), GETUTCDATE()),
('Fludioxonil', 1, @instrumentTypeId, (select id from analyte where name='Fludioxonil'), GETUTCDATE(), GETUTCDATE()),
('Imazalil', 3, @instrumentTypeId, (select id from analyte where name='Imazalil'), GETUTCDATE(), GETUTCDATE()),
('Imidacloprid', 1, @instrumentTypeId, (select id from analyte where name='Imidacloprid'), GETUTCDATE(), GETUTCDATE()),
('Kresoxym-methyl', 1, @instrumentTypeId, (select id from analyte where name='Kresoxym-methyl'), GETUTCDATE(), GETUTCDATE()),
('Malathion', 5, @instrumentTypeId, (select id from analyte where name='Malathion'), GETUTCDATE(), GETUTCDATE()),
('Metalaxyl', 5, @instrumentTypeId, (select id from analyte where name='Metalaxyl'), GETUTCDATE(), GETUTCDATE()),
('Methiocarb', 10, @instrumentTypeId, (select id from analyte where name='Methiocarb'), GETUTCDATE(), GETUTCDATE()),
('Mycolobutanil', 5, @instrumentTypeId, (select id from analyte where name='Mycolobutanil'), GETUTCDATE(), GETUTCDATE()),
('Naled', 1, @instrumentTypeId, (select id from analyte where name='Naled'), GETUTCDATE(), GETUTCDATE()),
('Oxamyl', 0.5, @instrumentTypeId, (select id from analyte where name='Oxamyl'), GETUTCDATE(), GETUTCDATE()),
('Paclobutrazol', 1, @instrumentTypeId, (select id from analyte where name='Paclobutrazol'), GETUTCDATE(), GETUTCDATE()),
('Permethrins', 2, @instrumentTypeId, (select id from analyte where name='Permethrins'), GETUTCDATE(), GETUTCDATE()),
('Phosmet', 2, @instrumentTypeId, (select id from analyte where name='Phosmet'), GETUTCDATE(), GETUTCDATE()),
('Piperonyl Butoxide', 1, @instrumentTypeId, (select id from analyte where name='Piperonyl Butoxide'), GETUTCDATE(), GETUTCDATE()),
('Prallethrin', 10, @instrumentTypeId, (select id from analyte where name='Prallethrin'), GETUTCDATE(), GETUTCDATE()),
('Propoxur', 5, @instrumentTypeId, (select id from analyte where name='Propoxur'), GETUTCDATE(), GETUTCDATE()),
('Pyrethrin 1', 2.805, @instrumentTypeId, (select id from analyte where name='Pyrethrin 1'), GETUTCDATE(), GETUTCDATE()),
('Pyridaben', 5, @instrumentTypeId, (select id from analyte where name='Pyridaben'), GETUTCDATE(), GETUTCDATE()),
('Spinosyn A', 0.5, @instrumentTypeId, (select id from analyte where name='Spinosyn A'), GETUTCDATE(), GETUTCDATE()),
('Spinosyn D', 0.5, @instrumentTypeId, (select id from analyte where name='Spinosyn D'), GETUTCDATE(), GETUTCDATE()),
('Spiromefesin', 10, @instrumentTypeId, (select id from analyte where name='Spiromefesin'), GETUTCDATE(), GETUTCDATE()),
('Spirotetramat', 2, @instrumentTypeId, (select id from analyte where name='Spirotetramat'), GETUTCDATE(), GETUTCDATE()),
('Spiroxamine-1', 1, @instrumentTypeId, (select id from analyte where name='Spiroxamine-1'), GETUTCDATE(), GETUTCDATE()),
('Tebuconazole', 1, @instrumentTypeId, (select id from analyte where name='Tebuconazole'), GETUTCDATE(), GETUTCDATE()),
('Thiacloprid', 0.5, @instrumentTypeId, (select id from analyte where name='Thiacloprid'), GETUTCDATE(), GETUTCDATE()),
('Thiamethoxam', 1, @instrumentTypeId, (select id from analyte where name='Thiamethoxam'), GETUTCDATE(), GETUTCDATE()),
('Trifloxystrobin', 1, @instrumentTypeId, (select id from analyte where name='Trifloxystrobin'), GETUTCDATE(), GETUTCDATE())




 
 --delete from reportFile
 --delete from analyzedResult
 --delete from rawresulterror
 --delete from rawresult
 --delete from RawDataFileError
 --delete from rawdatafile

 --update [order] set orderstatus = 1
 --update [order] set orderstatus = 2
 --update OrderPanelAnalyte set orderpanelstate = 2

 
