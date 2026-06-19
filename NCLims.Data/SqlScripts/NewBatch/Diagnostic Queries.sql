select p.name, rdf.ReplicateNumber, an.name, rr.*
from ReplicateResult rr
join RawResult rwr on rr.RawResultId = rwr.Id
join RawDataFile rdf on rwr.RawDataFileId = rdf.Id
join SamplePanelAnalyte spa on rr.SamplePanelAnalyteId = spa.Id
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join panel p on sp.PanelId = p.id
join analyte an on spa.AnalyteId = an.Id
where s.LabSampleNr = 120191
order by p.name, rdf.ReplicateNumber, an.name

select p.Name, pbs.*
from PrepBatchSample pbs
join Batch b on pbs.PrepBatchId = b.Id
join AssayRequest ar on ar.PrepBatchId = b.Id
join SamplePanel sp on ar.SamplePanelId = sp.Id
join Panel p on sp.PanelId = p.Id
join Sample s on sp.SampleId = s.Id
--where s.LabSampleNr = 120191
order by p.Name, pbs.BatchSampleNr

go 

create or alter function dbo.AnalyticalBatchCompositeSampleName(@analyticalBatchSampleId int)
returns nvarchar(250)
as
begin
return (select IIF(abs.disc = 'ctl', abs.AnalyticalControlSampleName, pbs.BatchSampleNr)
		from AnalyticalBatchSample abs
		left join PrepBatchSample pbs on abs.PrepBatchSampleId = pbs.Id
		where abs.Id = @analyticalBatchSampleId)
end

go

select distinct p.Name, dbo.AnalyticalBatchCompositeSampleName(abs.Id) as BatchSampleNr, bo.Id as PrepBatchId, abs.*
from AnalyticalBatchSample abs
join Batch ab on abs.AnalyticalBatchId = ab.Id
join Batch pb on pb.AnalyticalBatchId = ab.Id
join AssayRequest ar on ar.PrepBatchId = pb.Id
join SamplePanel sp on ar.SamplePanelId = sp.Id
join Panel p on sp.PanelId = p.Id
join Sample s on sp.SampleId = s.Id
left join PrepBatchSample pbs on  abs.PrepBatchSampleId = pbs.Id
left join Batch bo on pbs.PrepBatchId = bo.Id
--where s.LabSampleNr = 120191
order by abs.SampleOrder

select p.name, p.slug, an.name, spa.*
from SamplePanelAnalyte spa
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join panel p on sp.PanelId = p.id
join analyte an on spa.AnalyteId = an.Id
where s.LabSampleNr = 120191
order by p.name, an.name

select p.Name, bsar.Id, dbo.AnalyticalBatchCompositeSampleName(abs.Id) as SampleName, pbs.disc as PrepSampleType, abs.disc as AnalyticalSampleType, an.Name, anbat.Id as AnalyticalBatchId, bsar.*
from AnalyticalBatchSampleAnalyteResult bsar
join AnalyticalBatchSample abs on bsar.AnalyticalBatchSampleId = abs.Id
join Batch anbat on abs.AnalyticalBatchId = anbat.Id
join Batch pbat on pbat.AnalyticalBatchId = anbat.Id
join AssayRequest ar on ar.PrepBatchId = pbat.Id
join SamplePanel sp on ar.SamplePanelId = sp.Id
join Sample s on sp.SampleId = s.Id
join Panel p on sp.panelId = p.Id
join AnalyticalBatchSopAnalyte ansopan on bsar.AnalyticalBatchSopAnalyteId = ansopan.Id
join Analyte an on ansopan.AnalyteId = an.Id
left join PrepBatchSample pbs on abs.PrepBatchSampleId = pbs.Id
where s.LabSampleNr = 123733
-- and abs.disc = 'prepman'
--and pbs.disc = 'man'
--order by p.Name, abs.disc, an.Name
--and an.Name = 'Citral'
order by SampleName, ansopan.AnalystDisplayOrder



select p.Name, an.Name, sagr.*
from SampleAnalyteAggregateResult sagr
join SamplePanel sp on sagr.SamplePanelId = sp.Id
join Sample s on sp.sampleId = s.Id
join Panel p on sp.panelid = p.id
join Analyte an on sagr.AnalyteId = an.Id
where s.LabSampleNr = 120191
order by p.Name, an.Name

------------------------------ Durable Assets

select la.NCTLId, lat.Category, lat.SubCategory, lat.SubSubCategory, lat.Specification, 
la.LastCalibratedOn, la.NextCalibrationOn, la.SerialNr, la.Location, la.Manufacturer,
la.Model, la.Status, 0 as Inactive, caluser.UserName as CalibrationCoordinator,  owner.username as AssetOwner, 
 la.PurchasedOn, la.RetireOn, l.Slug as Lab
from LabAsset la
join LabAssetType lat on la.LabAssetTypeId = lat.Id
join Lab l on lat.LabId = l.Id
left join AspNetUsers caluser on la.CalibrationCoordinatorId = caluser.Id
left join AspNetUsers owner on la.AssetOwnerId = owner.Id
where la.disc = 'dur'
order by l.Slug, lat.Category, lat.SubCategory, lat.SubSubCategory, la.NCTLId


---------------------------- Purchased Assets ----------------------------------------------

select la.NCTLId, la.PurchaseOrder, vend.Name as Vendor, la.Manufacturer, la.PartNumber, lat.Category, lat.SubCategory, lat.SubSubCategory, 
la.StandardSolvent, la.Concentration, la.ConcUoM, la.Quantity, la.QuantityUoM, la.UnitSize, la.UnitSizeUoM, la.LotNumber, la.StorageConditions,
la.StorageLocation, la.ReceivedOn, receivers.UserName as ReceivedBy, la.ExpiresOn, la.Status, la.Notes, l.Slug as Lab
--select *
from LabAsset la
left join LabAssetVendor vend on la.LabAssetVendorId = vend.Id
left join AspNetUsers receivers on la.ReceivedById = receivers.Id
join LabAssetType lat on la.LabAssetTypeId = lat.Id
join Lab l on lat.LabId = l.Id
where la.disc = 'pur'
order by l.Slug, lat.Category, lat.SubCategory, lat.SubSubCategory, la.NCTLId

-------------------------------- Prepared Assets -----------------------------------------------------------------

select la.NCTLId, lat.Category, lat.SubCategory, lat.SubSubCategory, la.Status, l.Slug as Lab
from LabAsset la
join LabAssetType lat on la.LabAssetTypeId = lat.Id
join Lab l on lat.LabId = l.Id
where la.disc = 'prep'
order by l.Slug, lat.Category, lat.SubCategory, lat.SubSubCategory, la.NCTLId


--------------------------------------------- Asset Assignments ----------------------------------------------------

select bsop.Name, bsop.Version, bsop.disc as SopType, sopf.Name as InternalName, sopf.DisplayName, '' as Category, '' as SubCategory, '' as SubSubCategory, l.Slug as Lab
from SopField sopf
join BatchSop bsop on sopf.BatchSopId = bsop.Id
join Lab l on bsop.LabId = l.Id
where sopf.disc = 'asset'
order by l.slug, bsop.Name, bsop.disc, sopf.Name

--------------- from xImports ---------------

select 'PrepSop' as SopType, SopName, Sop, SopVersion, Name As FieldName, DisplayName, LabAssetType as LabAssetType_Obs, '' as Category, '' as SubCategory, '' as SubSubCategory
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where disc = 'asset'
order by SopName, DisplayName

select 'AnalyticalSop' as SopType, SopName, Sop, SopVersion, Name As FieldName, DisplayName, LabAssetType as LabAssetType_Obs, '' as Category, '' as SubCategory, '' as SubSubCategory
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
where disc = 'asset'
order by SopName, DisplayName



----------------------------------- LabAssetVendors ---------------------------------------------------------------------------
select lav.Name, lav.Address1, lav.Address2, lav.City, lav.State, lav.PostalCode, lav.Country, lav.Phone, lav.Fax,
lav.ContactName, lav.Email, lav.Website, lav.Status, l.Slug as Lab
from LabAssetVendor lav
join Lab l on lav.LabId = l.Id
order by l.Slug, lav.Name


select roles.Name, users.UserName
from AspNetUserRoles ur
join AspNetRoles roles on ur.RoleId = roles.Id
join AspNetUsers users on ur.UserId = users.Id
order by roles.Name, users.UserName


--------------------- SopFieldMappings  ---------------------

-- fix category nulls
update [AZXIMPORT].XImport.dbo.[xPrepSopField]
set SubCategory = null
where Trim(SubCategory) = ''

update [AZXIMPORT].XImport.dbo.[xPrepSopField]
set SubSubCategory = null
where Trim(SubSubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xAnalyticalSopField]
set Category = Trim(Category)

update [AZXIMPORT].XImport.[dbo].[xPurchasedReagents2]
set Category = Trim(Category)

update [AZXIMPORT].XImport.[dbo].[xPreparedReagent2]
set Category = Trim(Category)

update [AZXIMPORT].XImport.[dbo].[xDurableAssets2]
set Category = Trim(Category)

update [AZXIMPORT].XImport.[dbo].[xPrepSopField]
set SubCategory = null
where Trim(SubCategory) = ''


update [AZXIMPORT].XImport.[dbo].[xPurchasedReagents2]
set SubCategory = null
where Trim(SubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xPurchasedReagents2]
set SubSubCategory = null
where Trim(SubSubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xPreparedReagent2]
set SubCategory = null
where Trim(SubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xPreparedReagent2]
set SubSubCategory = null
where Trim(SubSubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xDurableAssets2]
set SubCategory = null
where Trim(SubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xDurableAssets2]
set SubCategory = null
where Trim(SubSubCategory) = ''

update [AZXIMPORT].XImport.[dbo].[xDurableAssets2]
set SubCategory = null
where Trim(SubSubCategory) = ''

select bsop.Name, bsop.Sop, bsop.Version, sopf.Name, lat.AssetType, lat.Category, lat.SubCategory, lat.SubSubCategory
from SopField sopf
join BatchSop bsop on sopf.BatchSopId = bsop.Id
left join LabAssetType lat on sopf.LabAssetTypeId = lat.Id
where sopf.disc = 'asset'
order by bsop.Name, bsop.Sop

select bsop.Name, bsop.Sop, bsop.Version, xfield.Name, xfield.Category, xfield.SubCategory, xfield.SubSubCategory
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join NCLimsFeatureLocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join NCLimsFeatureLocal.dbo.LabAssetType lat 
	on Trim(xfield.Category) = Trim(lat.Category)
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))
where lat.Id is null
and xfield.disc = 'asset'


select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join NCLimsFeatureLocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join NCLimsFeatureLocal.dbo.LabAssetType lat 
	on xfield.Category = lat.Category
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))
left join NCLimsFeatureLocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'prep'
and lat.SubCategory is null
and lat.SubSubCategory is null
and (xfield.Excluded is null or xfield.Excluded = 0)

and lat.id is null
and xfield.disc = 'asset'

--------------------------------------------------- Computed Analytes --------------------------

select bsop.Name as SopName, bsop.Sop, compan.Cas as ComputedCas, compan.Name as ComputedName, acoaf.CoAName, compan.Computed
from AnalyticalBatchSopAnalyte sopan
join BatchSop bsop on sopan.AnalyticalBatchSopId = bsop.Id
join Analyte compan on sopan.AnalyteId = compan.Id
join Lab l on bsop.LabId = l.Id
left join AnalyteCoaFormat acoaf on acoaf.AnalyteId = compan.Id and acoaf.LabId = 1001
where l.Slug = 'NCTL'
and bsop.Sop = '106'
order by Sop, compan.Name

--select bsop.Name as SopName, bsop.Sop, compan.Cas as ComputedCas, compan.Name as ComputedName, constan.Cas as ConstitutentCas, constan.Name as ConstituentName
--from ComputedAnalyteConstituent cac
--join AnalyticalBatchSopAnalyte sopan on cac.AnalyticalBatchSopAnalyteId = sopan.Id
--join BatchSop bsop on sopan.AnalyticalBatchSopId = bsop.Id
--join Analyte compan on sopan.AnalyteId = compan.Id
--join Analyte constan on cac.Cas = constan.Cas
--join Lab l on bsop.LabId = l.Id
--where l.Slug = 'NCTL'
--and bsop.Sop = '106'
--order by Sop, compan.Name

--------------------------------------- Legacy PanelAnalytes Analytes -----------------------------------------

select pa.ComputeAggregate, pa.ComputeReplicate, an.cas, an.Name
from panelanalyte pa
join panel p on pa.panelId = p.Id
join lab l on p.labid = l.Id
join analyte an on pa.AnalyteId = an.Id
where p.slug = 'Terps'
and l.slug = 'NCTL'
order by an.name


select  compan.Computed, compan.cas as LimsCas, compan.Name as LimsName
from AnalyticalBatchSopAnalyte sopan
join BatchSop bsop on sopan.AnalyticalBatchSopId = bsop.Id
join Analyte compan on sopan.AnalyteId = compan.Id
join Lab l on bsop.LabId = l.Id
where l.Slug = 'NCTL'
and bsop.Sop = '106'
order by Sop, compan.Name






