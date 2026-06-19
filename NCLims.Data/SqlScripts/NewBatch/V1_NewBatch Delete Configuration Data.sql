--use NCLimsFeatureLocal

begin tran

--rollback
--commit

delete fs 
from FileStorage fs
join InstrumentFile inf on fs.instrumentfileId = inf.Id
where fs.InstrumentFileId is not null

delete from FileStorage  where LabDocumentVersionId is not null
delete from LabDocumentVersion DBCC CHECKIDENT('LabDocumentVersion', RESEED, 1)
delete from LabDocument DBCC CHECKIDENT('LabDocument', RESEED, 1)

delete from ControlSampleAnalyteSopSpecification DBCC CHECKIDENT('ControlSampleAnalyteSopSpecification', RESEED, 1)

delete from InstrumentSampleAnalyte DBCC CHECKIDENT('InstrumentSampleAnalyte', RESEED, 1)
delete from InstrumentSample DBCC CHECKIDENT('InstrumentSample', RESEED, 1)
delete from InstrumentFile DBCC CHECKIDENT('InstrumentFile', RESEED, 1)

delete from SopEnumTypeSopEnumItem DBCC CHECKIDENT('SopEnumTypeSopEnumItem', RESEED, 1)
update Batch set AnalyticalBatchId = null
delete from AnalyticalBatchSampleAnalyteResult DBCC CHECKIDENT('AnalyticalBatchSampleAnalyteResult', RESEED, 1)
delete from SampleAnalyteAggregateResult DBCC CHECKIDENT('SampleAnalyteAggregateResult', RESEED, 1)
delete from AnalyticalBatchSample DBCC CHECKIDENT('AnalyticalBatchSample', RESEED, 1)

delete from SopAnalysisReviewComponent DBCC CHECKIDENT('SopAnalysisReviewComponent', RESEED, 1)
delete from SopProcedureItem DBCC CHECKIDENT('SopProcedureItem', RESEED, 1)
delete from SopProcedure DBCC CHECKIDENT('SopProcedure', RESEED, 1)
delete from ComputedAnalyteConstituent DBCC CHECKIDENT('ComputedAnalyteConstituent', RESEED, 1)
delete from AnalyticalBatchSopAnalyte DBCC CHECKIDENT('AnalyticalBatchSopAnalyte', RESEED, 1)
delete from AnalyticalBatchSopControlSample DBCC CHECKIDENT('AnalyticalBatchSopControlSample', RESEED, 1)

update assayrequest set PrepBatchId = null

delete from BatchObject DBCC CHECKIDENT('BatchObject', RESEED, 1)
delete from PrepBatchSample DBCC CHECKIDENT('PrepBatchSample', RESEED, 1)
delete from Batch  DBCC CHECKIDENT('Batch', RESEED, 1)
delete from AssayRequest DBCC CHECKIDENT('AssayRequest', RESEED, 1)


delete from ManifestSampleTypePrepBatchSop DBCC CHECKIDENT('ManifestSampleTypePrepBatchSop', RESEED, 1)
update sample set ManifestSampleTypeId = null

delete from DefaultManifestSampleType DBCC CHECKIDENT('DefaultManifestSampleType', RESEED, 1)

delete from ManifestSampleType DBCC CHECKIDENT('ManifestSampleType', RESEED, 1)
--delete from Reason DBCC CHECKIDENT('Reason', RESEED, 1)
delete from PrepBatchSopAnalyticalBatchSop DBCC CHECKIDENT('PrepBatchSopAnalyticalBatchSop', RESEED, 1)
update panel set PanelGroupId = null
delete from PanelGroup DBCC CHECKIDENT('PanelGroup', RESEED, 1)

delete from SopField DBCC CHECKIDENT('SopField', RESEED, 1)
delete from FileStorage where FolderPath like '%Batch%'
delete from PrepBatchSopControlSample DBCC CHECKIDENT('PrepBatchSopControlSample', RESEED, 1)

delete from SampleAnalyteAggregateResult DBCC CHECKIDENT('SampleAnalyteAggregateResult', RESEED, 1)
delete from ComputedAnalyteConstituent DBCC CHECKIDENT('ComputedAnalyteConstituent', RESEED, 1)
delete from AnalyticalBatchSampleAnalyteResult DBCC CHECKIDENT('AnalyticalBatchSampleAnalyteResult', RESEED, 1)
delete from AnalyticalBatchSopAnalyte DBCC CHECKIDENT('AnalyticalBatchSopAnalyte', RESEED, 1)
delete from AnalyticalBatchSopControlSample DBCC CHECKIDENT('AnalyticalBatchSopControlSample', RESEED, 1)
delete from AnalyticalBatchSample DBCC CHECKIDENT('AnalyticalBatchSample', RESEED, 1)

delete from PrepBatchSopAnalyticalBatchSop DBCC CHECKIDENT('PrepBatchSopAnalyticalBatchSop', RESEED, 1)

delete from BatchSop DBCC CHECKIDENT('BatchSop', RESEED, 1)
delete from SopEnumItem DBCC CHECKIDENT('SopEnumItem', RESEED, 1)
delete from SopEnumType DBCC CHECKIDENT('SopEnumType', RESEED, 1)

delete from AspNetUserClaims
delete from AspNetRoleClaims
delete from AspNetUserRoles
delete from UserLabRole
delete from UserLabPermission
delete from AspNetRoles 

delete from InstrumentPeripheral DBCC CHECKIDENT('InstrumentPeripheral', RESEED, 1)

delete from ReferenceStandardConcentration  DBCC CHECKIDENT('ReferenceStandardConcentration', RESEED, 1)
delete from ReferenceStandardCompound  DBCC CHECKIDENT('ReferenceStandardCompound', RESEED, 1)
delete from labasset DBCC CHECKIDENT('labasset', RESEED, 1)
delete from labassettype DBCC CHECKIDENT('labassettype', RESEED, 1)

delete from FileParserField DBCC CHECKIDENT('fileparserfield', RESEED, 1)
delete from FileParser DBCC CHECKIDENT('fileparser', RESEED, 1)

delete from Instrument DBCC CHECKIDENT('instrument', RESEED, 1)

delete from NavMenuItem DBCC CHECKIDENT('NavMenuItem', RESEED, 0)

delete from UserLab DBCC CHECKIDENT('UserLab', RESEED, 1)

delete from ControlSampleSpecification DBCC CHECKIDENT('ControlSampleSpecification', RESEED, 1)

delete from DBEnum DBCC CHECKIDENT('DBEnum', RESEED, 1)

delete from LabAssetVendor DBCC CHECKIDENT('LabAssetVendor', RESEED, 1)

delete from ReferenceStandardCompound  DBCC CHECKIDENT('ReferenceStandardCompound', RESEED, 1)

--rollback
--commit