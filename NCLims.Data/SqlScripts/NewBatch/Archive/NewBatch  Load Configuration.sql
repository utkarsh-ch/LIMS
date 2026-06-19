-- For local use with NCLimsFeatureLocal, 
--				prepend all Feature DB tables with 'NCLimsFeatureLocal . dbo.'
-- For remote use with Azure NCLimsFeature, 
--				prepend all the Feature DB tables with 'AZLIMSFEATURE . NCLimsFeature . dbo.'  
--				comment out begin trans
--				don't check it back in.

-- For Search and REplace you should have 144 occurrances.

use NCLimsFeatureLocal

begin tran

declare @sop nvarchar(50)
set @sop = 'OH-POT-03'

declare @sopVersion nvarchar(50)
set @sopVersion = '0.04'

print 'Inserts begin'
declare @labid int
set @labid = (select id from NCLimsFeatureLocal.dbo.lab where slug = 'NCTL')

print @labid


select * from [AZXIMPORT].XImport.dbo.xReason

/*

*/
----------------------- Reasons ---------------------------------------------
insert into NCLimsFeatureLocal.dbo.Reason (Name, labid, EffectiveOn, Active, deleted)
select xr.Name, l.Id, '1/1/2000', 1, 0
from [AZXIMPORT].XImport.dbo.xReason xr
join NCLimsFeatureLocal.dbo.lab l on xr.labslug = l.slug

--------------------------------------------------------------

------------------------ ManifestSampleTypes -----------------------

insert into NCLimsFeatureLocal.dbo.ManifestSampleType (Name, Slug, LabId, Active, deleted)
select xmfst.name, xmfst.slug, l.id,  1, 0
from [AZXIMPORT].XImport.dbo.xManifestSampleType xmfst
join NCLimsFeatureLocal.dbo.Lab l on xmfst.labslug = l.slug

-----------------------------------------------------------------------

-------------------------- PanelGroups -----------------------------

insert into NCLimsFeatureLocal.dbo.PanelGroup (Name, Labid, Active, deleted)
select xpg.name, 
(select id from NCLimsFeatureLocal.dbo.lab where slug = xpg.LabSlug),
1, 
0
from [AZXIMPORT].XImport.dbo.xPanelGroup xpg

-----------------------  LabAssetTypes -------------------

insert into NCLimsFeatureLocal.dbo.LabAssetType(Name, LabId, EffectiveOn, AssetType, Active, deleted)
select distinct(xpur.AssetTypeName), @labId, '1/1/2000', 'PurchasedReagent', 1, 0
from [AZXIMPORT].XImport.dbo.xPurchasedReagent xpur
where xpur.AssetTypeName is not null
or xpur.AssetTypeName <> ''

insert into NCLimsFeatureLocal.dbo.LabAssetType(Name, LabId, EffectiveOn, AssetType, Active, deleted)
select distinct(xprep.AssetTypeName), @labId, '1/1/2000', 'PreparedReagent', 1, 0
from [AZXIMPORT].XImport.dbo.xPreparedReagent xprep
where xprep.AssetTypeName is not null
or xprep.AssetTypeName <> ''



insert into NCLimsFeatureLocal.dbo.LabAssetType(Name, LabId, EffectiveOn, AssetType, Active, deleted)
select distinct(xdur.AssetTypeName), @labId, '1/1/2000', 'DurableAsset', 1, 0
from [AZXIMPORT].XImport.dbo.xDurableAsset xdur
where xdur.AssetTypeName is not null
or xdur.AssetTypeName <> ''



------------------------------------- Lab Assets -------------------------------------

insert into NCLimsFeatureLocal.dbo.LabAsset (EffectiveOn, ExpiresOn, LabAssetTypeId, NCTLId, Consumed, OutOfService, disc, Active, deleted)
select '1/1/2000', xpur.ExpiresOn, asType.Id, xpur.NCTLId, 0, 0, 'pur', 1, 0
from [AZXIMPORT].XImport.dbo.xPurchasedReagent xpur
join NCLimsFeatureLocal.dbo.LabAssetType asType on xpur.AssetTypeName = asType.Name and asType.Labid = @labid
where xpur.AssetTypeName is not null
or xpur.AssetTypeName <> ''

insert into NCLimsFeatureLocal.dbo.LabAsset (EffectiveOn, ExpiresOn, LabAssetTypeId, NCTLId, Consumed, OutOfService, disc, Active, deleted)
select '1/1/2000', xprep.ExpiresOn, asType.Id, xprep.NCTLId, 0, 0, 'prep', 1, 0
from [AZXIMPORT].XImport.dbo.xPreparedReagent xprep
join NCLimsFeatureLocal.dbo.LabAssetType asType on xprep.AssetTypeName = asType.Name and asType.Labid = @labid
where xprep.AssetTypeName is not null
or xprep.AssetTypeName <> ''

insert into NCLimsFeatureLocal.dbo.LabAsset (EffectiveOn, LabAssetTypeId, NCTLId, Consumed, OutOfService, disc, Active, deleted)
select '1/1/2000', asType.Id, xdur.NCTLId, 0, 0, 'dur', 1, 0
from [AZXIMPORT].XImport.dbo.xDurableAsset xdur 
join NCLimsFeatureLocal.dbo.LabAssetType asType on xdur.AssetTypeName = asType.Name and asType.Labid = @labid
where xdur.AssetTypeName is not null
or xdur.AssetTypeName <> ''


--------------------------------------- Roles and UserRoles -----------------------------------------
insert into NCLimsFeatureLocal.dbo.AspNetRoles (Name, NormalizedName, ConcurrencyStamp)
select distinct(xPrepSop.Role), upper(xPrepSop.Role), 'B21FE88B-FC4F-4B6D-BBAA-99CDEE4E514D'
from [AZXIMPORT].XImport.dbo.xPrepSopField xPrepSop

insert into NCLimsFeatureLocal.dbo.AspNetRoles (Name, NormalizedName, ConcurrencyStamp)
select 'Admin', 'ADMIN', 'B21FE88B-FC4F-4B6D-BBAA-99CDEE4E514D';

insert into NCLimsFeatureLocal.dbo.AspNetUserRoles (UserId, RoleId)
select u.Id, r.Id
from [AZXIMPORT].XImport.dbo.xUserRole xur
join NCLimsFeatureLocal.dbo.AspNetUsers u on lower(xur.UserName) = lower(u.UserName)
join NCLimsFeatureLocal.dbo.AspNetRoles r on lower(xur.Role) = lower(r.Name)



------------------------------------------- UserLab -------------------------------------------


Declare @michLabId int = (select Id from NCLimsFeatureLocal.dbo.lab where slug = 'NCTLM')
Declare @ohioLabId int = (select Id from NCLimsFeatureLocal.dbo.lab where slug = 'NCTL')
/*
-- Updating Mich AnalystId to Ohio user's id
update lb
set lb.AnalystId = usr.OhioUserId
from NCLimsFeatureLocal.dbo.LabBatch lb 
join (SELECT ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
	FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
	join NCLimsFeatureLocal.dbo.AspNetUsers ohio on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.AnalystId = usr.MichUserId

-- Updating StatusModifiedBy to Ohio user's id
update lb
set lb.StatusModifiedBy = usr.OhioUserId
from NCLimsFeatureLocal.dbo.LabBatchSamplePanel lb join (SELECT 
    ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
join NCLimsFeatureLocal.dbo.AspNetUsers ohio 
	on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.StatusModifiedBy = usr.MichUserId

-- Updating ApplicationUserId to Ohio user's id
update rp
set rp.ApplicationUserId = usr.OhioUserId
from NCLimsFeatureLocal.dbo.ReportHistory rp 
join (SELECT ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
	FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
	join NCLimsFeatureLocal.dbo.AspNetUsers ohio on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on rp.ApplicationUserId = usr.MichUserId

*/
-- for mich users have both mich and ohio account
--Insert into NCLimsFeatureLocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
--Select ohio.Id,@michLabId,1,1,0 
--FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
--join NCLimsFeatureLocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
--where mich.UserName like '%m@%'

-- for ohio users have both mich and ohio account
Insert into NCLimsFeatureLocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
Select ohio.Id,@ohioLabId,1,1,0 
FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
join NCLimsFeatureLocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

-- for users have only mich account
--Insert into NCLimsFeatureLocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
--Select mich.Id,@michLabId,0,1,0 
--FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
--where mich.UserName like '%m@%' 
--and mich.id not in (Select mich.Id
--					FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
--					join NCLimsFeatureLocal.dbo.AspNetUsers ohio 
--						on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
--					where mich.UserName like '%m@%')

-- for users have ohio account only
Insert into NCLimsFeatureLocal.dbo.UserLab (AspNetUserId, LabId, IsDefault, Active, Deleted)
Select Id,@ohioLabId,1,1,0 
FROM NCLimsFeatureLocal.dbo.AspNetUsers
where UserName not like '%m@%' 
and Id not in (Select ohio.Id 
				FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
				join NCLimsFeatureLocal.dbo.AspNetUsers ohio 
					on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%')

-- Deleting mich users who has ohio account as well
update mich
set LockoutEnabled = 1, Active = 0
FROM NCLimsFeatureLocal.dbo.AspNetUsers mich 
join NCLimsFeatureLocal.dbo.AspNetUsers ohio on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'


----------------------------------- PrepBatchSop --------------------------------------------------
update NCLimsFeatureLocal.dbo.BatchSop
set sop = '127'
where sop = 'OH-POT-03'


insert into NCLimsFeatureLocal.dbo.BatchSop(Name, Sop, Version, MaxSamplesPerBatch, Labid, disc, 
MaxWeightG, MinWeightG, DefaultDilution, DefaultExtractionVolumeMl, DefaultInjectionVolumeUl,SopGroup, Active, deleted)
select xpbsop.Name, xpbsop.Sop, xpbsop.Version, xpbsop.MaxSamplesPerBatch, l.id, 'prep',
xpbsop.MaxWeightG, xpbsop.MinWeightG, xpbsop.DefaultDilution, xpbsop.DefaultExtractionVolume, xpbsop.DefaultInjectionVolume,
xpbsop.SopGroup, 1, 0
from [AZXIMPORT].XImport.dbo.xPrepBatchSop xpbsop
join NCLimsFeatureLocal.dbo.Lab l on xpbsop.LabSlug = l.slug


insert into NCLimsFeatureLocal.dbo.BatchSop (Name, Sop, Version, InstrumentTypeId, MaxSamplesPerBatch, Labid, disc, Active, deleted,
  SuppressLoqsForComputedAnalytes, RequiresMoistureCorrection, RequiresServingAndContainerResults, ReportPercentType, ConcentrationScaleFactor,
  PercentScaleFactor, AnalysisMethodType, AggregateRollupMethodType, LLoqComparisonType, ULoqComparisonType, ActionLimitComparisonType,
  RollupRsd, SignificantDigits, DecimalFormatType, SopGroup, MeasuredUnits, ReportingUnits)
select xansop.Name, xansop.Sop, xansop.Version, instType.id, xansop.maxsamplesperbatch, @labid, 'ana', 1, 0,
SuppressLoqsForComputedAnalytes, RequiresMoistureCompensation, RequiresServingAndContainerResults, ReportPercentType, ConcentrationScaleFactor,
PercentScaleFactor, AnalysisMethodType, AggregateRollupMethodType, LLoqComparisonType, ULoqComparisonType, ActionLimitComparisonType,
RollupRsd, SignificantDigits, DecimalFormatType, SopGroup, MeasuredUnits, ReportingUnits
from [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xansop
left join NCLimsFeatureLocal.dbo.InstrumentType instType on xansop.InstrumentType = instType.Name and instType.labid = @labid


-------------------------------- PrepBatchSopAnalyticalBatchSop  --------------------------------------------

insert into NCLimsFeatureLocal.dbo.PrepBatchSopAnalyticalBatchSop
(PrepBatchSopId, AnalyticalBatchSopId, EffectiveOn, Active, deleted)
select pbsop.Id, ansop.Id, xpsopAsop.EffectiveOn, 1, 0
from [AZXIMPORT].XImport.dbo.xPrepBatchSopAnalyticalBatchSop xpsopAsop
join NCLimsFeatureLocal.dbo.BatchSop pbsop on xpsopAsop.PrepSop = pbsop.Sop and xpsopAsop.PrepSopVersion = pbsop.Version and pbsop.disc = 'prep'
join NCLimsFeatureLocal.dbo.BatchSop ansop on xpsopAsop.AnalyticalSop = ansop.Sop and xpsopAsop.AnalyticalVersion = ansop.Version and ansop.disc = 'ana'

------------------------------------ SopEnumType and SopEnumFields --------------------------------------------

insert into NCLimsFeatureLocal.dbo.SopEnumType (Name)
select distinct EnumName
from [AZXIMPORT].XImport.dbo.xSopEnum

insert into NCLimsFeatureLocal.dbo.SopEnumItem (Name)
select distinct EnumValue
from [AZXIMPORT].XImport.dbo.xSopEnum

insert into NCLimsFeatureLocal.dbo.[SopEnumTypeSopEnumItem] (BatchSopId, SopEnumTypeId, SopEnumItemId, EffectiveOn)
select bsop.id, stype.id, sitem.id, '1/1/2020'
from [AZXIMPORT].XImport.dbo.xSopEnum xse
left join NCLimsFeatureLocal.dbo.BatchSop bsop on xse.sop = bsop.sop and bsop.disc = 'prep'
left join NCLimsFeatureLocal.dbo.SopEnumItem sitem on xse.EnumValue = sitem.Name
left join NCLimsFeatureLocal.dbo.SopEnumType stype on xse.EnumName = stype.Name


----------------------------------- SopFields -----------------------------------------------
select 'Invalid Sop : ', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.sop not in (select sop from NCLimsFeatureLocal.dbo.BatchSop where labid = @labid and disc = 'prep')


select 'Invalid LabAssetType in xPrepSopField', xfield.LabAssetType, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
left join NCLimsFeatureLocal.dbo.LabAssetType lassType on xfield.LabAssetType = lassType.Name
where lassType.labid = @labid
and lassType.Name is null

select 'Invalid Role in xPrepSopField in xPrepSopField', xfield.Role, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
left join NCLimsFeatureLocal.dbo.AspNetRoles role on xfield.Role = role.Name
where role.Name is null
and xfield.disc = 'user'

select 'Invalid SopField disc in xPrepSopField', xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.disc not in ('disc', 'role', 'text', 'asset', 'date','colint', 'coltext', 'coldouble', 'sopenum')


-- AnalyticalSopField
select 'Invalid Sop : ', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
where xfield.sop not in (select sop from NCLimsFeatureLocal.dbo.BatchSop where labid = @labid and disc = 'ana')


select 'Invalid LabAssetType in xAnalyticalSopField', xfield.LabAssetType, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
left join NCLimsFeatureLocal.dbo.LabAssetType lassType on xfield.LabAssetType = lassType.Name
where lassType.labid = @labid
and lassType.Name is null

select 'Invalid Role in xAnalyticalSopField in xAnalyticalSopField', xfield.Role, xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
left join NCLimsFeatureLocal.dbo.AspNetRoles role on xfield.Role = role.Name
where role.Name is null
and xfield.disc = 'user'


select 'Invalid SopField disc in xAnalyticalSopField', xfield.*
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
where xfield.disc not in ('disc', 'role', 'text', 'asset', 'date','colint', 'coltext', 'coldouble', 'sopenum')

--insert into SopField (Name, BatchSopId, disc, LabAssetTypeId, DisplayName, 
--[Row], [Column], Section, [Required], [ReadOnly], BatchPropertyName, 
--ApplicationRoleId, EffectiveOn, TableName, Active, deleted)
--select xfield.Name, bsop.Id, xfield.disc, lat.id, xfield.DisplayName,
--xfield.[row], xfield.[Column], xfield.Section, xfield.[Required], xfield.[ReadOnly], xfield.BatchPropertyName, 
--role.id, '1/1/2020', xfield.TableName, 1, 0

--select *
--from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
--join BatchSop bsop on xfield.Sop = bsop.Sop 
--left join LabAssetType lat on xfield.LabAssetType = lat.Name
--left join AspNetRoles role on xfield.Role = role.Name

insert into NCLimsFeatureLocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
join NCLimsFeatureLocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join NCLimsFeatureLocal.dbo.LabAssetType lat on xfield.LabAssetType = lat.Name
left join NCLimsFeatureLocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'prep'
and (xfield.Excluded is null or xfield.Excluded = 0)


--Line 257 (118, 3, 3, TopGrid)
--select 

-- xAnalyticalSopFields

--select * from SopField order by BatchSopId

insert into NCLimsFeatureLocal.dbo.SopField(BatchSopId, Section, Name, DisplayName, Row, [Column], Required, ReadOnly, disc, BatchPropertyName, LabAssetTypeId,
ApplicationRoleId, TableName, DatePartOnly, MaxValueMessage, MinValueMessage, RegexMessage, MaxDoubleValue, MaxLength, MinDoubleValue, 
MaxIntValue, MinIntValue, MinLength, ValidationRegex, VmPropertyName, Precision, ColumnWidth, EffectiveOn)
select bsop.Id, xfield.Section, xfield.Name, xfield.DisplayName, xfield.Row, xfield.[Column], xfield.Required, xfield.ReadOnly, xfield.disc, xfield.BatchPropertyName, lat.Id,
role.Id, xfield.TableName, xfield.DatePartOnly, xfield.MaxValueMessage, xfield.MinValueMessage, xfield.RegexMessage, xfield.MaxDoubleValue, xfield.MaxLength, xfield.MinDoubleValue,
xfield.MaxIntValue, xfield.MinIntValue, xfield.MinLength, xfield.ValidationRegex, xfield.VmPropertyName, xfield.Precision, xfield.ColumnWidth, '1/1/2000'
from [AZXIMPORT].XImport.dbo.xAnalyticalSopField xfield
join NCLimsFeatureLocal.dbo.BatchSop bsop on xfield.Sop = bsop.Sop
left join NCLimsFeatureLocal.dbo.LabAssetType lat on xfield.LabAssetType = lat.Name
left join NCLimsFeatureLocal.dbo.AspNetRoles role on xfield.Role = role.Name
where bsop.disc = 'ana'

--select bsop.name, bsop.sop, xfield.section, xfield.name, xfield.displayname, xfield.row, xfield.[column] 
--from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
--join BatchSop bsop on xfield.Sop = bsop.Sop
--where bsop.id = 39
--order by xfield.sop, xfield.section, xfield.name




--------------------------------------- PrepBatchSopControlSamples ----------------------------------

select 'Invalid Sop : ', xfield.sop, xfield.version, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xfield
where xfield.sop not in (select sop from NCLimsFeatureLocal.dbo.BatchSop where labid = @labid and disc = 'prep')

select 'Invalid SopVersion in xPrepBatchSopControlSample: ', xsam.sop, xsam.version, xsam.*
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xsam
left join NCLimsFeatureLocal.dbo.BatchSop bsop on xsam.sop = bsop.sop
where bsop.disc = 'prep' and bsop.labid = @labid
and bsop.version <> xsam.version

select 'Invalid DupPartner in xPrepBatchSopControlSample: ', xsam.Sop, xsam.TypeName, xsam.DupPartner
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xsam
where xsam.DupPartner is not null
and xsam.DupPartner not in (select typename 
							from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample
							where Sop = xsam.Sop)


insert into NCLimsFeatureLocal.dbo.PrepBatchSopControlSample (
TypeName, 
Description, 
AliquotInfoRequired, SampleWeightRequired, SopBatchPositionType, PrepBatchSopId, ControlSampleOrder, disc, Active, deleted)
select xscs.TypeName, xscs.Description, 
xscs.AliquotInfoRequired,
xscs.SampleWeightRequired,
xscs.SopBatchPositionType,
bsop.Id,
0,
xscs.disc,
1,
0
from [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xscs
join NCLimsFeatureLocal.dbo.BatchSop bsop on xscs.Sop = bsop.Sop 

update  pbcs
set pbcs.PartnerSopControlSampleId = partnerPbcs.Id
--select pbcs.Id, pbcs.TypeName as ControlTypeName, partnerPbcs.Id, partnerPbcs.TypeName as PartnerTypeName, xscs.DupPartner
from NCLimsFeatureLocal.dbo.PrepBatchSopControlSample pbcs
join [AZXIMPORT].XImport.dbo.xPrepBatchSopControlSample xscs
 on pbcs.TypeName = xscs.TypeName
join NCLimsFeatureLocal.dbo.BatchSop pbsop on pbcs.PrepBatchSopId = pbsop.Id and pbsop.Sop = xscs.Sop

join NCLimsFeatureLocal.dbo.PrepBatchSopControlSample partnerPbcs on partnerPbcs.PrepBatchSopId = pbcs.PrepBatchSopId
	and partnerPbcs.TypeName = xscs.DupPartner
where xscs.DupPartner is not null
and pbcs.disc = 'dupctl'
and pbsop.disc = 'prep'



--declare @labid int
--set @labid = 1001

--------------------------------- AnalyticalBatchSopAnalytes --------------------------------




insert into NCLimsFeatureLocal.dbo.AnalyticalBatchSopAnalyte (AnalyteId, AnalyticalBatchSopId, Computed, ComputeAggregateAnalyte)
select an.id, bsop.id, pa.ComputeReplicate, pa.ComputeAggregate
--select l.slug as Lab, p.name as Panel, bsop.Id as SopId, bsop.Name as SopName, an.Id as AnalyteId, an.Name as Analyte
from NCLimsFeatureLocal.dbo.PanelAnalyte pa
join NCLimsFeatureLocal.dbo.Analyte an on pa.AnalyteId = an.id
join NCLimsFeatureLocal.dbo.Panel p on pa.PanelId = p.Id
join NCLimsFeatureLocal.dbo.Lab l on p.LabId = l.Id
-- join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on p.Name = xsop.Panel Instr(p.Name, xsop.Panel) > 0
join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on charindex(p.Name, xsop.Panel, 0) > 0
join NCLimsFeatureLocal.dbo.BatchSop bsop on xsop.sop = bsop.sop
where bsop.disc = 'ana'
and bsop.Labid = 1001
and xsop.Lab = l.Slug
order by l.slug, p.name, bsop.name, an.name

--- Add Internal Standard Analytes

if not exists (Select Id from NCLimsFeatureLocal.dbo.Analyte where cas = '112-40-3')
begin 
  insert into NCLimsFeatureLocal.dbo.Analyte (Name, Computed, Cas)
  Values ('n-Dodecane', 0, '112-40-3')
end

insert into NCLimsFeatureLocal.dbo.AnalyticalBatchSopAnalyte (AnalyteId, Computed, ComputeAggregateAnalyte, AnalyticalBatchSopId, IsInternalStandard, WarningStd, ConfidenceStd, TestStd)
select an.Id, 0, 0, bsop.Id, xis.IsInternalStandard, xis.WarningStd, xis.ConfidenceStd, xis.TestStd
from [AZXIMPORT].XImport.dbo.xInternalStandard xis
join NCLimsFeatureLocal.dbo.Analyte an on xis.Cas = an.Cas
join NCLimsFeatureLocal.dbo.BatchSop bsop on xis.Sop = bsop.sop
where bsop.disc = 'ana'

   

------------------------------------------- ComputedAnalyteConstituents ------------------------------------------------------

insert into NCLimsFeatureLocal.dbo.ComputedAnalyteConstituent (Cas, Weight, AnalyticalBatchSopAnalyteId)
select consan.Cas, pac.Weighting, sopan.Id 
--select l.Slug as lab, p.Name as panel, sop.Name, sop.sop, compan.Name as ComputedName, compan.Cas as ComputedCas, consan.Name as ConstituentName, consan.Cas as ConstituentCas
from NCLimsFeatureLocal.dbo.PanelAnalyteConstituent pac
join NCLimsFeatureLocal.dbo.PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.Id
join NCLimsFeatureLocal.dbo.Analyte compan on comppa.AnalyteId = compan.Id
join NCLimsFeatureLocal.dbo.Panel p on comppa.PanelId = p.Id
join NCLimsFeatureLocal.dbo.Lab l on p.LabId = l.Id
join NCLimsFeatureLocal.dbo.AnalyticalBatchSopAnalyte sopan on sopan.AnalyteId = compan.Id
join NCLimsFeatureLocal.dbo.BatchSop sop on sopan.AnalyticalBatchSopId = sop.Id
join [AZXIMPORT].XImport.dbo.xAnalyticalBatchSop xsop on sop.sop = xsop.sop

join NCLimsFeatureLocal.dbo.PanelAnalyte conspa on pac.ConstituentPanelAnalyteId = conspa.Id
join NCLimsFeatureLocal.dbo.Analyte consan on conspa.AnalyteId = consan.Id
where CHARINDEX(p.name, xsop.panel, 0) > 0
and l.Id = @labid
order by l.slug, p.Name, compan.name, consan.Name

------------------------------------- AnalyticalBatchSopControlSamples -------------------

insert into NCLimsFeatureLocal.dbo.AnalyticalBatchSopControlSample (TypeName, Description, SopBatchPositionType, EveryNSamples, ControlSampleOrder, AnalyticalBatchSopId)
select xctl.TypeName, xctl.Description, xctl.SopBatchPositionType, xctl.EveryNSamples, xctl.ControlSampleOrder, bsop.id
from [AZXIMPORT].XImport.dbo.xAnalyticalBatchSopControlSample xctl
join NCLimsFeatureLocal.dbo.BatchSop bsop on xctl.AnalyticalBatchSop = bsop.sop
where bsop.disc = 'ana'

----------------------------- SopProcedures -----------------------------------------------------
select 'Invalid Sop : ', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xSopProcedureItems xfield
where xfield.sop not in (select sop from NCLimsFeatureLocal.dbo.BatchSop where labid = @labid and disc = 'prep')

select 'Invalid Sop and Version in [xSopProcedureItems]: ', xsam.sop, xsam.sopversion, xsam.*
from [AZXIMPORT].XImport.dbo.xSopProcedureItems xsam
left join NCLimsFeatureLocal.dbo.BatchSop bsop on xsam.sop = bsop.sop
where bsop.disc = 'prep' and bsop.labid = @labid
and bsop.version <> xsam.sopversion

insert into NCLimsFeatureLocal.dbo.SopProcedure (ProcedureName, Section, BatchSopId, Active, deleted)
select distinct(xsopp.Name), xsopp.Section, bsop.Id, 1, 0
from  [AZXIMPORT].XImport.[dbo].[xSopProcedureItems] xsopp
join NCLimsFeatureLocal.dbo.BatchSop bsop on xsopp.Sop = bsop.sop and xsopp.SopVersion = bsop.Version
and bsop.disc = 'prep'

----------------------------------- SopProcedureItems  ----------------------------
select 'Invalid Sop : ', xfield.sop, xfield.sopversion, xfield.*
from [AZXIMPORT].XImport.dbo.xPrepSopField xfield
where xfield.sop not in (select sop from NCLimsFeatureLocal.dbo.BatchSop where labid = @labid and disc = 'prep')

select 'Invalid SopVersion in [xSopProcedureItems]: ', xsam.sop, xsam.sopversion, xsam.*
from [AZXIMPORT].XImport.dbo.xSopProcedureItems xsam
left join NCLimsFeatureLocal.dbo.BatchSop bsop on xsam.sop = bsop.sop
where bsop.disc = 'prep' and bsop.labid = @labid
and bsop.version <> xsam.sopversion

insert into NCLimsFeatureLocal.dbo.SopProcedureItem ([Order], ItemNumber, IndentLevel, [Text], SopProcedureId, Active, deleted)
select xsopp.[Order], xsopp.ItemNumber, xsopp.IndentLevel, xsopp.Item, sopp.Id, 1, 0
from [AZXIMPORT].XImport.[dbo].[xSopProcedureItems] xsopp
join  NCLimsFeatureLocal.dbo.BatchSop bsop on xsopp.sop = bsop.sop and xsopp.SopVersion = bsop.Version
join NCLimsFeatureLocal.dbo.SopProcedure sopp on bsop.Id = sopp.BatchSopId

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

insert into NCLimsFeatureLocal.dbo.ManifestSampleTypePrepBatchSop (ManifestSampleTypeId, PanelGroupId, PrepBatchSopId, EffectiveOn, Active, deleted)
select mst.id, pg.id, bsop.id, '1/1/2000', 1, 0
--select *
from [AZXIMPORT].XImport.dbo.xManifestSampleTypeBatchSop xmstp
join NCLimsFeatureLocal.dbo.ManifestSampleType mst on xmstp.SampleTypeSlug = mst.Slug
join NCLimsFeatureLocal.dbo.PanelGroup pg on xmstp.PanelGroupName = pg.Name
join NCLimsFeatureLocal.dbo.BatchSop bsop on xmstp.BatchSop = bsop.sop
join NCLimsFeatureLocal.dbo.Lab l on xmstp.labslug = l.slug
where pg.LabId = l.Id
and bsop.disc = 'prep'

---------------------------------------------------------------------------------------

---------------------------- Panel gets PanelGroups  ----------------------------------------

update p
set p.panelgroupid = pg.id
-- select p.Name, pg.name, l.slug
from [AZXIMPORT].XImport.dbo.xPanel xp
join NCLimsFeatureLocal.dbo.lab l on xp.labslug = l.slug
join NCLimsFeatureLocal.dbo.panel p on xp.PanelName = p.Name and p.labid = l.id
join NCLimsFeatureLocal.dbo.panelgroup pg on xp.PanelGroupName = pg.Name and pg.labid = l.id

--------------------------------------------------------------------------------------------

------------------------------------- AssayRequests --------------------------------------
delete from NCLimsFeatureLocal.dbo.AssayRequest

insert into NCLimsFeatureLocal.dbo.AssayRequest (ManifestSampleTypeId, NeededBy, NumberOfReplicates, ReasonId, Rush, SamplePanelId, Active, deleted)
select mst.Id, xar.NeededBy, xar.NumberOfReplicates, r.Id, xar.Rush, xar.SamplePanelId, 1, 0
from [AZXIMPORT].XImport.dbo.xAssayRequest xar
join NCLimsFeatureLocal.dbo.ManifestSampleType mst on xar.ManifestSampleType = mst.Name and mst.LabId = 1001
join NCLimsFeatureLocal.dbo.Reason r on xar.Reason = r.Name and r.Labid = 1001

--------------------------------------- FileParser ----------------------------------------------------
insert into NCLimsFeatureLocal.dbo.FileParser(Version, FileType, FieldDelimiter, InstrumentTypeId, SampleMultiplicity)
select xfp.Version, xfp.FileType, xfp.FieldDelimiter, it.Id, xfp.SampleMultiplicity
from [AZXIMPORT].XImport.dbo.xFileParser xfp
join NCLimsFeatureLocal.dbo.InstrumentType it on xfp.InstrumentTypeName = it.Name
join NCLimsFeatureLocal.dbo.Lab l on it.LabId = l.Id
where l.slug = xfp.Lab

--------------------------------------- FileParserField -------------------------------------------------------
insert into NCLimsFeatureLocal.dbo.FileParserField 
(FieldName, Required, FileVersionSignal, BindingProperty, Minimum, Maximum, DefaultValue, 
UseDefaultIfNoParse, RegexFormat, DataFileLevel, FileParserId, SectionOrTableName, disc)
select xfp.FieldName, xfp.Required, xfp.FileVersionSignal, xfp.BindingProperty, xfp.Minimum, xfp.Maximum, xfp.DefaultValue,
xfp.UseDefaultIfNoParse, xfp.RegexFormat, xfp.DataFileLevel, fp.Id, xfp.SectionOrTableName, xfp.disc
from [AZXIMPORT].XImport.dbo.xFileParserField xfp
join NCLimsFeatureLocal.dbo.InstrumentType it on xfp.InstrumentTypeName = it.Name 
join NCLimsFeatureLocal.dbo.Lab l on it.labid = l.id
join NCLimsFeatureLocal.dbo.FileParser fp on fp.InstrumentTypeId = it.Id
where l.slug = xfp.lab

-------------------------------------  Instruments -------------------------------------------

insert into NCLimsFeatureLocal.dbo.Instrument (Name, InstrumentTypeId)
select xin.InstrumentName, it.Id
from [AZXIMPORT].XImport.dbo.xInstrument xin
join NCLimsFeatureLocal.dbo.InstrumentType it on xin.InstrumentType = it.Name 
join NCLimsFeatureLocal.dbo.Lab l on it.LabId = l.id
where l.slug = xin.Lab

---------------------------------------- Misc Legacy Tables -----------------------------------

update p
set p.SubordinateToPanelGroup = 1
from NCLimsFeatureLocal.dbo.Panel p
join NCLimsFeatureLocal.dbo.lab l on p.labid = l.id
where l.Id = @labid
and p.Slug = 'MYCO'

-------------------------------------------- NavMenu ------------------------------------------

insert into NCLimsFeatureLocal.dbo.[NavMenuItem] (MenuKey, [Name], Slug, Url, UrlArgs, Icon, [Order], LabId, ParentItemId,
SpecialProcessingMethod, SpecialProcessingArgs)
select xnmi.MenuKey, Trim(xnmi.Name), xnmi.Slug, xnmi.Url, xnmi. UrlArgs, xnmi.Icon, xnmi.[Order], l.Id, null, xnmi.SpecialProcessingMethod, xnmi.SpecialProcessingArgs
from [AZXIMPORT].XImport.dbo.xNavMenuItems xnmi
join NCLimsFeatureLocal.dbo.Lab l on xnmi.Lab = l.Slug


update nmi
set nmi.ParentItemId = parentnmi.Id
--select xnmi.Name, xnmi.Slug, nmi.Name, nmi.Slug, parentnmi.Slug
from [AZXIMPORT].XImport.dbo.xNavMenuItems xnmi 
join NCLimsFeatureLocal.dbo.[NavMenuItem] nmi on nmi.Slug = xnmi.Slug and xnmi.MenuKey = nmi.MenuKey
left join NCLimsFeatureLocal.dbo.[NavMenuItem] parentnmi on parentnmi.Slug = xnmi.ParentSlug and parentnmi.MenuKey = nmi.MenuKey
join NCLimsFeatureLocal.dbo.Lab l on xnmi.Lab = l.Slug
where xnmi.ParentSlug is not null
and nmi.LabId = parentnmi.LabId



--rollback
--commit


