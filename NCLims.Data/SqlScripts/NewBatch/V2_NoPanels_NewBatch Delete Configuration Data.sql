--use Lims6000QALocal

begin tran

--rollback
--commit

delete fs 
from FileStorage fs
join InstrumentFile inf on fs.instrumentfileId = inf.Id
where fs.InstrumentFileId is not null

delete from AssayRequest DBCC CHECKIDENT('AssayRequest', RESEED, 0)
delete from SampleAssay DBCC CHECKIDENT('SampleAssay', RESEED, 0)

delete from FileStorage  where LabDocumentVersionId is not null
delete from LabDocumentVersion DBCC CHECKIDENT('LabDocumentVersion', RESEED, 0)
delete from LabDocument DBCC CHECKIDENT('LabDocument', RESEED, 0)

delete from ControlSampleAnalyteSopSpecification DBCC CHECKIDENT('ControlSampleAnalyteSopSpecification', RESEED, 0)

delete from InstrumentSampleAnalyte DBCC CHECKIDENT('InstrumentSampleAnalyte', RESEED, 0)
delete from InstrumentSample DBCC CHECKIDENT('InstrumentSample', RESEED, 0)
delete from InstrumentFile DBCC CHECKIDENT('InstrumentFile', RESEED, 0)

update Batch set AnalyticalBatchId = null
delete from AnalyticalBatchSampleAnalyteResult DBCC CHECKIDENT('AnalyticalBatchSampleAnalyteResult', RESEED, 0)
delete from SampleAnalyteReportableResult DBCC CHECKIDENT('SampleAnalyteReportableResult', RESEED, 0)
delete from AnalyticalBatchSample DBCC CHECKIDENT('AnalyticalBatchSample', RESEED, 0)

delete from SopAnalysisReviewComponent DBCC CHECKIDENT('SopAnalysisReviewComponent', RESEED, 0)
delete from SopProcedureItem DBCC CHECKIDENT('SopProcedureItem', RESEED, 0)
delete from SopProcedure DBCC CHECKIDENT('SopProcedure', RESEED, 0)
delete from ComputedAnalyteConstituent DBCC CHECKIDENT('ComputedAnalyteConstituent', RESEED, 0)
delete from AnalyticalBatchSopAnalyte DBCC CHECKIDENT('AnalyticalBatchSopAnalyte', RESEED, 0)
delete from AnalyticalBatchSopControlSample DBCC CHECKIDENT('AnalyticalBatchSopControlSample', RESEED, 0)



update assayrequest set PrepBatchId = null

delete from BatchObject DBCC CHECKIDENT('BatchObject', RESEED, 0)
delete from PrepBatchSample DBCC CHECKIDENT('PrepBatchSample', RESEED, 0)
delete from Batch  DBCC CHECKIDENT('Batch', RESEED, 0)
delete from AssayRequest DBCC CHECKIDENT('AssayRequest', RESEED, 0)


delete from ManifestSampleTypePrepBatchSop DBCC CHECKIDENT('ManifestSampleTypePrepBatchSop', RESEED, 0)
update sample set ManifestSampleTypeId = null

delete from DefaultManifestSampleType DBCC CHECKIDENT('DefaultManifestSampleType', RESEED, 0)

delete from ManifestSampleType DBCC CHECKIDENT('ManifestSampleType', RESEED, 0)
--delete from Reason DBCC CHECKIDENT('Reason', RESEED, 0)
delete from PrepBatchSopAnalyticalBatchSop DBCC CHECKIDENT('PrepBatchSopAnalyticalBatchSop', RESEED, 0)
delete from PrepBatchSopAnalyticalBatchSop


delete from SopField DBCC CHECKIDENT('SopField', RESEED, 0)
delete from FileStorage where FolderPath like '%Batch%'
delete from PrepBatchSopControlSample DBCC CHECKIDENT('PrepBatchSopControlSample', RESEED, 0)

delete from SampleAnalyteReportableResult DBCC CHECKIDENT('SampleAnalyteReportableResult', RESEED, 0)
delete from ComputedAnalyteConstituent DBCC CHECKIDENT('ComputedAnalyteConstituent', RESEED, 0)
delete from AnalyticalBatchSampleAnalyteResult DBCC CHECKIDENT('AnalyticalBatchSampleAnalyteResult', RESEED, 0)
delete from AnalyticalBatchSopAnalyte DBCC CHECKIDENT('AnalyticalBatchSopAnalyte', RESEED, 0)
delete from AnalyticalBatchSopControlSample DBCC CHECKIDENT('AnalyticalBatchSopControlSample', RESEED, 0)
delete from AnalyticalBatchSample DBCC CHECKIDENT('AnalyticalBatchSample', RESEED, 0)
delete from PrepBatchSopAnalyticalBatchSop DBCC CHECKIDENT('PrepBatchSopAnalyticalBatchSop', RESEED, 0)





delete from SopEnumTypeSopEnumItem DBCC CHECKIDENT('SopEnumTypeSopEnumItem', RESEED, 0)
delete from SopEnumItem DBCC CHECKIDENT('SopEnumItem', RESEED, 0)
delete from SopEnumType DBCC CHECKIDENT('SopEnumType', RESEED, 0)
delete from BatchSop DBCC CHECKIDENT('BatchSop', RESEED, 0)

delete from AspNetUserClaims
delete from AspNetRoleClaims
delete from AspNetUserRoles
delete from UserLabRole
delete from UserLabPermission
delete from AspNetRoles 

delete from InstrumentPeripheral DBCC CHECKIDENT('InstrumentPeripheral', RESEED, 0)

delete from ReferenceStandardConcentration  DBCC CHECKIDENT('ReferenceStandardConcentration', RESEED, 0)
delete from ReferenceStandardCompound  DBCC CHECKIDENT('ReferenceStandardCompound', RESEED, 0)
delete from labasset DBCC CHECKIDENT('labasset', RESEED, 0)
delete from labassettype DBCC CHECKIDENT('labassettype', RESEED, 0)

delete from FileParserField DBCC CHECKIDENT('fileparserfield', RESEED, 0)
delete from FileParser DBCC CHECKIDENT('fileparser', RESEED, 0)

delete from Instrument DBCC CHECKIDENT('instrument', RESEED, 0)

delete from NavMenuItem DBCC CHECKIDENT('NavMenuItem', RESEED, 0)

delete from UserLab DBCC CHECKIDENT('UserLab', RESEED, 0)

delete from ControlSampleSpecification DBCC CHECKIDENT('ControlSampleSpecification', RESEED, 0)

delete from DBEnum DBCC CHECKIDENT('DBEnum', RESEED, 0)

delete from LabAssetVendor DBCC CHECKIDENT('LabAssetVendor', RESEED, 0)

delete from ReferenceStandardCompound  DBCC CHECKIDENT('ReferenceStandardCompound', RESEED, 0)

delete from AssayBundleAssay
delete from Assay  DBCC CHECKIDENT('Assay', RESEED, 0)
delete from AssayBundle  DBCC CHECKIDENT('AssayBundle', RESEED, 0)

--rollback
--commit