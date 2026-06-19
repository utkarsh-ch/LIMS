begin tran

-- commit
-- rollback

insert into panel 
(Active, Deleted, Name, CreatedOn, ModifiedOn, LabId, PlantSop, ScaleFactor, SignificantDigits, PanelType, Units, 
 DefaultDilution, InstrumentTypeId, DefaultExtractionVolumeMl, PanelGroupName, Slug, CCTestPackageId, CCCategoryName,
 MeasuredUnits, QualitativeFirst, RequiresMoistureContent, TestCategoryId, LimitUnits, NonPlantSop, AllowPartialAnalytes)
values
(1, 0, 'MCT Oil', getutcdate(), getutcdate(),
(select Id from Lab where Slug = 'NCTLM'), 
'SOP-514', 1, 3, 20, 'ppm', null, 
(select it.id 
	from InstrumentType it
	join Lab l on it.labid = l.Id
	where l.Slug = 'NCTLM'
	and it.Name = 'Shimadzu LCMS'), 
null, 'Vitamin E Acetate and MCT Oil', 'MCT', 79689, 'Miscellaneous', 'mg/L', 0, 0, null, null, 'SOP-514', 0
)

update p
 set p.Name = 'Vitamin E Acetate', p.PanelGroupName = 'Vitamin E Acetate and MCT Oil'
--select p.*
from panel p 
join lab l on p.labid = l.Id
where l.Slug = 'NCTLM'
and p.Slug = 'VEA'

update pa
set pa.PanelId = newp.Id
--select l.Slug, oldp.Name, an.Cas, an.Name, newp.Name
from PanelAnalyte pa
join Panel oldp on pa.PanelId = oldp.Id
join Lab l on oldp.labId = l.Id
join Panel newp on newp.LabId = l.Id and newp.Slug = 'MCT'
join Analyte an on pa.AnalyteId = an.Id
where oldp.Slug = 'VEA'
and l.Slug = 'NCTLM'
and an.Cas in ('621-70-5', '538-23-8', '621-71-6', '538-24-9')


