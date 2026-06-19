declare @labid int
declare @stateid int
set @labid = (select id from lab where slug = 'NCTLM')
set @stateid = (select StateId from lab where slug = 'NCTLM')
declare @OHlabid int
set @OHlabid = (select id from lab where slug = 'NCTL')
declare @OHStateid int
set @OHStateid = (select StateId from lab where slug = 'NCTL')

Declare @Analytes TABLE(AnalyteId int)
Insert into @Analytes Select Id from Analyte where name in('Aflatoxin G1',
'Aflatoxin G2',
'Aflatoxin B2',
'Aflatoxin B1',
'Ochratoxin A'
);

insert into Panel(Active,Deleted,Name,LabId,PlantSop,ScaleFactor,SignificantDigits,PanelType,Units,DefaultDilution,InstrumentTypeId,DefaultExtractionVolumeMl,PanelGroupName,Slug,MeasuredUnits,QualitativeFirst,RequiresMoistureContent,DecimalFormatType,NonPlantSop,AllowPartialAnalytes)
values('1',   '0',   'Mycotoxins', @labid,  'NCTLM-525',   1000,         3,            6,      'ppb',    1,           9,           0.01,                           'Mycotoxins',         'MYCO',          'ppb',         0,            0,         2,      'NCTLM-525',  0)

declare @panelId int = (SELECT SCOPE_IDENTITY())

insert into PanelAnalyte(PanelId,AnalyteId)
select @panelId, AnalyteId from @Analytes

update ita
set ita.InstrumentTypeId=9
from InstrumentTypeAnalyte ita join InstrumentType it on it.id=ita.InstrumentTypeId
where ita.AnalyteAlias='Ochratoxin A' and it.LabId=@labid 

update ita
set ita.AnalyteAlias='Aflatoxin-B1'
from InstrumentTypeAnalyte ita join InstrumentType it on it.id=ita.InstrumentTypeId
where ita.AnalyteAlias='B1' and it.LabId=@labid 

update ita
set ita.AnalyteAlias='Aflatoxin-B2'
from InstrumentTypeAnalyte ita join InstrumentType it on it.id=ita.InstrumentTypeId
where ita.AnalyteAlias='B2' and it.LabId=@labid 

update ita
set ita.AnalyteAlias='Aflatoxin-G1'
from InstrumentTypeAnalyte ita join InstrumentType it on it.id=ita.InstrumentTypeId
where ita.AnalyteAlias='G1' and it.LabId=@labid 

update ita
set ita.AnalyteAlias='Aflatoxin-G2'
from InstrumentTypeAnalyte ita join InstrumentType it on it.id=ita.InstrumentTypeId
where ita.AnalyteAlias='G2' and it.LabId=@labid 


insert into AnalyteCoAFormat(Active, Deleted, AnalyteId, CoaName, CoaOrder, BoldStyle, LabId, ItemCategoryId, ItemTypeId, TestCategoryId, ClientLicenseTypeId, Inhaled, PotencyCategoryId, Solvent, ClientLicenseCategoryId, Retest)

select Active, Deleted, AnalyteId, CoaName, CoaOrder, BoldStyle, @labid, ItemCategoryId, ItemTypeId, TestCategoryId, ClientLicenseTypeId, Inhaled, PotencyCategoryId, Solvent, ClientLicenseCategoryId, Retest
from AnalyteCoAFormat where AnalyteId in (Select AnalyteId from @Analytes) and LabId=@OHlabid

Insert into InstrumentTypeAnalyteLoq(Active, Deleted, AnalyteId, InstrumentTypeId, StateId, ItemCategoryId, ItemTypeId, InstrumentLLoq, InstrumentULoq)
select Active, Deleted, AnalyteId, 9, @stateid, ItemCategoryId, ItemTypeId, InstrumentLLoq, InstrumentULoq from InstrumentTypeAnalyteLoq
where AnalyteId in (Select AnalyteId from @Analytes) and StateId=@OHStateid