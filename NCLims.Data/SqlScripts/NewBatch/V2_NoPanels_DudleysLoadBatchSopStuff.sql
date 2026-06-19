-- For local use with Lims6000QALocal, 
--				prepend all Feature DB tables with Lims6000QALocal . dbo.'
-- For remote use with Azure NCLimsFeature, 
--				prepend all the Feature DB tables with 'AZLIMS6000QA . Lims6000QA . dbo.'  
--				comment out begin trans
--				don't check it back in.

-- For Search and Replace you should have 335 occurrances.

--use Lims6000QALocal

--begin tran

--rollback
--commit

--declare @sop nvarchar(50)
--set @sop = 'OH-POT-03'

--declare @sopVersion nvarchar(50)
--set @sopVersion = '0.04'

print 'Inserts begin'
declare @labid int
set @labid = (select id from Limd6000QALocal.dbo.lab where slug = 'NCTL')

print @labid


--select * from [AZXIMPORT].XImport.dbo.xReason

--/* 

--*/
------------------------- Reasons ---------------------------------------------
--insert into Limd6000QALocal.dbo.Reason (Name, labid, EffectiveOn, Active, deleted)
--select xr.Name, l.Id, '1/1/2000', 1, 0
--from [AZXIMPORT].XImport.dbo.xReason xr
--join Limd6000QALocal.dbo.lab l on xr.labslug = l.slug

--------------------------------------------------------------

------------------------ ManifestSampleTypes -----------------------

insert into Limd6000QALocal.dbo.ManifestSampleType (Name, Slug, LabId, Active, deleted)
select xmfst.name, xmfst.slug, l.id,  1, 0
from [AZXIMPORT].XImport.dbo.xManifestSampleType xmfst
join Limd6000QALocal.dbo.Lab l on xmfst.labslug = l.slug

-----------------------------------------------------------------------

-------------------------- Assays -----------------------------

insert into Limd6000QALocal.dbo.Assay(Name, Labid, Slug, Active, deleted)
select xas.Name, l.Id, xas.Slug, 1, 0
from [AZXIMPORT].XImport.dbo.xAssay xas
join Limd6000QALocal.dbo.Lab l on xas.LabSlug = l.slug

------------------------------- AssayBundles -------------------------------------------
; -- Keep this semicolon
with rankedrows as (
   select xab.Name, xab.Slug, l.Id as LabId, tc.Id as TestCategoryId, row_number() over (partition by xab.slug order by xab.slug) as rn
   from [AZXIMPORT].XImport.dbo.xAssayBundle xab
   join Limd6000QALocal.dbo.Lab l on xab.Lab = l.Slug
   join Limd6000QALocal.dbo.State s on l.StateId = s.Id 
   left join Limd6000QALocal.dbo.TestCategory tc on xab.TestCategory = tc.Name and tc.STateId = s.Id
)
insert into Limd6000QALocal.dbo.AssayBundle (Name, Slug, LabId, TestCategoryId, Active, deleted)
select rr.Name, rr.Slug, rr.LabId, rr.TestCategoryId, 1, 0
from rankedrows rr
where rn = 1

------------------------------- AssayBundleAssay ----------------------------------
insert into Limd6000QALocal.dbo.AssayBundleAssay (AssayId, AssayBundleId)
select ass.Id, ab.Id
from [AZXIMPORT].XImport.dbo.xAssayBundle xab
join Limd6000QALocal.dbo.Lab l on xab.Lab = l.Slug
join Limd6000QALocal.dbo.AssayBundle ab on xab.Slug = ab.Slug and ab.LabId = l.Id
join Limd6000QALocal.dbo.Assay ass on xab.Child = ass.Slug and ass.LabId = l.Id

--------------------------------------- Roles and UserRoles -----------------------------------------

insert into Limd6000QALocal.dbo.AspNetRoles (Name, NormalizedName, ConcurrencyStamp)
select xrole.Name, xrole.NormalizedName, 'b86a1b05-3583-4f8d-a20a-f2d743f16153'
from [AZXIMPORT].XImport.dbo.xRole xrole

insert into Limd6000QALocal.dbo.AspNetUserRoles (UserId, RoleId)
select u.Id, r.Id
from [AZXIMPORT].XImport.dbo.xUserRole xur
join Limd6000QALocal.dbo.AspNetUsers u on lower(xur.UserName) = lower(u.UserName)
join Limd6000QALocal.dbo.AspNetRoles r on lower(xur.Role) = lower(r.Name)
where r.Name = 'Admin'

------------------------------------------- AspNetUserClaims -----------------------------------

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'employee_id', EmployeeId
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'first_name', FirstName
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'last_name', LastName
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'initials', UserInitials
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'active', case Active when 0 then 'false' when 1 then 'true' end
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'active_changed_on', FORMAT(LastActivateDeactivateOn, 'yyyy-MM-dd')
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'metrc_user_key', MetrcUserKey
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select us.Id, 'lab_access', l.Slug
from Limd6000QALocal.dbo.AspNetUsers us 
join Limd6000QALocal.dbo.UserLab ul on ul.AspNetUserId = us.Id
join Limd6000QALocal.dbo.Lab l on ul.LabId = l.Id

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select us.Id, 'default_lab', l.Slug
from Limd6000QALocal.dbo.AspNetUsers us 
join Limd6000QALocal.dbo.UserLab ul on ul.AspNetUserId = us.Id
join Limd6000QALocal.dbo.Lab l on ul.LabId = l.Id
where ul.IsDefault = 1

update Limd6000QALocal.dbo.AspNetUserClaims
set ClaimValue = ''
where ClaimValue is null

----------------------------------------- AspNetRoles -------------------------------------------------------

-------------------------------------------- RoleClaims  -------------------------------------------------------

insert into Limd6000QALocal.dbo.AspNetRoleClaims (RoleId, ClaimType, ClaimValue)
select ro.Id, xrc.ClaimType, xrc.ClaimValue
--select *
from [AZXIMPORT].XImport.dbo.xRoleClaim xrc
join Limd6000QALocal.dbo.AspNetRoles ro on xrc.Role = ro.Name


----------------------------------- UserLabRoles --------------------------------------------------

insert into Limd6000QALocal.dbo.UserLabRole (UserId, LabId, RoleId, GrantedDate, GrantedByUserId, ExpiresDate)
select usr.Id, l.Id, role.Id, xulr.GrantedOn, gusr.Id, '1/1/2099'
--select *
from [AZXIMPORT].XImport.dbo.xUserLabRole xulr
join Limd6000QALocal.dbo.AspNetUsers usr on xulr.UserName = usr.UserName
join Limd6000QALocal.dbo.AspNetUsers gusr on xulr.GrantedBy = gusr.UserName
join Limd6000QALocal.dbo.AspNetRoles role on xulr.Role = role.Name
join Limd6000QALocal.dbo.Lab l on xulr.Lab = l.Slug

--------------------------------- UserLabPermission --------------------------------------------------

insert into Limd6000QALocal.dbo.UserLabPermission (UserId, LabId, PermissionName, GrantedDate, GrantedByUserId, ExpiresDate)
select usr.Id, l.Id, xper.PermissionName, xper.GrantedDate, gusr.Id, xper.ExpiresDate
from [AZXIMPORT].XImport.dbo.xUserLabPermissions xper
join Limd6000QALocal.dbo.AspNetUsers usr on xper.UserName = usr.UserName
join Limd6000QALocal.dbo.AspNetUsers gusr on xper.GrantedBy = gusr.UserName
join Limd6000QALocal.dbo.Lab l on xper.Lab = l.Slug




---------------------------- DBEnum -----------------------------------------------
insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select distinct(xpr.ConcUoM), 'ConcUomPurchaseReagentEnum', l.Id
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr
join Limd6000QALocal.dbo.Lab l on xpr.Lab = l.Slug
where xpr.ConcUoM is not null
and xpr.ConcUoM <> ''


insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select distinct(xpr.QuantityUoM), 'QuantityUoMPurchasedReagent', l.Id
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr
join Limd6000QALocal.dbo.Lab l on xpr.Lab = l.Slug
where xpr.ConcUoM is not null
and xpr.ConcUoM <> ''

insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select distinct(xpr.UnitSizeUoM), 'UnitSizeUoMPurchasedReagent', l.Id
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr
join Limd6000QALocal.dbo.Lab l on xpr.Lab = l.Slug
where xpr.UnitSizeUom is not null
and xpr.UnitSizeUom <> ''

insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select distinct(xpr.StorageConditions), 'StoreConditionsPurchasedReagent', l.Id
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr
join Limd6000QALocal.dbo.Lab l on xpr.Lab = l.Slug
where xpr.StorageConditions is not null
and xpr.StorageConditions <> ''

insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select distinct(xpr.StorageLocation), 'LocationPurchasedReagent', l.Id
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr
join Limd6000QALocal.dbo.Lab l on xpr.Lab = l.Slug
where xpr.StorageLocation is not null
and xpr.StorageLocation <> ''


insert into Limd6000QALocal.dbo.DBEnum (Name, Enum, labId)
select dbe.Name, dbe.Enum, l.Id
from [AZXIMPORT].XImport.dbo.xDBEnum dbe
join Limd6000QALocal.dbo.Lab l on dbe.Lab = l.Slug

---------------------------- LabAssetVendor --------------------------------------------

--insert into Limd6000QALocal.dbo.LabAssetVendor (Name, Address1, Address2, City, State, PostalCode, Country, Phone, Fax, ContactName,
--Email, Website, Status, LabId)
--select vend.Name, vend.Address1, vend.Address2, vend.City, vend.State, vend.PostalCode, vend.Country, vend.Phone, vend.Fax, vend.ContactName,
--vend.Email, vend.Website, vend.Status, l.Id
--from [AZXIMPORT].XImport.dbo.xLabAssetVendor vend
--join  Limd6000QALocal.dbo.Lab l on vend.Lab = l.Slug

insert into Limd6000QALocal.dbo.LabAssetVendor (Name, Status, LabId)
select distinct (xpr.Vendor), 'Approved', 1001
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpr

-----------------------  LabAssetTypes ------------------


insert into Limd6000QALocal.dbo.LabAssetType( Category, SubCategory, SubSubCategory, LabId, EffectiveOn, AssetType, Active, deleted)
select distinct xpur.Category, xpur.SubCategory, xpur.SubSubCategory, l.Id, '1/1/2000', 'PurchasedReagent', 1, 0 
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpur
join Limd6000QALocal.dbo.Lab l on xpur.Lab = l.Slug

insert into Limd6000QALocal.dbo.LabAssetType(Category, SubCategory, SubSubCategory, LabId, EffectiveOn, AssetType, Active, deleted)
select distinct xprep.Category, xprep.SubCategory, xprep.SubSubCategory, l.Id, '1/1/2000', 'PreparedReagent', 1, 0
from [AZXIMPORT].XImport.dbo.xPreparedReagent2 xprep
join Limd6000QALocal.dbo.Lab l on xprep.Lab = l.Slug
order by xprep.Category


insert into  Limd6000QALocal.dbo.LabAssetType(Category, SubCategory, SubSubCategory, LabId, AssetType, EffectiveOn) 
Select distinct xda.Category, xda.SubCategory, xda.SubSubCategory, l.Id, 'DurableAsset', '1/1/2000'
from [AZXIMPORT].XImport.dbo.xDurableAssets2 xda
join Limd6000QALocal.dbo.Lab l on xda.Lab = l.Slug

insert into  Limd6000QALocal.dbo.LabAssetType(Category, SubCategory, SubSubCategory, LabId, AssetType, EffectiveOn) 
Select distinct 'Unassigned', 'Unassigned', 'Unassigned', 1001, 'DurableAsset', '1/1/2000'
from [AZXIMPORT].XImport.dbo.xDurableAssets2 xda


insert into  Limd6000QALocal.dbo.LabAssetType(Category, SubCategory, SubSubCategory, LabId, AssetType, EffectiveOn) 
Select distinct 'Unassigned', 'Unassigned', 'Unassigned', 1003, 'DurableAsset', '1/1/2000'
from [AZXIMPORT].XImport.dbo.xDurableAssets2 xda






------------------------------------- Lab Assets -------------------------------------

insert into Limd6000QALocal.dbo.LabAsset (NCTLId, LabAssetTypeId, disc, PurchaseOrder, Manufacturer, PartNumber, StandardSolvent, Concentration, 
ConcUoM, Quantity, QuantityUoM, UnitSize, UnitSizeUoM, ReceivedOn, ReceivedById, Notes, Status, ExpiresOn, EffectiveOn, LabAssetVendorId,
StorageConditions, StorageLocation, LotNumber)
select xpur.NCTLId, asType.Id, 'pur', xpur.PurchaseOrder, xpur.Manufacturer, xpur.PartNumber,  xpur.StandardSolvent, xpur.Concentration,
xpur.ConcUoM, xpur.Quantity, xpur.QuantityUoM, xpur.UnitSize, xpur.UnitSizeUoM, xpur.DateReceived, nuser.Id, xpur.Notes, xpur.Status, '1/1/3000', '1/1/2000', vend.Id, 
xpur.StorageConditions, xpur.StorageLocation, xpur.LotNumber
--select *
from [AZXIMPORT].XImport.dbo.xPurchasedReagents2 xpur
join Limd6000QALocal.dbo.Lab l on xpur.Lab = l.Slug
join Limd6000QALocal.dbo.LabAssetType asType 
	on asType.Category = xpur.Category
	and (asType.SubCategory = xpur.SubCategory or (asType.SubCategory is null and xpur.SubCategory is null))
	and (asType.SubSubCategory = xpur.SubSubCategory or (asType.SubSubCategory is null and xpur.SubSubCategory is null))
left join Limd6000QALocal.dbo.LabAssetVendor vend on xpur.Vendor = vend.Name
left join Limd6000QALocal.dbo.AspNetUsers nuser on xpur.ReceivedBy = nuser.UserName


insert into Limd6000QALocal.dbo.LabAsset (EffectiveOn, ExpiresOn, LabAssetTypeId, NCTLId, Status, OutOfService, disc, Active, deleted)
select '1/1/2000', xprep.ExpiresOn, asType.Id, xprep.NCTLId, xprep.Status, 0, 'prep', 1, 0
from [AZXIMPORT].XImport.dbo.xPreparedReagent2 xprep
join Limd6000QALocal.dbo.Lab l on xprep.Lab = l.Slug
join Limd6000QALocal.dbo.LabAssetType asType 
	on asType.Category = xprep.Category
	and (asType.SubCategory = xprep.SubCategory or (asType.SubCategory is null and xprep.SubCategory is null))
	and (asType.SubSubCategory = xprep.SubSubCategory or (asType.SubSubCategory is null and xprep.SubSubCategory is null))
  and asType.LabId = l.Id


insert into Limd6000QALocal.dbo.LabAsset (LabAssetTypeId, NCTLId, OutOfService, LastCalibratedOn, NextCalibrationOn, PurchasedOn, 
RetireOn, Location, Manufacturer, Model, SerialNr, CalibrationCoordinatorId, AssetOwnerId, disc, EffectiveOn)
select lat.Id, xdur.NCTLId, 
(case when xdur.Status like '%Out%' then 1 else 0 end), 
xdur.LastCalibratedOn, xdur.NextCalibrationOn, xdur.PurchasedOn, 
xdur.RetirementOn, xdur.Location, xdur.Manufacturer, xdur.Model, xdur.SerialNr, calibrator.Id, owner.Id, 'dur', '1/1/2000'
--select xdur.*
from [AZXIMPORT].XImport.dbo.xDurableAssets2 xdur
join Limd6000QALocal.dbo.Lab l on xdur.Lab = l.Slug
join Limd6000QALocal.dbo.LabAssetType lat 
	on lat.Category = xdur.Category
	and (lat.SubCategory = xdur.SubCategory or (lat.SubCategory is null and xdur.SubCategory is null))
	and (lat.SubSubCategory = xdur.SubSubCategory or ( lat.SubSubCategory is null and xdur.SubSubCategory is null))
	and lat.LabId = l.Id
left join Limd6000QALocal.dbo.AspNetUsers owner on xdur.AssetOwner = owner.UserName
left join Limd6000QALocal.dbo.AspNetUsers calibrator on xdur.CalibrationCoordinator = calibrator.UserName



------------------------------------------- UserLab -------------------------------------------


Declare @michLabId int = (select Id from Limd6000QALocal.dbo.lab where slug = 'NCTLM')
Declare @ohioLabId int = (select Id from Limd6000QALocal.dbo.lab where slug = 'NCTL')
/*
-- Updating Mich AnalystId to Ohio user's id
update lb
set lb.AnalystId = usr.OhioUserId
from Limd6000QALocal.dbo.LabBatch lb 
join (SELECT ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
	FROM Limd6000QALocal.dbo.AspNetUsers mich 
	join Limd6000QALocal.dbo.AspNetUsers ohio on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.AnalystId = usr.MichUserId

-- Updating StatusModifiedBy to Ohio user's id
update lb
set lb.StatusModifiedBy = usr.OhioUserId
from Limd6000QALocal.dbo.LabBatchSamplePanel lb join (SELECT 
    ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
FROM Limd6000QALocal.dbo.AspNetUsers mich 
join Limd6000QALocal.dbo.AspNetUsers ohio 
	on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.StatusModifiedBy = usr.MichUserId

-- Updating ApplicationUserId to Ohio user's id
update rp
set rp.ApplicationUserId = usr.OhioUserId
from Limd6000QALocal.dbo.ReportHistory rp 
join (SELECT ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
	FROM Limd6000QALocal.dbo.AspNetUsers mich 
	join Limd6000QALocal.dbo.AspNetUsers ohio on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on rp.ApplicationUserId = usr.MichUserId

*/
-- for mich users have both mich and ohio account
--Insert into Limd6000QALocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
--Select ohio.Id,@michLabId,1,1,0 
--FROM Limd6000QALocal.dbo.AspNetUsers mich 
--join Limd6000QALocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
--where mich.UserName like '%m@%'

-- for ohio users have both mich and ohio account
Insert into Limd6000QALocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
Select ohio.Id,@ohioLabId,1,1,0 
FROM Limd6000QALocal.dbo.AspNetUsers mich 
join Limd6000QALocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

-- for users have only mich account
--Insert into Limd6000QALocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
--Select mich.Id,@michLabId,0,1,0 
--FROM Limd6000QALocal.dbo.AspNetUsers mich 
--where mich.UserName like '%m@%' 
--and mich.id not in (Select mich.Id
--					FROM Limd6000QALocal.dbo.AspNetUsers mich 
--					join Limd6000QALocal.dbo.AspNetUsers ohio 
--						on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
--					where mich.UserName like '%m@%')

-- for users have ohio account only
Insert into Limd6000QALocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
Select Id,@ohioLabId,1,1,0 
FROM Limd6000QALocal.dbo.AspNetUsers
where UserName not like '%m@%' 
and Id not in (Select ohio.Id 
				FROM Limd6000QALocal.dbo.AspNetUsers mich 
				join Limd6000QALocal.dbo.AspNetUsers ohio 
					on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%')

-- Deleting mich users who has ohio account as well
update mich
set LockoutEnabled = 1, Active = 0
FROM Limd6000QALocal.dbo.AspNetUsers mich 
join Limd6000QALocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

------------------------------------------- ControlSampleSpecification ------------------------------------------

insert into Limd6000QALocal.dbo.ControlSampleSpecification (ControlSampleType, Description, Category, AnalysisType, QCSource, PassCriteria, QCCondition, LabId)
select xcss.ControlSampleType, xcss.Description, xcss.ControlSampleCategory, xcss.ControlSampleAnalysis, xcss.ControlSampleQCSource, xcss.ControlSamplePassCriteria, xcss.QCCondition, 1001
from [AZXIMPORT].XImport.dbo.xControlSampleSpecification xcss



----------------------------------- PrepBatchSop --------------------------------------------------
update Limd6000QALocal.dbo.BatchSop
set sop = '127'
where sop = 'OH-POT-03'


insert into Limd6000QALocal.dbo.BatchSop(Name, Sop, Version, MaxSamplesPerBatch, Labid, disc, 
MaxWeightG, MinWeightG, DefaultDilution, DefaultExtractionVolumeMl, DefaultInjectionVolumeUl,SopGroup, Active, deleted)
select xpbsop.Name, xpbsop.Sop, xpbsop.Version, xpbsop.MaxSamplesPerBatch, l.id, 'prep',
xpbsop.MaxWeightG, xpbsop.MinWeightG, xpbsop.DefaultDilution, xpbsop.DefaultExtractionVolume, xpbsop.DefaultInjectionVolume,
xpbsop.SopGroup, 1, 0
from [AZXIMPORT].XImport.dbo.xPrepBatchSop xpbsop
join Limd6000QALocal.dbo.Lab l on xpbsop.LabSlug = l.slug


insert into Limd6000QALocal.dbo.BatchSop (Name, Sop, Version, InstrumentTypeId, MaxSamplesPerBatch, Labid, disc, Active, deleted,
  SuppressLoqsForComputedAnalytes, RequiresMoistureCorrection, RequiresServingAndContainerResults, ReportPercentType, ConcentrationScaleFactor,
  PercentScaleFactor, AnalysisMethodType, AggregateRollupMethodType, LLoqComparisonType, ULoqComparisonType, ActionLimitComparisonType,
  RollupRsd, SignificantDigits, DecimalFormatType, SopGroup, MeasuredUnits, ReportingUnits, RsaUseNominalValues, AllowPartialAnalyteResults)
select xansop.Name, xansop.Sop, xansop.Version, instType.id, xansop.maxsamplesperbatch, @labid, 'ana', 1, 0,
SuppressLoqsForComputedAnalytes, RequiresMoistureCompensation, RequiresServingAndContainerResults, ReportPercentType, ConcentrationScaleFactor,
PercentScaleFactor, AnalysisMethodType, AggregateRollupMethodType, LLoqComparisonType, ULoqComparisonType, ActionLimitComparisonType,
RollupRsd, SignificantDigits, DecimalFormatType, SopGroup, MeasuredUnits, ReportingUnits, xansop.RsaUseNominalValues, xansop.AllowPartialAnalyteResults
from [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xansop
left join Limd6000QALocal.dbo.InstrumentType instType on xansop.InstrumentType = instType.Name and instType.labid = @labid

----------------------------------- ReagentPrepLogSop ---------------------------------------------------

insert into Limd6000QALocal.dbo.BatchSop (Name, Sop, Version, LabId, disc, Active, deleted, LabAssetTypeId, ExpiryDays, EffectiveOn)
select xsop.Name, xsop.Sop, xsop.Version, l.Id, 'stdprep', 1, 0, lat.Id, xsop.ExpiryDays, xsop.EffectiveOn
from [AZXIMPORT].XImport.dbo.xReagentPrepLogSop xsop
join  Limd6000QALocal.dbo.Lab l on xsop.Lab = l.Slug
join Limd6000QALocal.dbo.LabAssetType lat on lat.LabId = l.Id
where xsop.Category = lat.Category
and (xsop.SubCategory = lat.SubCategory or (xsop.SubCategory is null and lat.SubCategory is null))
and (xsop.SubSubCategory = lat.SubSubCategory or (xsop.SubSubCategory is null and lat.SubSubCategory is null))


-------------------------------- PrepBatchSopAnalyticalBatchSop  --------------------------------------------

insert into Limd6000QALocal.dbo.PrepBatchSopAnalyticalBatchSop
(PrepBatchSopId, AnalyticalBatchSopId, EffectiveOn, Active, deleted)
select pbsop.Id, ansop.Id, xpsopAsop.EffectiveOn, 1, 0
from [AZXIMPORT].XImport.dbo.xPrepBatchSopAnalyticalBatchSop xpsopAsop
join Limd6000QALocal.dbo.BatchSop pbsop on xpsopAsop.PrepSop = pbsop.Sop and pbsop.disc = 'prep'
join Limd6000QALocal.dbo.BatchSop ansop on xpsopAsop.AnalyticalSop = ansop.Sop and ansop.disc = 'ana'

------------------------------------ SopEnumType and SopEnumFields --------------------------------------------

insert into Limd6000QALocal.dbo.SopEnumType (Name)
select distinct EnumName
from [AZXIMPORT].XImport.dbo.xSopEnum

insert into Limd6000QALocal.dbo.SopEnumItem (Name)
select distinct EnumValue
from [AZXIMPORT].XImport.dbo.xSopEnum

insert into Limd6000QALocal.dbo.[SopEnumTypeSopEnumItem] (BatchSopId, SopEnumTypeId, SopEnumItemId, EffectiveOn)
select bsop.id, stype.id, sitem.id, '1/1/2020'
from [AZXIMPORT].XImport.dbo.xSopEnum xse
left join Limd6000QALocal.dbo.BatchSop bsop on xse.sop = bsop.sop and bsop.disc = 'prep'
left join Limd6000QALocal.dbo.SopEnumItem sitem on xse.EnumValue = sitem.Name
left join Limd6000QALocal.dbo.SopEnumType stype on xse.EnumName = stype.Name


----------------------------------- SopFields -----------------------------------------------


select 'Invalid Sop in xPrepSopField:', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.sop not in (select sop from Limd6000QALocal.dbo.BatchSop where labid = @labid and disc = 'prep')


select 'Invalid LabAssetType in xPrepSopField', xfield.LabAssetType, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
left join Limd6000QALocal.dbo.LabAssetType lassType on xfield.LabAssetType = lassType.Category
where lassType.labid = @labid
and lassType.Category is null

select 'Invalid Role in xPrepSopField in xPrepSopField', xfield.Role, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where role.Name is null
and xfield.disc = 'user'

select 'Invalid SopField disc in xPrepSopField', xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.disc not in ('disc', 'role', 'text', 'asset', 'date','colint', 'coltext', 'coldouble', 'sopenum', 'instr')


-- AnalyticalSopField
select 'Invalid Sop in xAnalyticalSopField', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
where xfield.sop not in (select sop from Limd6000QALocal.dbo.BatchSop where labid = @labid and disc = 'ana')


select 'Invalid LabAssetType in xAnalyticalSopField', xfield.LabAssetType, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
left join Limd6000QALocal.dbo.LabAssetType lassType on xfield.LabAssetType = lassType.Category
where lassType.labid = @labid
and lassType.Category is null

select 'Invalid Role in xAnalyticalSopField in xAnalyticalSopField', xfield.Role, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where role.Name is null
and xfield.disc = 'user'

select 'Invalid SopField disc in xAnalyticalSopField', xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
where xfield.disc not in ('disc', 'role', 'text', 'asset', 'date','colint', 'coltext', 'coldouble', 'sopenum')

insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
null, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join Limd6000QALocal.dbo.LabAssetType lat 
	on bsop.LabId = lat.LabId and (xfield.Category = lat.Category or (xfield.Category is null and lat.Category is null))
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))
where bsop.disc = 'prep'
and xfield.disc = 'asset'
and (xfield.Excluded is null or xfield.Excluded = 0)


insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'prep'
and xfield.disc = 'role'
and (xfield.Excluded is null or xfield.Excluded = 0)

insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, InstrumentTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, instype.Id,
null, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
join Limd6000QALocal.dbo.InstrumentType instype
	on bsop.LabId = instype.LabId and (xfield.Category = instype.Name)
where bsop.disc = 'prep'
and xfield.disc = 'instr'
and (xfield.Excluded is null or xfield.Excluded = 0)


insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, null,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join Limd6000QALocal.dbo.LabAssetType lat 
	on bsop.LabId = lat.LabId and (xfield.Category = lat.Category or (xfield.Category is null and lat.Category is null))
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))
left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'prep'
and xfield.disc not in ('instr', 'role', 'asset')
and (xfield.Excluded is null or xfield.Excluded = 0)



--Line 257 (118, 3, 3, TopGrid)
--select 

-- xAnalyticalSopFields

--select * from SopField order by BatchSopId

insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join Limd6000QALocal.dbo.LabAssetType lat 
	on bsop.LabId = lat.LabId and (xfield.Category = lat.Category or (xfield.Category is null and lat.Category is null))
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'ana'
--and lat.SubCategory is null
--and lat.SubSubCategory is null

UPDATE la
SET la.LabAssetTypeId = (select id from Limd6000QALocal.dbo.LabAssetType where Category = 'Unassigned' and LabId = l.Id)
FROM Limd6000QALocal.dbo.LabAsset la
JOIN Limd6000QALocal.dbo.LabAssetType lat ON lat.Id = la.LabAssetTypeId
LEFT JOIN Limd6000QALocal.dbo.SopField sopf ON lat.Id = sopf.LabAssetTypeId
JOIN Limd6000QALocal.dbo.BatchSop bsop ON sopf.BatchSopId = bsop.Id
JOIN Limd6000QALocal.dbo.Lab l ON bsop.LabId = l.Id
Where la.disc = 'asset'

update sopf
set sopf.LabAssetTypeId = (select id from Limd6000QALocal.dbo.LabAssetType where Category = 'Unassigned' and LabId = l.Id)
from Limd6000QALocal.dbo.SopField sopf
join Limd6000QALocal.dbo.BatchSop bsop on sopf.BatchSopId = bsop.Id
join Limd6000QALocal.dbo.Lab l on bsop.labId = l.Id

insert into Limd6000QALocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xReagentssPrepSopField xfield
join Limd6000QALocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join Limd6000QALocal.dbo.LabAssetType lat 
	on bsop.LabId = lat.LabId and (xfield.Category = lat.Category or (xfield.Category is null and lat.Category is null))
	and (xfield.SubCategory = lat.SubCategory or (xfield.SubCategory is null and lat.SubCategory is null))
	and (xfield.SubSubCategory = lat.SubSubCategory or (xfield.SubSubCategory is null and lat.SubSubCategory is null))
left join Limd6000QALocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'stdprep'


--------------------------------------- PrepBatchSopControlSamples ----------------------------------

select 'Invalid Sop in xPrepBatchSopControlSample: ', xfield.sop, xfield.version, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xfield
where xfield.sop not in (select sop from Limd6000QALocal.dbo.BatchSop where labid = @labid and disc = 'prep')

select 'Invalid SopVersion in xPrepBatchSopControlSample: ', xsam.sop, xsam.[version], bsop.sop, bsop.[Version], bsop.Name
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xsam
right join Limd6000QALocal.dbo.BatchSop bsop on xsam.sop = bsop.sop and xsam.[Version] = bsop.[Version]
where bsop.disc = 'prep' and xsam.sop is null and bsop.labid = @labid 

select 'Invalid DupPartner in xPrepBatchSopControlSample: ', xsam.Sop, xsam.TypeName, xsam.DupPartner
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xsam
where xsam.DupPartner is not null
and xsam.DupPartner not in (select typename 
							from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample
							where Sop = xsam.Sop)


insert into Limd6000QALocal.dbo.PrepBatchSopControlSample (
ControlSampleSpecificationId,
SopBatchPositionType, PrepBatchSopId, ControlSampleOrder, disc, QCFactor1, QCFactor2, QCTargetRangeLow, QCTargetRangeHigh, HistoricalDays)
select
csspec.Id,
xscs.SopBatchPositionType,
bsop.Id,
0,
xscs.disc,
xscs.QCFactor1,
xscs.QCFactor2,
xscs.QCTargetRangeLow,
xscs.QCTargetRangeHigh,
xscs.HistoricalDays
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xscs
join Limd6000QALocal.dbo.ControlSampleSpecification csspec on xscs.TypeName = csspec.ControlSampleType
join Limd6000QALocal.dbo.BatchSop bsop on xscs.Sop = bsop.Sop 
join Limd6000QALocal.dbo.Lab l on bsop.LabId = l.Id
where csspec.LabId = l.Id


update  duppbcs
set duppbcs.PartnerSopControlSampleId = partnerbcs.Id
--select duppbcs.Id, dupcspec.ControlSampleType, partnerbcs.Id, partnercspec.ControlSampleType as PartnerType, xscs.DupPartner
--select pbsop.Sop, duppbcs.*
from Limd6000QALocal.dbo.PrepBatchSopControlSample duppbcs
join Limd6000QALocal.dbo.ControlSampleSpecification dupcspec on duppbcs.ControlSampleSpecificationId = dupcspec.Id
left join [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xscs on dupcspec.ControlSampleType = xscs.TypeName


join Limd6000QALocal.dbo.ControlSampleSpecification partnercspec on partnercspec.ControlSampleType = xscs.DupPartner
join Limd6000QALocal.dbo.PrepBatchSopControlSample partnerbcs on partnercspec.Id = partnerbcs.ControlSampleSpecificationId

join Limd6000QALocal.dbo.BatchSop pbsop on duppbcs.PrepBatchSopId = pbsop.Id
where 1 = 1
and duppbcs.PrepBatchSopId = partnerbcs.PrepBatchSopId
and pbsop.Sop = xscs.Sop
and xscs.DupPartner is not null
and duppbcs.disc = 'dupctl'
and pbsop.disc = 'prep'


--declare @labid int
--set @labid = 1001

--------------------------------- AnalyticalBatchSopAnalytes --------------------------------




--insert into Limd6000QALocal.dbo.AnalyticalBatchSopAnalyte (AnalyteId, AnalyticalBatchSopId, Computed, ComputeAggregateAnalyte)
--select an.id, bsop.id, pa.ComputeReplicate, pa.ComputeAggregate
----select l.slug as Lab, p.name as Panel, bsop.Id as SopId, bsop.Name as SopName, an.Id as AnalyteId, an.Name as Analyte
--from Limd6000QALocal.dbo.PanelAnalyte pa
--join Limd6000QALocal.dbo.Analyte an on pa.AnalyteId = an.id
--join Limd6000QALocal.dbo.Panel p on pa.PanelId = p.Id
--join Limd6000QALocal.dbo.Lab l on p.LabId = l.Id
---- join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on p.Name = xsop.Panel Instr(p.Name, xsop.Panel) > 0
--join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on charindex(p.Name, xsop.Panel, 0) > 0
--join Limd6000QALocal.dbo.BatchSop bsop on xsop.sop = bsop.sop
--where bsop.disc = 'ana'
--and bsop.Labid = 1001
--and xsop.Lab = l.Slug
--order by l.slug, p.name, bsop.name, an.name

--- Add Internal Standard Analytes

if not exists (Select Id from Limd6000QALocal.dbo.Analyte where cas = '112-40-3')
begin 
  insert into Limd6000QALocal.dbo.Analyte (Name, Computed, Cas)
  Values ('n-Dodecane', 0, '112-40-3')
end

--insert into Limd6000QALocal.dbo.AnalyticalBatchSopAnalyte (AnalyteId, Computed, ComputeAggregateAnalyte, AnalyticalBatchSopId, IsInternalStandard, WarningStd, ConfidenceStd, TestStd)
--select an.Id, 0, 0, bsop.Id, xis.IsInternalStandard, xis.WarningStd, xis.ConfidenceStd, xis.TestStd
--from [AZXIMPORT].XImport.dbo.xInternalStandard xis
--join Limd6000QALocal.dbo.Analyte an on xis.Cas = an.Cas
--join Limd6000QALocal.dbo.BatchSop bsop on xis.Sop = bsop.sop
--where bsop.disc = 'ana'

insert into Limd6000QALocal.dbo.AnalyticalBatchSopAnalyte (AnalyteId, Computed, ComputeAggregateAnalyte, AnalyticalBatchSopId, IsInternalStandard, WarningStd, ConfidenceStd, TestStd, AnalystDisplayOrder)
select an.Id, xban.Computed, xban.ComputeAgregateAnalyte, bsop.Id, xban.IsInternalStandard, xban.WarningStd, xban.ConfidenceStandard, xban.TestStd, xban.AnalystDisplayOrder
from [AZXIMPORT].XImport.dbo.xAnalyticalBatchSopAnalyte xban
join Limd6000QALocal.dbo.Analyte an on xban.Cas = an.Cas
join Limd6000QALocal.dbo.BatchSop bsop on xban.SopName = bsop.Name and xban.Sop = bsop.Sop and xban.SopVersion = bsop.Version
where bsop.disc = 'ana'






------------------------------------------- ComputedAnalyteConstituents ------------------------------------------------------

--insert into Limd6000QALocal.dbo.ComputedAnalyteConstituent (Cas, Weight, AnalyticalBatchSopAnalyteId)
--select consan.Cas, pac.Weighting, sopan.Id 
----select l.Slug as lab, p.Name as panel, sop.Name, sop.sop, compan.Name as ComputedName, compan.Cas as ComputedCas, consan.Name as ConstituentName, consan.Cas as ConstituentCas
--from Limd6000QALocal.dbo.PanelAnalyteConstituent pac
--join Limd6000QALocal.dbo.PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.Id
--join Limd6000QALocal.dbo.Analyte compan on comppa.AnalyteId = compan.Id
--join Limd6000QALocal.dbo.Panel p on comppa.PanelId = p.Id
--join Limd6000QALocal.dbo.Lab l on p.LabId = l.Id
--join Limd6000QALocal.dbo.AnalyticalBatchSopAnalyte sopan on sopan.AnalyteId = compan.Id
--join Limd6000QALocal.dbo.BatchSop sop on sopan.AnalyticalBatchSopId = sop.Id
--join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on sop.sop = xsop.sop

--join Limd6000QALocal.dbo.PanelAnalyte conspa on pac.ConstituentPanelAnalyteId = conspa.Id
--join Limd6000QALocal.dbo.Analyte consan on conspa.AnalyteId = consan.Id
--where CHARINDEX(p.name, xsop.panel, 0) > 0
--and l.Id = @labid
--order by l.slug, p.Name, compan.name, consan.Name

insert into Limd6000QALocal.dbo.ComputedAnalyteConstituent (Cas, Weight, AnalyticalBatchSopAnalyteId)
select constan.Cas, xcac.Weight, bsopan.Id
from [AZXIMPORT].XImport.dbo.xComputedAnalyteConstituent xcac
join Limd6000QALocal.dbo.Analyte constan on xcac.ConstituentCas = constan.cas
join Limd6000QALocal.dbo.Analyte compan on xcac.AnalyticalBatchSopAnalyteCas = compan.Cas
join Limd6000QALocal.dbo.AnalyticalBatchSopAnalyte bsopan on bsopan.AnalyteId = compan.Id
join Limd6000QALocal.dbo.BatchSop bsop on bsopan.AnalyticalBatchSopId = bsop.Id
where bsop.Name = xcac.SopName
and bsop.Sop = xcac.Sop
and bsop.Version = xcac.SopVersion


------------------------------------- AnalyticalBatchSopControlSamples -------------------

insert into Limd6000QALocal.dbo.AnalyticalBatchSopControlSample (ControlSampleSpecificationId, SopBatchPositionType, EveryNSamples, 
	ControlSampleOrder, AnalyticalBatchSopId, QCFactor1, QCFactor2, QCTargetRangeLow, QCTargetRangeHigh, HistoricalDays)
select csspec.Id, xctl.SopBatchPositionType, xctl.EveryNSamples, 
	xctl.ControlSampleOrder, bsop.id, xctl.QCFactor1, xctl.QCFactor2, xctl.QCTargetRangeLow, xctl.QCTargetRangeHigh, xctl.HistoricalDays
--select xctl.TypeName, csspec.ControlSampleType
from [AZXIMPORT].XImport.dbo.xAnalyticalBatchSopControlSample xctl
join Limd6000QALocal.dbo.ControlSampleSpecification csspec on xctl.TypeName = csspec.ControlSampleType
 join Limd6000QALocal.dbo.BatchSop bsop on xctl.AnalyticalBatchSop = bsop.sop
 where bsop.disc = 'ana'
		   
------------------------- SopAnalysisReviewComponent ----------------------------------------------

select 'Invalid Sop/SopVersion : ',  'SopAnalysisReviewComponent', xSARC.sop, xSARC.sopversion, xSARC.*
from [AZXIMPORT].XImport.dbo.xSopAnalysisReviewComponent xSARC
where not exists (select * from Limd6000QALocal.dbo.BatchSop bs where bs.labid = @labid and bs.disc = 'ana' and bs.sop = xSARC.sop and bs.version = xSARC.sopversion)

insert into Limd6000QALocal.dbo.SopAnalysisReviewComponent (AnalyticalBatchSopId, ComponentName, DisplayName, Parameter, [Collection], EffectiveOn)
select bsop.Id as AnalyticalBatchSopId, xsarc.ComponentName, xsarc.DisplayName, xsarc.Parameter, xSarc.[Collection], xSarc.EffectiveOn
from  [AZXIMPORT].XImport.dbo.xSopAnalysisReviewComponent xsarc
join Limd6000QALocal.dbo.BatchSop bsop on xsarc.Sop = bsop.sop and xsarc.SopVersion = bsop.Version
 and bsop.disc = 'ana'

--select * 
--  from SopAnalysisReviewComponent
--select *
--  from BatchSop bsop
-- where bsop.disc = 'ana'

------------------------------- SopProcedures -----------------------------------------------------
 
insert into Limd6000QALocal.dbo.SopProcedure (ProcedureName, Section, BatchSopId, Active, deleted)
select distinct(xsopp.Name), xsopp.Section, bsop.Id, 1, 0
from  [AZXIMPORT].XImport.[dbo].[xSopProcedureItems] xsopp
join Limd6000QALocal.dbo.BatchSop bsop on xsopp.SopName = bsop.Name and xsopp.Sop = bsop.sop 
where bsop.disc in ('prep', 'stdprep')

----------------------------------- SopProcedureItems  ----------------------------
select 'Invalid Sop in xPrepSopField', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.sop not in (select sop 
						from Limd6000QALocal.dbo.BatchSop 
						where labid = @labid 
						and disc in ('prep', 'stdprep'))


insert into Limd6000QALocal.dbo.SopProcedureItem ([Order], ItemNumber, IndentLevel, [Text], SopProcedureId, Active, deleted)
select xsopp.[Order], xsopp.ItemNumber, xsopp.IndentLevel, xsopp.Item, sopp.Id, 1, 0
from [AZXIMPORT].XImport.[dbo].[xSopProcedureItems] xsopp
join  Limd6000QALocal.dbo.BatchSop bsop on xsopp.SopName = bsop.Name and xsopp.sop = bsop.sop 
join Limd6000QALocal.dbo.SopProcedure sopp on bsop.Id = sopp.BatchSopId

-------------------------------------- TableColumnSopField ----------------------------------------------------------------------------------
--insert into SopField (
--EffectiveOn, [Name], disc, TableName, [Column], DisplayName, ReadOnly, Required, Row, Section,
--MaxValueMessage, MinValueMessage, RegexMessage, RequiredMessage, MaxDoubleValue, MinDoubleValue, MaxLength, MinLength, VmPropertyName, BatchSopId,
--MinIntValue, MaxIntValue, Precision, Active, deleted)
--select '1/1/2000', xf.[Name], xf.disc, xf.TableName, xf.[column], xf.displayname, xf.readonly, xf.required, 0, xf.section, 
--xf.MaxValueMessage, xf.minvaluemessage, xf.regexmessage, xf.requiredmessage, xf.maxdoublevalue, xf.mindoublevalue,  xf.maxlength, xf.minlength, xf.vmpropertyname, bsop.Id,
--xf.MinInt, xf.MaxInt, xf.Precision, 1, 0
--from [AZXIMPORT].XImport.[dbo].xTableColumnSopField xf
--join  BatchSop bsop on xf.sop = bsop.sop

---------------------- ManifestSampleTypeBatchSop  ------------------------

insert into Limd6000QALocal.dbo.ManifestSampleTypePrepBatchSop (ManifestSampleTypeId, AssayId, PrepBatchSopId, EffectiveOn, Active, deleted)
select mst.id, ass.id, bsop.id, '1/1/2000', 1, 0
--select *
from [AZXIMPORT].XImport.dbo.xManifestSampleTypeBatchSop xmstp
join Limd6000QALocal.dbo.Lab l on xmstp.labslug = l.slug
join Limd6000QALocal.dbo.ManifestSampleType mst on xmstp.SampleTypeSlug = mst.Slug
join Limd6000QALocal.dbo.Assay ass on xmstp.AssaySlug = ass.Slug and ass.LabId = l.Id
join Limd6000QALocal.dbo.BatchSop bsop on xmstp.BatchSop = bsop.sop
and bsop.disc = 'prep'

-------------------------------------- SampleAssays -----------------------------------------------------------

insert into Limd6000QALocal.dbo.SampleAssay (SampleId, PrepBatchSopId, AnalyticalBatchSopId, AssayId, TestCategoryId, PassFailComplete)
select distinct xsas.SampleId, xsas.PrepBatchSopId, xsas.AnalyticalSopId, ass.Id, xsas.TestCategoryId, 4
from [AZXIMPORT].XImport.dbo.xSampleAssay1 xsas
join Limd6000QALocal.dbo.Lab l on xsas.LabSlug = l.Slug
join Limd6000QALocal.dbo.Assay ass on ass.Slug = xsas.AssaySlug and ass.LabId = l.Id

update s
set ManifestSampleTypeId = mst.Id
--select s.Id, mst.Name
from [AZXIMPORT].XImport.dbo.xSampleAssay1 xas
join Limd6000QALocal.dbo.Lab l on xas.LabSlug = l.Slug
join Limd6000QALocal.dbo.Sample s on xas.SampleId = s.Id
join Limd6000QALocal.dbo.ManifestSampleType mst on xas.ManifestSampleType = mst.Name and mst.LabId = l.Id

------------------------------------- AssayRequests --------------------------------------

insert into Limd6000QALocal.dbo.AssayRequest (Dilution, ExtractionVolumeMl, ManifestSampleTypeId, Neededby, NominalWeightG, NumberOfReplicates, FromManifest, Rush, SampleAssayId)
select 1, 1, s.ManifestSampleTypeId, '10/3/2025', .2, 1, 1, 0, sa.Id
from Limd6000QALocal.dbo.SampleAssay sa
join Limd6000QALocal.dbo.Sample s on sa.SampleId = s.Id;

--------------------------------------- FileParser ----------------------------------------------------
insert into Limd6000QALocal.dbo.FileParser(Version, FileType, FieldDelimiter, InstrumentTypeId, SampleMultiplicity)
select xfp.Version, xfp.FileType, xfp.FieldDelimiter, it.Id, xfp.SampleMultiplicity
from [AZXIMPORT].XImport.dbo.xFileParser xfp
join Limd6000QALocal.dbo.InstrumentType it on xfp.InstrumentTypeName = it.Name
join Limd6000QALocal.dbo.Lab l on it.LabId = l.Id
where l.slug = xfp.Lab

--------------------------------------- FileParserField -------------------------------------------------------
insert into Limd6000QALocal.dbo.FileParserField 
(FieldName, Required, FileVersionSignal, BindingProperty, Minimum, Maximum, DefaultValue, 
UseDefaultIfNoParse, NotApplicableSignal, RegexFormat, DataFileLevel, FileParserId, SectionOrTableName, disc)
select xfp.FieldName, xfp.Required, xfp.FileVersionSignal, xfp.BindingProperty, xfp.Minimum, xfp.Maximum, xfp.DefaultValue,
xfp.UseDefaultIfNoParse, xfp.NotApplicableSignal, xfp.RegexFormat, xfp.DataFileLevel, fp.Id, xfp.SectionOrTableName, xfp.disc
from [AZXIMPORT].XImport.dbo.xFileParserField xfp
join Limd6000QALocal.dbo.InstrumentType it on xfp.InstrumentTypeName = it.Name 
join Limd6000QALocal.dbo.Lab l on it.labid = l.id
join Limd6000QALocal.dbo.FileParser fp on fp.InstrumentTypeId = it.Id
where l.slug = xfp.lab

-------------------------------------  Instruments -------------------------------------------

insert into Limd6000QALocal.dbo.Instrument (Name, InstrumentTypeId)
select xin.InstrumentName, it.Id
from [AZXIMPORT].XImport.dbo.xInstrument xin
join Limd6000QALocal.dbo.InstrumentType it on xin.InstrumentType = it.Name 
join Limd6000QALocal.dbo.Lab l on it.LabId = l.id
where l.slug = xin.Lab

-------------------------------------------- NavMenu ------------------------------------------

insert into Limd6000QALocal.dbo.[NavMenuItem] (MenuKey, [Name], Slug, Url, UrlArgs, Icon, [Order], LabId, ParentItemId,
SpecialProcessingMethod, SpecialProcessingArgs, PageTitle)
select xnmi.MenuKey, Trim(xnmi.Name), xnmi.Slug, xnmi.Url, xnmi. UrlArgs, xnmi.Icon, xnmi.[Order], l.Id, null, xnmi.SpecialProcessingMethod, xnmi.SpecialProcessingArgs, xnmi.PageTitle
from [AZXIMPORT].XImport.dbo.xNavMenuItems xnmi
join Limd6000QALocal.dbo.Lab l on xnmi.Lab = l.Slug

select * from Limd6000QALocal.dbo.[NavMenuItem]
update nmi
set nmi.ParentItemId = parentnmi.Id
--select xnmi.Name, xnmi.Slug, nmi.Name, nmi.Slug, parentnmi.Slug
from [AZXIMPORT].XImport.dbo.xNavMenuItems xnmi 
join Limd6000QALocal.dbo.[NavMenuItem] nmi on nmi.Slug = xnmi.Slug and xnmi.MenuKey = nmi.MenuKey
left join Limd6000QALocal.dbo.[NavMenuItem] parentnmi on parentnmi.Slug = xnmi.ParentSlug and parentnmi.MenuKey = nmi.MenuKey
join Limd6000QALocal.dbo.Lab l on xnmi.Lab = l.Slug
where xnmi.ParentSlug is not null
and nmi.LabId = parentnmi.LabId

----------------------------- InstrumentTypeAnalytes -----------------------------------------

insert into Limd6000QALocal.dbo.Analyte (Name, Computed, Cas)
select 'n-Nonane', 0, '111-84-2'
where not exists (select * from Limd6000QALocal.dbo.Analyte where cas = '111-84-2')

insert into Limd6000QALocal.dbo.InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias)
select 
(select id from Limd6000QALocal.dbo.Analyte where Name = 'n-Nonane'),
(select id from Limd6000QALocal.dbo.InstrumentType it
   where it.Name = 'Shimadzu GCMS'
   and it.LabId = 1001),
'n-Nonane'
where not exists (select ita.* from Limd6000QALocal.dbo.InstrumentTypeAnalyte ita
				join Limd6000QALocal.dbo.InstrumentType it on ita.InstrumentTypeId = it.Id
				join Limd6000QALocal.dbo.Analyte an on ita.AnalyteId = an.Id
				where it.Name = 'Shimadzu GCMS'
				and an.Name = 'n-Nonane'
				and it.LabId = 1001)

insert into Limd6000QALocal.dbo.InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias)
select 
(select id from Limd6000QALocal.dbo.Analyte where Name = 'n-Dodecane'),
(select id from Limd6000QALocal.dbo.InstrumentType it
   where it.Name = 'Shimadzu GCMS'
   and it.LabId = 1001),
'n-Dodecane'
where not exists (select ita.* from Limd6000QALocal.dbo.InstrumentTypeAnalyte ita
				join Limd6000QALocal.dbo.InstrumentType it on ita.InstrumentTypeId = it.Id
				join Limd6000QALocal.dbo.Analyte an on ita.AnalyteId = an.Id
				where it.Name = 'Shimadzu GCMS'
				and an.Name = 'n-Dodecane'
				and it.LabId = 1001)


update ita
set AnalyteAlias = 'Sabinene Hydrate'
from Limd6000QALocal.dbo.InstrumentTypeAnalyte ita
join Limd6000QALocal.dbo.InstrumentType it on ita.InstrumentTypeId = it.Id
join Limd6000QALocal.dbo.Analyte an on ita.AnalyteId = an.Id
where it.Name = 'Shimadzu GCMS'
and an.Name = 'Sabinene Hydrate'
and it.LabId = 1001

-------------------------------------------- ControlSampleAnalyteSopSpecification --------------------------------
insert into Limd6000QALocal.dbo.ControlSampleAnalyteSopSpecification (AnalyteId, ExpectedRecovery, QCType, AnalyticalBatchSopControlSampleId, disc)
select an.Id, xanspec.ExpectedRecovery, xanspec.QCType, sopctlsam.Id, 'ana'
--select xanspec.Sop, bsop.Name, xanspec.ControlSampleType, xanspec.Analyte, xanspec.ExpectedRecovery
from [AZXIMPORT].XImport.dbo.xControlSampleAnalyteSopSpecification xanspec
join Limd6000QALocal.dbo.BatchSop bsop on xanspec.Sop = bsop.Sop
join Limd6000QALocal.dbo.ControlSampleSpecification ctlspec on xanspec.ControlSampleType = ctlSpec.ControlSampleType
join Limd6000QALocal.dbo.AnalyticalBatchSopControlSample sopctlsam 
	on sopctlsam.AnalyticalBatchSopId = bsop.Id 
	and sopctlsam.ControlSampleSpecificationId = ctlspec.Id
join Limd6000QALocal.dbo.Analyte an on xanspec.Analyte = an.Name
join Limd6000QALocal.dbo.Lab l on bsop.LabId = l.Id
where l.Id = @labId
--order by xanspec.Sop, xanspec.ControlSampleType, xanspec.Analyte

insert into Limd6000QALocal.dbo.ControlSampleAnalyteSopSpecification (AnalyteId, ExpectedRecovery, QCType, PrepBatchSopControlSampleId, disc)
--select an.Id, xanspec.ExpectedRecovery, xanspec.QCType, sopctlsam.Id, 'prep'
select xanspec.Sop, bsop.Name, xanspec.ControlSampleType, xanspec.Analyte, xanspec.ExpectedRecovery
from [AZXIMPORT].XImport.dbo.xControlSampleAnalyteSopSpecification xanspec
join Limd6000QALocal.dbo.BatchSop bsop on xanspec.Sop = bsop.Sop
join Limd6000QALocal.dbo.ControlSampleSpecification ctlspec on xanspec.ControlSampleType = ctlSpec.ControlSampleType
join Limd6000QALocal.dbo.PrepBatchSopControlSample sopctlsam 
	on sopctlsam.PrepBatchSopId = bsop.Id 
	and sopctlsam.ControlSampleSpecificationId = ctlspec.Id
join Limd6000QALocal.dbo.Analyte an on xanspec.Analyte = an.Name
join Limd6000QALocal.dbo.Lab l on bsop.LabId = l.Id
where l.Id = @labid
--order by xanspec.Sop, xanspec.ControlSampleType, xanspec.Analyte

-------------------------------------------- Instrument Type Updates ------------------------------------------------------
Update Limd6000QALocal.dbo.InstrumentType
set PeakAreaSaturationThreshold = 50000
where LabId = @labId
and Name = 'Shimadzu GCMS'

-------------------------------------------- DefaultManifestSampleType ------------------------------------------------------
insert into Limd6000QALocal.dbo.DefaultManifestSampleType (
 ManifestSampleTypeId,
 LabId,
 AnalyteId,
 ItemCategoryId,
 ItemTypeId,
 ClientLicenseCategoryId,
 ClientLicenseTypeId,
 TestCategoryId,
 PotencyCategoryId,
 Inhaled,
 Solvent,
 Retest,
 Active,
 Deleted,
 EffectiveOn
)
select
mst.Id,
l.Id,
(select top 1 Id from Limd6000QALocal.dbo.Analyte),
(select _ic.id
   from Limd6000QALocal.dbo.ItemCategory _ic
   join Limd6000QALocal.dbo.ItemType _it on _ic.ItemTypeId = _it.Id and _it.StateId = s.Id
   where _ic.Name = xmst.ItemCategory) as ItemCategoryId,
it.Id ,
(select _clc.Id
   from Limd6000QALocal.dbo.ClientLicenseCategory _clc
   join  Limd6000QALocal.dbo.ClientLicenseType _clt on _clt.ClientLicenseCategoryId = _clt.Id and _clt.StateId = s.Id
   where _clc.Name = xmst.LicenseCategory) as ClientLicenseCategoryId,
CLT.Id,
TC.Id,
PC.Id,
(CASE WHEN xmst.Inhalation = 'INHALED' THEN 1 WHEN xmst.Inhalation = 'NON-INHALED' THEN 0 ELSE NULL END),
(CASE WHEN xmst.Solvent = 'SOLVENT' THEN 1 WHEN xmst.Solvent = 'NON-SOLVENT' THEN 0 ELSE NULL END),
(CASE WHEN xmst.Retest = 'RETEST' THEN 1 ELSE 0 END),
1,
0,
'1/1/2000'
from [AZXIMPORT].XImport.dbo.xDefaultManifestSampleType xmst
join Limd6000QALocal.dbo.ManifestSampleType mst on xmst.Slug = mst.Slug
join Limd6000QALocal.dbo.Lab l on xmst.Lab = l.slug
join Limd6000QALocal.dbo.State s on l.StateId = s.Id
left join Limd6000QALocal.dbo.ItemType IT on xmst.ItemType = IT.Name and It.StateId = s.Id
left join Limd6000QALocal.dbo.ClientLicenseType CLT on xmst.LicenseType = CLT.Name and CLT.StateId = s.Id
left join Limd6000QALocal.dbo.TestCategory TC on xmst.TestCategory = TC.Name and TC.StateId = s.Id
left join Limd6000QALocal.dbo.PotencyCategory PC on xmst.PotencyCategory = PC.Name and PC.StateId = s.Id
where l.Id=@labid

--------------------------- ItemCategory | 'Plant Material Tier I (THC <23%)' | Set Active --------------------------------

update Limd6000QALocal.dbo.ItemCategory 
set Active = 1
where Name='Plant Material Tier I (THC <23%)'

--------------------------- ItemCategory | 'Plant Material Tier II (THC > 23%)' | Set Active --------------------------------

update Limd6000QALocal.dbo.ItemCategory 
set Active = 1
where Name='Plant Material Tier II (THC > 23%)'

-----------------------------------------------------------------------------------------------------------------------------

------------------------------------------- AspNetUserClaims -----------------------------------

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'employee_id', EmployeeId
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'first_name', FirstName
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'last_name', LastName
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'initials', UserInitials
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'active', case Active when 0 then 'false' when 1 then 'true' end
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'active_changed_on', FORMAT(LastActivateDeactivateOn, 'yyyy-MM-dd')
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select Id, 'metrc_user_key', MetrcUserKey
from Limd6000QALocal.dbo.AspNetUsers

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select us.Id, 'lab_access', l.Slug
from Limd6000QALocal.dbo.AspNetUsers us 
join Limd6000QALocal.dbo.UserLab ul on ul.AspNetUserId = us.Id
join Limd6000QALocal.dbo.Lab l on ul.LabId = l.Id

Insert into Limd6000QALocal.dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
select us.Id, 'default_lab', l.Slug
from Limd6000QALocal.dbo.AspNetUsers us 
join Limd6000QALocal.dbo.UserLab ul on ul.AspNetUserId = us.Id
join Limd6000QALocal.dbo.Lab l on ul.LabId = l.Id
where ul.IsDefault = 1

update Limd6000QALocal.dbo.AspNetUserClaims
set ClaimValue = ''
where ClaimValue is null

----------------------------------------------------------------- Fix to Erroneous CAS numbers -------------------------------------

-- Phellandrene/Carene
update Limd6000QALocal.dbo.Analyte
set cas = '4221-98-1+498-15-7'
where cas = '4221-98-1+469-61-4'

update Limd6000QALocal.dbo.Analyte
set name = 'cis-Sabinene Hydrate'
where cas = '15537-55-0'

-- Menthol
update Limd6000QALocal.dbo.Analyte
set cas = '89-79-1'
where cas = '89-79-2'

------------------------------ ReferenceStandardCompound ------------------------------------------


insert into Limd6000QALocal.dbo.ReferenceStandardCompound(LabAssetTypeId, AnalyteId, NominalConcentration, MixturePercent, StandardCas, StandardName)
select lat.Id, an.Id, xref.NominalConcentratin, xref.MixturePercent, xref.Stdcas, xref.StdName
from [AZXIMPORT].XImport.dbo.xReferenceCompounds xref
join Limd6000QALocal.dbo.LabAssetType lat on xref.Category = lat.Category and xref.SubCategory = lat.SubCategory and xref.SubSubCategory = lat.SubSubCategory
join Limd6000QALocal.dbo.Analyte an on xref.TargetCas = an.cas
join Limd6000QALocal.dbo.Lab l on l.Slug = xref.Lab

update lat
set lat.ReferenceStandard = 1
from Limd6000QALocal.dbo.LabAssetType lat
where exists (select Id from Limd6000QALocal.dbo.ReferenceStandardCompound where LabAssetTypeId = lat.Id)
and lat.AssetType = 'PurchasedReagent'

insert into Limd6000QALocal.dbo.ReferenceStandardConcentration (PurchasedReagentLabAssetId, ReferenceStandardCompoundId)
select lat.Id, rscomp.Id
--select latt.Category, latt.SubCategory, latt.SubSubCategory, rscomp.StandardCas, rscomp.StandardName, an.Name as TargetName, lat.NCTLId
from Limd6000QALocal.dbo.ReferenceStandardCompound rscomp
join Limd6000QALocal.dbo.LabAssetType latt on rscomp.LabAssetTypeId = latt.Id
join Limd6000QALocal.dbo.LabAsset lat on lat.LabAssetTypeId = latt.Id
join Limd6000QALocal.dbo.Analyte an on rscomp.AnalyteId = an.Id

 
--rollback
--commit