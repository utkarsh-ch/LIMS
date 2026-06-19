

---- Disable All Indices
--DECLARE @Script NVARCHAR(MAX)
--DECLARE curIndices CURSOR FAST_FORWARD READ_ONLY FOR
--    SELECT 'ALTER INDEX ' + QUOTENAME(indices.name) + ' ON ' + QUOTENAME(SCHEMA_NAME(tableNames.schema_id))+'.'+ QUOTENAME(tableNames.name) + ' DISABLE'
--    FROM
--        sys.indexes indices  INNER JOIN 
--        sys.tables tableNames ON indices.object_id = tableNames.object_id
--    WHERE 
--        indices.type_desc = 'NONCLUSTERED' AND 
--        indices.name IS NOT NULL AND
--        indices.is_disabled = 0;
--OPEN curIndices
--FETCH NEXT FROM curIndices INTO @Script
--WHILE @@FETCH_STATUS = 0
--BEGIN
--    PRINT @Script
--    EXECUTE sp_executesql @Script 

--    FETCH NEXT FROM curIndices INTO @Script
--END
--CLOSE curIndices
--DEALLOCATE curIndices
--GO


declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')


delete rr
from NCLimsMichLocal.dbo.replicateresult rr
join NCLimsMichLocal.dbo.instrumenttype it on rr.instrumenttypeid = it.id
where it.labid = @newLabId

delete rf
from NCLimsMichLocal.dbo.reportfile rf
join NCLimsMichLocal.dbo.sample s on rf.sampleId = s.id
where s.labid = @newLabId

delete rr
from NCLimsMichLocal.dbo.rawresult rr
join NCLimsMichLocal.dbo.sample s on rr.sampleId = s.id
where s.labid = @newLabId

delete rfe
from NCLimsMichLocal.dbo.rawdatafileerror rfe
join NCLimsMichLocal.dbo.rawdatafile rf on rfe.rawdatafileid = rf.id
join NCLimsMichLocal.dbo.instrumenttype it on rf.instrumenttypeid = it.id
where it.labid = @newLabId

delete rf
from NCLimsMichLocal.dbo.rawdatafile rf
join NCLimsMichLocal.dbo.instrumenttype it on rf.instrumenttypeid = it.id
where it.labid = @newLabId

delete spa
from NCLimsMichLocal.dbo.SamplePanelAnalyte spa
join NCLimsMichLocal.dbo.SamplePanel sp on spa.samplePanelId = sp.Id
join NCLimsMichLocal.dbo.sample s on sp.sampleId = s.id
where s.labid = @newLabId

delete sp
from NCLimsMichLocal.dbo.samplepanel sp
join NCLimsMichLocal.dbo.sample s on sp.sampleId = s.id
where s.labid = @newLabId

delete from NCLimsMichLocal.dbo.[sample]
where labid = @newLabId

delete from NCLimsMichLocal.dbo.manifest
where labid = @newLabId

go



declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.Manifest
(oldId, active, deleted, MetrcManifestId, ReceivedOn, NeededBy, CreatedOn, ModifiedOn, ConfidentCannabisId, LabManifestNr, LabId, ClientStateLicenseId)
select m.Id, m.active, m.deleted, m.MetrcManifestId, m.ReceivedOn, m.NeededBy, m.CreatedOn, m.ModifiedOn, m.ConfidentCannabisId, m.LabManifestNr, @newLabId, csl.Id
from NCLimsLocal.dbo.Manifest m
join NCLimsLocal.dbo.Client cl on m.ClientId = cl.Id
join NCLimsMichLocal.dbo.ClientStateLicense csl on cl.License = csl.LicenseNumber


select 'Manifest', count(1) 
from NCLimsLocal.dbo.Manifest 
where labid = @oldLabId

select 'Manifest', count(1)
from NCLimsMichLocal.dbo.Manifest
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.Sample
(oldId, active, deleted, PercentMoisture, ManifestId, Location, NeededBy, CreatedOn, ModifiedOn, MetrcPackageNr, SourcePackageNr, GrossWeightG, Notes, 
ReceivedWeightG, ShippedQty, ShippedWeightG, SourceHarvestInfo, ItemBrand, ItemCategoryId, strain, ConfidentCannabisId, LabId, LabSampleNr, 
ResultsSentToConfidentCannabis, ImageFileName, SamplePassFail, ReceivedOn, PotencyTargetHigh, PotencyTargetLow, PotencyCategoryId)
select sa.Id, sa.active, sa.deleted, sa.PercentMoisture, m.Id, 
sa.Location, sa.NeededBy, sa.CreatedOn, sa.ModifiedOn, sa.MetrcPackageNr, sa.SourcePackageNr, sa.GrossWeightG, sa.Notes, 
sa.ReceivedWeightG, sa.ShippedWeightG, sa.ShippedWeightG, sa.SourceHarvestInfo, sa.ItemBrand, ic.Id, sa.strain,sa.ConfidentCannabisId, @newLabId, sa.LabSampleNr, 
sa.ResultsSentToConfidentCannabis, sa.ImageFileName, sa.SamplePassFail, sa.ReceivedOn, sa.PotencyTargetHigh, sa.PotencyTargetLow, null
--select sa.*
from NCLimsLocal.dbo.Sample sa
join NCLimsLocal.dbo.Manifest oldManifest on sa.ManifestId = oldManifest.Id and oldManifest.LabId = @oldLabId
join NCLimsMichLocal.dbo.Manifest m on oldManifest.Id = m.oldId
left join NCLimsLocal.dbo.ItemCategory oldIc on sa.ItemCategoryId = oldIc.Id
left join NCLimsMichLocal.dbo.ItemCategory ic on oldIc.Id = ic.oldId


select 'Sample', count(1) 
from NCLimsLocal.dbo.Sample 
where labid = @oldLabId

select 'Sample', count(1)
from NCLimsMichLocal.dbo.Sample
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.SamplePanel
(oldid, active, deleted, sampleId, panelid, ParentPanelName, InstrumentTypeId, AcquiredOn, ExternalNotes, CreatedOn, ModifiedOn, Exclude, NoCharge, 
ExtractionVolume, SampleWeight, Dilution, LabBatchId, Status, PanelPassFail, TestCategoryId, Rush, NeededBy)
select sp.Id, sp.active, sp.deleted, s.Id, p.id, sp.ParentPanelName, it.id, sp.AcquiredOn, sp.Notes, sp.CreatedOn, sp.ModifiedOn, sp.Exclude, sp.NoCharge, 
sp.ExtractionVolume, sp.SampleWeight, sp.Dilution, lb.Id, sp.Status, sp.PanelPassFail, tc.Id, sp.Rush, sp.NeededBy
--select sp.id, s.id, p.id, l.id, sp.*, p.*
from NCLimsLocal.dbo.SamplePanel sp
join NCLimsLocal.dbo.Sample oldSample on sp.SampleId = oldSample.Id and oldSample.Labid = @oldLabId
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
join NCLimsLocal.dbo.Panel oldPanel on sp.PanelId = oldPanel.Id
join NCLimsMichLocal.dbo.Panel p on oldPanel.Id = p.oldId
left join NCLimsLocal.dbo.LabBatch oldLabBatch on sp.LabBatchId = oldLabBatch.Id
left join NCLimsMichLocal.dbo.LabBatch lb on oldLabBatch.Id = lb.oldId
left join NCLimsLocal.dbo.InstrumentType oldIt on sp.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId
left join NCLimsLocal.dbo.TestCategory oldTc on sp.TestCategoryId = oldTc.Id
left join NCLimsMichLocal.dbo.TestCategory tc on oldTc.Id = tc.oldId

select 'SamplePanel', count(1) 
from NCLimsLocal.dbo.SamplePanel sp
join NCLimsLocal.dbo.Sample s on sp.sampleid = s.id
where s.labid = @oldLabId

select 'SamplePanel', count(1)
from NCLimsMichLocal.dbo.SamplePanel
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.SamplePanelAnalyte
(oldId, Active, Deleted, samplepanelid, analyteid, instrumenttypeid, AverageResult, AveragePc, Loq, LoqPc, Stdev, Rsd, Limit, Processed, 
CreatedOn, ModifiedOn, ManualCount, ManualPresence, GrossDryWeight, GrossWetWeight, PanWeight, ManualResult, Failed, Rpd, Computed)
select spa.id, spa.active, spa.deleted, sp.id, an.id, it.id, spa.AverageResult, spa.AveragePc, spa.Loq, spa.LoqPc, spa.Stdev, spa.Rsd, spa.Limit, spa.Processed, 
spa.CreatedOn, spa.ModifiedOn, spa.ManualCount, spa.ManualPresence, spa.GrossDryWeight, spa.GrossWetWeight, spa.PanWeight, spa.ManualResult, spa.Failed, spa.Rpd, oldAnalyte.Computed
--select spa.*
from NCLimsLocal.dbo.SamplePanelAnalyte spa
join NCLimsLocal.dbo.SamplePanel oldSp on spa.samplepanelid = oldSp.id
join NCLimsMichLocal.dbo.SamplePanel sp on oldSp.Id = sp.oldId
join NCLimsLocal.dbo.Panel oldPanel on oldSp.PanelId = oldPanel.Id and oldPanel.labid = @oldLabId
join NCLimsLocal.dbo.Analyte oldAnalyte on spa.AnalyteId = oldAnalyte.Id
join NCLimsMichLocal.dbo.Analyte an on oldAnalyte.Id = an.oldId
left join NCLimsLocal.dbo.InstrumentType oldIt on oldSp.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId


select 'SamplePanelAnalyte', count(1) 
from NCLimsLocal.dbo.SamplePanelAnalyte spa
join NCLimsLocal.dbo.SamplePanel sp on spa.samplepanelid = sp.id
join NCLimsLocal.dbo.Sample s on sp.sampleid = s.id
where s.labid = @oldLabId

select 'SamplePanelAnalyte', count(1)
from NCLimsMichLocal.dbo.SamplePanelAnalyte
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

insert into NCLimsMichLocal.dbo.LabBatch
(oldId, active, deleted, BatchedOn, LabBatchNr, AnalystId, LabId, BatchType, CreatedOn, ModifiedOn)
select lb.Id, lb.active, lb.deleted, lb.BatchedOn, lb.LabBatchNr, us.id, @newLabId, lb.BatchType, lb.CreatedOn, lb.ModifiedOn
from NCLimsLocal.dbo.LabBatch lb
left join NCLimsLocal.dbo.AspNetUsers oldUser on lb.AnalystId = oldUser.Id
left join NCLimsMichLocal.dbo.AspNetUsers us on oldUser.Id = us.oldId
where lb.LabId = @oldLabId

select 'LabBatch', count(1) 
from NCLimsLocal.dbo.LabBatch 
where labid = @oldLabId

select 'LabBatch', count(1)
from NCLimsMichLocal.dbo.LabBatch
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.LabBatchSamplePanel
(oldId, active, deleted, labbatchid, samplepanelid, batchtype, status, StatusModifiedBy, StatusModifiedOn)
select lbsp.id, lbsp.active, lbsp.deleted, lb.id, sp.id, lbsp.batchtype, lbsp.status, us.id, lbsp.StatusModifiedOn
--select *
from NCLimsLocal.dbo.LabBatchSamplePanel lbsp
join NCLimsLocal.dbo.LabBatch oldLb on lbsp.LabBatchId = oldLb.Id
join NCLimsMichLocal.dbo.LabBatch lb on oldLb.Id = lb.oldId 
join NCLimsLocal.dbo.SamplePanel oldSp on lbsp.SamplePanelId = oldSp.Id
join NCLimsMichLocal.dbo.SamplePanel sp on oldSp.Id = sp.oldId
join NCLimsLocal.dbo.AspNetUsers oldUser on lbsp.StatusModifiedBy = oldUser.Id
join NCLimsMichLocal.dbo.AspNetUsers us on oldUser.Id = us.oldId
where oldLb.labId = @oldlabid

select 'LabBatchSamplePanel', count(1)
from NCLimsLocal.dbo.LabBatchSamplePanel lbsp
join NCLimsLocal.dbo.LabBatch oldLb on lbsp.LabBatchId = oldLb.Id and oldLb.LabId = @oldLabId
join NCLimsMichLocal.dbo.LabBatch lb on oldLb.Id = lb.oldId 

select 'LabBatchSamplePanel', count(1)
from NCLimsMichLocal.dbo.LabBatchSamplePanel 
where oldId is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')

declare @newStateId int
Set @newStateId = (select id from NCLimsMichLocal.dbo.State where Abbreviation = 'OH')

declare @newLabId int
set @newLabId = (select id from NCLimsMichLocal.dbo.Lab where slug = 'NCTL')

delete rf
from NCLimsMichLocal.dbo.rawdatafile rf
join NCLimsMichLocal.dbo.instrumenttype it on rf.instrumenttypeid = it.id
where it.labid = @newLabId

insert into NCLimsMichLocal.dbo.RawDataFile
(oldId, Active, deleted, FullFilePath, FileCreatedOn, ImportedOn, Processed, Error, FinalDilutionFactor, ExtractionVolumeL, WetWeightG, InstrumentTypeId,
ZippedFile, SampleId, CreatedOn, ModifiedOn, Exclude, ReplicateNumber, AcquiredOn, InstrumentFileType, LabBatchId, LabSampleNr, InjectionVolumeUl, Qualitative, SampleNameSuffix)
select rdf.id, rdf.active, rdf.deleted, rdf.FullFilePath, rdf.FileCreatedOn, rdf.ImportedOn, rdf.Processed, rdf.Error, rdf.FinalDilutionFactor, rdf.ExtractionVolumeL, rdf.WetWeightG, it.id,
rdf.ZippedFile, s.id, rdf.CreatedOn, rdf.ModifiedOn, rdf.Exclude, rdf.ReplicateNumber, rdf.AcquiredOn, rdf.InstrumentFileType, lb.Id, 
rdf.LabSampleNr, rdf.InjectionVolumeUl, 0, null
--select count(1)
--select *
from NCLimsLocal.dbo.RawDataFile rdf
left join NCLimsLocal.dbo.LabBatch oldLabBatch on rdf.LabBatchId = oldLabBatch.Id
left join NCLimsMichLocal.dbo.LabBatch lb on oldLabBatch.Id = lb.oldId
left join NCLimsLocal.dbo.InstrumentType oldIt on rdf.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId and it.LabId = @newLabId
join NCLimsLocal.dbo.Sample oldSample on rdf.SampleId = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
where oldSample.labid = @oldLabId


select 'RawDataFile', count(1) 
from NCLimsLocal.dbo.RawDataFile rdf
join NCLimsLocal.dbo.Sample s on rdf.SampleId = s.id
where labid = @oldLabId

select 'RawDataFile', count(1)
from NCLimsMichLocal.dbo.RawDataFile
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')



insert into NCLimsMichLocal.dbo.RawResult
(oldId, active, deleted, RawAnalyteName, RawValue, Analyteid, RawDataFileId, parsedon, sampleId, instrumenttypeid, acquiredOn, processed)
--select *
select rr.id, rr.active, rr.deleted, rr.RawAnalyteName, rr.RawValue, an.id, rdf.Id, rr.parsedon, s.Id, it.id, rr.acquiredOn, rr.processed
from NCLimsLocal.dbo.RawResult rr
join NCLimsLocal.dbo.RawDataFile oldRawDataFile on rr.RawDataFileId = oldRawDataFile.Id
join NCLimsMichLocal.dbo.RawDataFile rdf on oldRawDataFile.Id = rdf.oldId
join NCLimsLocal.dbo.Sample oldSample on rr.SampleId = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
join NCLimsLocal.dbo.Analyte oldAn on rr.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
left join NCLimsLocal.dbo.InstrumentType oldIt on rr.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId
where oldSample.LabId = @oldLabId

select 'RawResult', count(1) 
from NCLimsLocal.dbo.RawResult rr
join NCLimsLocal.dbo.Sample s on rr.SampleId = s.id
where labid = @oldLabId

select 'RawResult', count(1)
from NCLimsMichLocal.dbo.RawResult
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')



insert into NCLimsMichLocal.dbo.ReplicateResult
(oldId, active, deleted, instrumentloq, measuredresult, concentration, detectable, loq, SamplePanelAnalyteId, InstrumentTypeId, RawResultId, AnalyteId, 
AnalyzedOn, AcquiredOn, Processed, ManualResult, InstrumentFileType)
select rr.id,rr.active, rr.deleted, rr.instrumentloq, rr.measuredresult, rr.concentration, rr.detectable, rr.loq, spa.Id, it.Id, rwr.id ,an.Id, 
rr.AnalyzedOn, rr.AcquiredOn, rr.Processed, rr.ManualResult, 1
--select 'ReplicateResultSource', count(1)
from NCLimsLocal.dbo.ReplicateResult rr
join NCLimsLocal.dbo.SamplePanelAnalyte oldSpa on rr.SamplePanelAnalyteId = oldSpa.Id
join NCLimsMichLocal.dbo.SamplePanelAnalyte spa on oldSpa.Id = spa.OldId
left join NCLimsLocal.dbo.InstrumentType oldIt on rr.InstrumentTypeId = oldIt.Id
left join NCLimsMichLocal.dbo.InstrumentType it on oldIt.Id = it.oldId
join NCLimsLocal.dbo.Analyte oldAn on rr.AnalyteId = oldAn.Id
join NCLimsMichLocal.dbo.Analyte an on oldAn.Id = an.oldId
join NCLimsLocal.dbo.RawResult oldRawResult on rr.RawResultId = oldRawResult.Id
join NCLimsMichLocal.dbo.RawResult rwr on oldRawResult.Id = rwr.oldId
join NCLimsLocal.dbo.Sample oldSample on oldRawResult.SampleId = oldSample.Id
where oldSample.labId = @oldLabId

select 'ReplicateResult', count(1) 
from NCLimsLocal.dbo.ReplicateResult rr
join NCLimsLocal.dbo.RawResult rwr on rr.RawResultId = rwr.Id
join NCLimsLocal.dbo.Sample oldSample on rwr.SampleId = oldSample.Id
where labid = @oldLabId

select 'ReplicateResult', count(1)
from NCLimsMichLocal.dbo.ReplicateResult
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.ReportFile
(oldId, active, deleted, filename, sampleid, filecontents, downloaded, FileContentType, FiledOn, DownloadedOn, DestinationFolder, createdon, modifiedon, reporttype)
select rf.id, rf.active, rf.deleted, rf.filename, s.Id, rf.filecontents, rf.downloaded, rf.filecontenttype, rf.filedon, rf.downloadedon, rf.DestinationFolder, rf.CreatedOn, rf.ModifiedOn, rf.ReportType
from NCLimsLocal.dbo.ReportFile rf
join NCLimsLocal.dbo.Sample oldSample on rf.SampleId = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
where oldSample.labId = @oldLabId

select 'ReportFile', count(1) 
from NCLimsLocal.dbo.ReportFile rr
join NCLimsLocal.dbo.Sample s on rr.SampleId = s.Id
where labid = @oldLabId

select 'ReportFile', count(1)
from NCLimsMichLocal.dbo.ReportFile
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')



insert into NCLimsMichLocal.dbo.ReportHistory
(oldId, active, deleted, reportfileId, samplepanelid, reportedon, applicationuserid, createdon, modifiedon)
select rh.id, rh.active, rh.deleted, rf.Id, sp.Id, rh.ReportedOn, us.Id, rh.CreatedOn, rh.ModifiedOn
from NCLimsLocal.dbo.ReportHistory rh
join NCLimsLocal.dbo.ReportFile oldReportFile on rh.ReportFileId = oldReportFile.Id
join NCLimsMichLocal.dbo.ReportFile rf on oldReportFile.Id = rf.oldId
join NCLimsLocal.dbo.SamplePanel oldSamplePanel on rh.SamplePanelId = oldSamplePanel.Id
join NCLimsMichLocal.dbo.SamplePanel sp on oldSamplePanel.Id = sp.oldId
join NCLimsLocal.dbo.Sample oldSample on oldSamplePanel.SampleId = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
join NCLimsLocal.dbo.AspNetUsers oldUser on rh.ApplicationUserId = oldUser.Id
join NCLimsMichLocal.dbo.AspNetUsers us on oldUser.Id = us.OldId
where oldSample.labId = @oldLabId

select 'ReportHistory', count(1) 
from NCLimsLocal.dbo.ReportHistory rr
join NCLimsLocal.dbo.SamplePanel sp on rr.SamplePanelId = sp.id
join NCLimsLocal.dbo.Sample s on sp.SampleId = s.Id
where labid = @oldLabId

select 'ReportHistory', count(1)
from NCLimsMichLocal.dbo.ReportHistory
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.RawDataFileError
(oldId, active, deleted, errortext, erroredon, rawdatafileid, createdon, modifiedon)
select rdf.id, rdf.active, rdf.deleted, rdf.ErrorText, rdf.ErroredOn, rf.Id, rdf.CreatedOn, rdf.ModifiedOn
--select *
from NCLimsLocal.dbo.RawDataFileError rdf
join NCLimsLocal.dbo.RawDataFile oldrf on rdf.RawDataFileId = oldrf.id
join NCLimsMichLocal.dbo.RawDataFile rf on oldrf.id = rf.oldid
join NCLimsLocal.dbo.Sample oldSample on oldrf.sampleid = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
where oldSample.labid = @oldLabId

select 'RawDataFileError', count(1) 
from NCLimsLocal.dbo.RawDataFileError rdfe
join NCLimsLocal.dbo.RawDataFile rdf on rdfe.RawDataFileId = rdf.id
join NCLimsLocal.dbo.Sample s on rdf.SampleId = s.Id
where labid = @oldLabId

select 'RawDataFileError', count(1)
from NCLimsMichLocal.dbo.RawDataFileError
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.Image
(oldId, active, deleted, name, imagetype, compressed, imagebytes, sampleid, createdon, modifiedon)
select im.id, im.active, im.deleted, im.name, im.imagetype, im.compressed, im.imagebytes, s.id, im.createdon, im.modifiedon
from NCLimsLocal.dbo.Image im
join NCLimsLocal.dbo.Sample oldSample on im.sampleid = oldSample.Id
join NCLimsMichLocal.dbo.Sample s on oldSample.Id = s.oldId
where oldSample.labid = @oldLabId

select 'Image', count(1) 
from NCLimsLocal.dbo.Image rr
join NCLimsLocal.dbo.Sample s on rr.SampleId = s.Id
where labid = @oldLabId

select 'Image', count(1)
from NCLimsMichLocal.dbo.Image
where oldid is not null

go

declare @oldStateId int
set @oldStateId = (select id from NCLimsLocal.dbo.State where abbreviation = 'OH')

declare @oldLabId int
set @oldLabId = (select id from NCLimsLocal.dbo.Lab where slug = 'NCTL')


insert into NCLimsMichLocal.dbo.LabCounter
(oldId, labid, countername, lastvalue, DateLastUpdatedUtc)
--select *
select lc.id, l.id, lc.CounterName, lc.lastvalue, lc.DateLastUpdatedUtc
from NCLimsLocal.dbo.LabCounter lc
join NCLimsLocal.dbo.Lab oldLab on lc.LabId = oldLab.Id and oldLab.Id = @oldLabId
join NCLimsMichLocal.dbo.Lab l on oldLab.Id = l.oldId

select 'LabCounter', count(1) 
from NCLimsLocal.dbo.LabCounter rr
where labid = @oldLabId

select 'LabCounter', count(1)
from NCLimsMichLocal.dbo.LabCounter
where oldid is not null

go
------------------------------------------- Enable/Rebuild all the Indexes  --------------------

-- Rebuild All Indices
DECLARE @Script NVARCHAR(MAX)
DECLARE curIndices CURSOR FAST_FORWARD READ_ONLY FOR
    SELECT 'ALTER INDEX ' + QUOTENAME(indices.name) + ' ON ' + QUOTENAME(SCHEMA_NAME(tableNames.schema_id))+'.'+ QUOTENAME(tableNames.name) + ' REBUILD'
    FROM
        sys.indexes indices  INNER JOIN 
        sys.tables tableNames ON indices.object_id = tableNames.object_id
    WHERE 
        indices.type_desc = 'NONCLUSTERED' AND 
        indices.name IS NOT NULL AND
        indices.is_disabled = 1;
OPEN curIndices
FETCH NEXT FROM curIndices INTO @Script
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT @Script
    EXECUTE sp_executesql @Script 

    FETCH NEXT FROM curIndices INTO @Script
END
CLOSE curIndices
DEALLOCATE curIndices

















