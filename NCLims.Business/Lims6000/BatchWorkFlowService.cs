//using System;
//using System.Linq;
//using System.Linq.Expressions;
//using Ardalis.GuardClauses;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;

//namespace NCLims.Business.Lims6000;

//public interface IBatchWorkFlowService
//{
//    public IQueryable<NotBatchedSamplesDto> SamplesToBeBatched(NCLimsContext ctx, int? batchSopId = null);
//    public IQueryable<NotBatchedSamplesDto> PotentialSamples(NCLimsContext ctx, int? batchSopId = null);
//    public IQueryable<NotBatchedSamplesDto> BatchedSamples(NCLimsContext ctx, int? batchSopId = null);
//}

//public class BatchWorkFlowService : IBatchWorkFlowService
//{
//    private readonly NCLimsContextFactory _ctxFactory;

//    public BatchWorkFlowService(NCLimsContextFactory ctxFactory)
//    {
//        _ctxFactory = ctxFactory;
//    }


//    public IQueryable<NotBatchedSamplesDto> SamplesToBeBatched(NCLimsContext ctx, int? batchSopId = null)
//    {

//        var potentialSamples = PotentialSamples(ctx, batchSopId);
//        //var batchedSamples = BatchedSamples(ctx, batchSopId);
//        //var result = potentialSamples.Except(batchedSamples).AsQueryable();
//        // return result;
//        return potentialSamples;
//    }

//    public IQueryable<NotBatchedSamplesDto> PotentialSamples(NCLimsContext ctx, int? batchSopId = null)
//    {
//        Guard.Against.Null(ctx);
//        try
//        {
//            Expression<Func<NotBatchedSamplesDto, bool>> whereClause = dto => true;

//            if (batchSopId != null)
//                whereClause = dto => dto.BatchSopId == batchSopId;

//            //var potentialSamples =
//            //    (from ar in ctx.AssayRequests.AsNoTracking()
//            //        join sp in ctx.SamplePanels on ar.SamplePanelId equals sp.Id
//            //        join s in ctx.Samples on sp.SampleId equals s.Id
//            //        join p in ctx.Panels on sp.PanelId equals p.Id
//            //        join pg in ctx.PanelGroups on p.PanelGroupId equals pg.Id
//            //        join mstbs in ctx.ManifestSampleTypesPrepBatchSops on
//            //            new
//            //            {
//            //                ManifestSampleTypeId = ar.ManifestSampleTypeId,
//            //                PanelGroupId = pg.Id
//            //            }
//            //            equals
//            //            new
//            //            {
//            //                mstbs.ManifestSampleTypeId,
//            //                mstbs.PanelGroupId
//            //            }
//            //        join bSop in ctx.PrepBatchSops on mstbs.PrepBatchSopId equals bSop.Id
//            //        select new NotBatchedSamplesDto()
//            //        {
//            //            PanelGroupId = pg.Id,
//            //            BatchSopId = bSop.Id,
//            //            SampleId = s.Id,
//            //            Sample = new PrepBatchSampleVm
//            //            {
//            //                AssayRequestComments = ar.Comments,
//            //                AssayRequestId = ar.Id,
//            //                //BatchId = ,
//            //                //BatchPosition = ,
//            //                BatchSampleNr = s.LabSampleNr.ToString(),
//            //                ClientName = s.Manifest.ClientStateLicense.Client.Name,
//            //                ClientLicense = s.Manifest.ClientStateLicense.LicenseNumber,
//            //                //Comments = ,
//            //                //Description = ,
//            //                Dilution = ar.Dilution,
//            //                //ExtractionVolumeL = ,
//            //                ItemCategoryName = s.ItemCategory.Name,
//            //                ItemTypeName = s.ItemCategory.ItemType.Name,
//            //                LabSampleNr = s.LabSampleNr.ToString(),
//            //                MetrcPackageNr = s.MetrcPackageNr,
//            //                NumberOfReplicates = ar.NumberOfReplicates,
//            //                PanelNeededBy = sp.NeededBy,
//            //                RepNumber = 1,
//            //                Retest = s.Retest,
//            //                Rush = sp.Rush,
//            //                SampleId = s.Id,
//            //                SampleNeededBy = s.NeededBy,
//            //                SampleTypeName = s.ManifestSampleType.Name,
//            //                //SampleWeightG = ar.NominalWeightG,
//            //            },
//            //            PanelGroupName = pg.Name,
//            //            BatchSopName = bSop.FullName,
//            //        }).Where(whereClause).Distinct();  // Is distinct to remove duplicated SamplePanels caused by two or more panels associated to one PanelGroup


//            var potentialSamples =
//                (from ar in ctx.AssayRequests.AsNoTracking()
//                 join mstbs in ctx.ManifestSampleTypesPrepBatchSops on
//                     new { ar.ManifestSampleTypeId, PanelGroupId = (int)ar.SamplePanel.Panel.PanelGroupId }
//                     equals
//                     new { mstbs.ManifestSampleTypeId, mstbs.PanelGroupId }
//                 let samplePanel = ar.SamplePanel
//                 let sample = samplePanel.Sample
//                 let clientStateLicense = sample.Manifest.ClientStateLicense
//                 let panelGroup = ar.SamplePanel.Panel.PanelGroup
//                 let prepBatchSop = mstbs.PrepBatchSop
//                 where ar.PrepBatchId == null
//                 select new NotBatchedSamplesDto
//                 {
//                     PanelGroupId = panelGroup.Id,
//                     PanelGroupName = panelGroup.Name,
//                     BatchSopId = prepBatchSop.Id,
//                     BatchSopName = prepBatchSop.Name,
//                     BatchSopFullName = prepBatchSop.FullName,
//                     SampleId = sample.Id,
//                     Sample = new PrepBatchSampleVm
//                     {
//                         AssayRequestComments = ar.Comments,
//                         AssayRequestId = ar.Id,
//                         BatchSampleNr = sample.LabSampleNr.ToString(),
//                         ClientName = sample.Manifest.ClientStateLicense.Client.Name,
//                         //ClientLicense = sample.Manifest.ClientStateLicense.LicenseNumber,
//                         Dilution = ar.Dilution ?? prepBatchSop.DefaultDilution,
//                         ExtractionVolumeMl = ar.ExtractionVolumeMl ?? prepBatchSop.DefaultExtractionVolumeMl,
//                         ItemCategoryName = sample.ItemCategory.Name,
//                         ItemTypeName = sample.ItemCategory.ItemType.Name,
//                         LabSampleNr = sample.LabSampleNr.ToString(),
//                         MetrcPackageNr = sample.MetrcPackageNr,
//                         NumberOfReplicates = ar.NumberOfReplicates,
//                         PanelNeededBy = samplePanel.AssayRequests.Any(ar => ar.FromManifest) ? samplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                         RepNumber = 1,
//                         Retest = sample.Retest,
//                         Rush = samplePanel.AssayRequests.Any(ar => ar.FromManifest && ar.Rush),
//                         SampleId = sample.Id,
//                         SampleNeededBy = sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                         SampleTypeName = sample.ManifestSampleType.Name,
//                         SampleWeightG = ar.NominalWeightG ?? prepBatchSop.NominalWeightG
//                     }
//                 })
//                .Where(whereClause)
//                .Distinct();

//            var result = potentialSamples;
//            var q1 = result.ToQueryString();
//            return result;
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    public IQueryable<NotBatchedSamplesDto> BatchedSamples(NCLimsContext ctx, int? batchSopId = null)
//    {
//        Guard.Against.Null(ctx);

//        try
//        {
//            Expression<Func<NotBatchedSamplesDto, bool>> whereClause = dto => true;

//            if (batchSopId != null)
//                whereClause = dto => dto.BatchSopId == batchSopId;

//            //var batchedSamples = (from pb in ctx.PrepBatches.AsNoTracking()
//            //                      join bs in ctx.BatchManifestSamples on pb.Id equals bs.BatchId
//            //                      join bSop in ctx.PrepBatchSops on pb.PrepBatchSopId equals bSop.Id
//            //                      join s in ctx.Samples on bs.SampleId equals s.Id
//            //                      join sp in ctx.SamplePanels on s.Id equals sp.SampleId
//            //                      join p in ctx.Panels on sp.PanelId equals p.Id
//            //                      join pg in ctx.PanelGroups on p.PanelGroupId equals pg.Id
//            //                      join ar in ctx.AssayRequests on bs.AssayRequestId equals ar.Id
//            //                      join mstbs in ctx.ManifestSampleTypesPrepBatchSops on
//            //                          new
//            //                          {
//            //                              ManifestSampleTypeId = s.ManifestSampleTypeId.GetValueOrDefault(),
//            //                              PrepBatchSopId = bSop.Id,
//            //                              PanelGroupId = pg.Id
//            //                          }
//            //                          equals
//            //                          new
//            //                          {
//            //                              ManifestSampleTypeId = mstbs.ManifestSampleTypeId,
//            //                              PrepBatchSopId = mstbs.PrepBatchSopId,
//            //                              PanelGroupId = mstbs.PanelGroupId
//            //                          }
//            //                      select new NotBatchedSamplesDto()
//            //                      {
//            //                          PanelGroupId = pg.Id,
//            //                          BatchSopId = bSop.Id,
//            //                          SampleId = s.Id,
//            //                          Sample = new PrepBatchSampleVm
//            //                          {
//            //                              AssayRequestComments = ar.Comments,
//            //                              AssayRequestId = ar.Id,
//            //                              BatchId = bs.BatchId,
//            //                              BatchPosition = bs.BatchPosition,
//            //                              BatchSampleNr = bs.BatchSampleNr,
//            //                              ClientLicense = s.Manifest.ClientStateLicense.LicenseNumber,
//            //                              ClientName = s.Manifest.ClientStateLicense.Client.Name,
//            //                              Comments = bs.Comments,
//            //                              Description = bs.Description,
//            //                              Dilution = bs.Dilution,
//            //                              ItemCategoryName = s.ItemCategory.Name,
//            //                              ItemTypeName = s.ItemCategory.ItemType.Name,
//            //                              ExtractionVolumeL = bs.ExtractionVolumeL,
//            //                              LabSampleNr = s.LabSampleNr.ToString(),
//            //                              MetrcPackageNr = s.MetrcPackageNr,
//            //                              NumberOfReplicates = ar.NumberOfReplicates,
//            //                              PanelNeededBy = ar.NeededBy,
//            //                              PrepBatchSampleType = PrepBatchSampleType.Assigned,
//            //                              RepNumber = bs.RepNumber,
//            //                              Retest = s.Retest,
//            //                              Rush = ar.Rush,
//            //                              SampleId = s.Id,
//            //                              SampleNeededBy = s.NeededBy,
//            //                              SampleTypeName = s.ManifestSampleType.Name,
//            //                              SampleWeightG = bs.SampleWeightG,
//            //                          },
//            //                          PanelGroupName = pg.Name,
//            //                          BatchSopName = bSop.FullName,
//            //                      }).Where(whereClause).Distinct();  // Is distinct to remove duplicated SamplePanels caused by two or more panels associated to one PanelGroup

//            var batchedSamples =
//                (from batchSample in ctx.PrepBatchManifestSamples.AsNoTracking()
//                 let prepBatch = batchSample.PrepBatch
//                 let prepBatchSop = prepBatch.PrepBatchSop
//                 let assayRequest = batchSample.AssayRequest
//                 let samplePanel = assayRequest.SamplePanel
//                 let manifestSample = samplePanel.Sample
//                 let manifest = manifestSample.Manifest
//                 let clientStateLicense = manifest.ClientStateLicense
//                 let panelGroup = samplePanel.Panel.PanelGroup
//                 select new NotBatchedSamplesDto
//                 {
//                     PanelGroupId = panelGroup.Id,
//                     PanelGroupName = panelGroup.Name,
//                     BatchSopId = prepBatchSop.Id,
//                     BatchSopName = prepBatchSop.Name,
//                     BatchSopFullName = prepBatchSop.FullName,
//                     SampleId = manifestSample.Id,
//                     Sample = new PrepBatchSampleVm
//                     {
//                         AssayRequestComments = assayRequest.Comments,
//                         AssayRequestId = assayRequest.Id,
//                         BatchId = assayRequest.PrepBatchId ?? 0,
//                         BatchPosition = batchSample.BatchPosition,
//                         BatchSampleNr = batchSample.BatchSampleNr,
//                         //ClientLicense = manifest.ClientStateLicense.LicenseNumber,
//                         ClientName = manifest.ClientStateLicense.Client.Name,
//                         Comments = batchSample.Comments,
//                         Description = batchSample.Description,
//                         Dilution = batchSample.Dilution,
//                         ItemCategoryName = manifestSample.ItemCategory.Name,
//                         ItemTypeName = manifestSample.ItemCategory.ItemType.Name,
//                         ExtractionVolumeMl = batchSample.ExtractionVolumeMl,
//                         LabSampleNr = manifestSample.LabSampleNr.ToString(),
//                         MetrcPackageNr = manifestSample.MetrcPackageNr,
//                         NumberOfReplicates = assayRequest.NumberOfReplicates,
//                         PanelNeededBy = assayRequest.NeededBy,
//                         PrepBatchSampleType = PrepBatchSampleType.Assigned,
//                         RepNumber = batchSample.RepNumber,
//                         Retest = manifestSample.Retest,
//                         Rush = assayRequest.Rush,
//                         SampleId = manifestSample.Id,
//                         SampleNeededBy = manifestSample.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? manifestSample.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                         SampleTypeName = manifestSample.ManifestSampleType.Name,
//                         SampleWeightG = batchSample.SampleWeightG
//                     }
//                 })
//                .Where(whereClause)
//                .Distinct();

//            var result = batchedSamples;
//            var q2 = result.ToQueryString();
//            return result;
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }
//}