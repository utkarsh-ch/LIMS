//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Permissions;
//using System.Threading.Tasks;
//using EnumerableExtensions;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;

//namespace NCLims.Business;

//public class SampleService
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly ILabTimeService _labTimeService;

//    public SampleService(NCLimsContextFactory ctxFactory, ILabTimeService labTimeService)
//    {
//        _ctxFactory = ctxFactory;
//        _labTimeService = labTimeService;
//    }

//    public async Task<List<MetrcReportablePanels>> GetMetrcReportablePanels(IEnumerable<int> sampleIds)
//    {
//        if (!sampleIds.Any()) return new List<MetrcReportablePanels>();
//        await using var ctx = _ctxFactory.Create;
//        var ret = await (from sp in ctx.SamplePanels
//                         let sample = sp.Sample
//                         let labStateId = sp.Sample.Manifest.Lab.StateId
//                         let itemCategory = sample.ItemCategory
//                         let itemTypeId = itemCategory.ItemTypeId
//                         where sampleIds.Contains(sp.SampleId)
//                               && sp.SamplePanelAnalytes.SelectMany(spa => spa.Analyte.AnalyteStateFileFormats)
//                                   .Any(asf =>
//                                       asf.StateId == labStateId
//                                       && (asf.ItemCategoryId == null || asf.ItemCategoryId == itemCategory.Id)
//                                       && (asf.ItemType == null || asf.ItemTypeId == itemTypeId))
//                         select new MetrcReportablePanels
//                         {
//                             SampleId = sp.SampleId,
//                             Slug = sp.Panel.Slug
//                         }).ToListAsync();
//        return ret;
//    }

//    // Call this whenever sample panel is edited and saved.
//    // Call after LabBatchSamplePanel.Status = LabBatchSamplePanel.Complete
//    public async Task ManageEarlyStartStateFlags(int sampleId)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var sample = await ctx.Samples
//            .Include(s => s.Lab)
//            .Include(s => s.SamplePanels)
//            .SingleOrDefaultAsync(s => s.Id == sampleId);

//        if (sample is null) throw new InvalidOperationException($"Sample with Id: {sampleId} not found.");

//        if (sample.Lab.Slug == "NCTL")
//        {
//            var initialDeferred = sample.EarlyStartDeferred;

//            // Clear the sample.EarlyStartDeferred flag if all the Early Start panels have completed or passed.
//            var earlyStartPanels = sample.SamplePanels.Where(sp => sp.IsEarlyStart).ToList();
//            var allEarlyStartPanelsCompletedOrPassed = earlyStartPanels
//                .All(sp =>
//                    sp.PanelPassFail == PassFailComplete.Complete 
//                    || sp.PanelPassFail == PassFailComplete.Pass);

//            sample.EarlyStartDeferred = !allEarlyStartPanelsCompletedOrPassed;

//            if (initialDeferred is true && sample.EarlyStartDeferred is false)
//            {
//                var testCatId = sample.SamplePanels.Where(sp => sp.TestCategoryId != null).Select(t => t.TestCategoryId).FirstOrDefault();
//                var panelIds = sample.SamplePanels.Select(t => (int?)t.Id).ToList();
//                var newNeededBy = await _labTimeService.GetTAT(testCatId, panelIds, sample.LabId, false, true);
//                sample.NeededBy = newNeededBy;
//                foreach (var samplePanel in sample.SamplePanels)
//                {
//                    if (samplePanel.IsEarlyStart is false)
//                        samplePanel.NeededBy = newNeededBy;
//                }
//            }

//            await ctx.SaveChangesAsync();
//        }
//    }
//}

//public class MetrcReportablePanels
//{
//    public int SampleId { get; set; }
//    public string Slug { get; set; }
//}

//public enum SampleCompletion
//{
//    NothingPending = 1,
//    TestsPending = 2
//}

//public static class SampleExtension
//{
//    public static IQueryable<Sample> MetrcReportSampleCompletion(this IQueryable<Sample> samples,
//        SampleCompletion sampleCompletion, int? daysSelected)
//    {
//        var ret =
//            from s in samples
//            let samplePanels = s.SamplePanels.Where(sp => !sp.Exclude)


//            let samplePanelsNotReportedToMetrc = samplePanels.Any(sp => !sp.ReportHistories.Any(rh => rh.SamplePanelId == sp.Id))


//            let withNoPendingBsOrMetrc = sampleCompletion == SampleCompletion.NothingPending
//            let withPendingBatchSamples = sampleCompletion == SampleCompletion.TestsPending

//            where samplePanels.Any()
//                  && (
//                      (withNoPendingBsOrMetrc && !samplePanelsNotReportedToMetrc)
//                      || (withPendingBatchSamples && samplePanelsNotReportedToMetrc)
//                  )
//                  &&
//                  (
//                  (daysSelected != 0) ? s.ReceivedOn >= DateTime.Today.AddDays(Convert.ToDouble(-daysSelected)) : true
//                  )

//            select s;
//        return ret;
//    }


//}