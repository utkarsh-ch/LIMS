//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NCLims.Models.Lims6000;

//namespace NCLims.Business.Lims6000;

//public interface IPrepBatchBenchSheetService
//{
//    Task<PrepBatchBenchSheetVm> GetPrepBatchBenchSheet(int prepBatchId);
//    Task UpsertPrepBatchBenchSheet(PrepBatchBenchSheetVm vm);
//}

//public class PrepBatchBenchSheetService : IPrepBatchBenchSheetService
//{
//    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly IPrepBatchService _prepBatchService;
//    private readonly ISelectorService _selectorService;
//    private readonly IMoistureContentService _moistureContentService;

//    public PrepBatchBenchSheetService(
//        INCLimsContextFactory ctxFactory,
//        IPrepBatchService prepBatchService,
//        ISelectorService selectorService,
//        IMoistureContentService moistureContentService)
//    {
//        _ctxFactory = ctxFactory;
//        _prepBatchService = prepBatchService;
//        _selectorService = selectorService;
//        _moistureContentService = moistureContentService;
//    }

//    public async Task<PrepBatchBenchSheetVm> GetPrepBatchBenchSheet(int prepBatchId)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var ret = await PrepBatchBenchSheetVm.FetchBatchBenchSheetVms(
//            prepBatchId,
//            ctx,
//            _selectorService,
//            _moistureContentService);
//        return ret;
//    }

//    public async Task UpsertPrepBatchBenchSheet(PrepBatchBenchSheetVm vm)
//    {
//        if (vm == null) throw new ArgumentNullException(nameof(vm));

//        await using var ctx = _ctxFactory.Create;
//        var prepBatchGraph = await _prepBatchService.FetchPrepBatchGraph(vm.PrepBatchId, ctx);

//        BatchObject.UpdateWritableSingleValueBatchObjects(vm.SingleValuedBatchObjects, prepBatchGraph.BatchObjects.OfType<SingleValueBatchObject>());
//        UpdateSampleTable(vm.PrepBatchSamples, prepBatchGraph.PrepBatchSamples);
//        UpdatePrepBatch(vm, prepBatchGraph);

//        await ctx.SaveChangesAsync();
//    }

//    private void UpdatePrepBatch(PrepBatchBenchSheetVm vm, PrepBatch prepBatchGraph)
//    {
//        prepBatchGraph.AnalystNotes = vm.AnalystNotes;
//    }

//    private void UpdateSampleTable(
//         IEnumerable<PrepBatchBenchSheetSampleVm> vmPrepBatchSamples,
//         IEnumerable<PrepBatchSample> prepBatchSamples)
//    {
//        if (vmPrepBatchSamples == null) throw new ArgumentNullException(nameof(vmPrepBatchSamples));
//        if (prepBatchSamples == null) throw new ArgumentNullException(nameof(prepBatchSamples));
//        if (vmPrepBatchSamples.Count() != prepBatchSamples.Count())
//            throw new InvalidOperationException($"Vm count is not equal to sample count in prepBatch.");

//        foreach (var sampleVm in vmPrepBatchSamples)
//        {
//            var sample = prepBatchSamples.Single(s => s.Id == sampleVm.PrepBatchSampleId);
//            sampleVm.UpdatePrepBatchSample(sample);
//        }
//    }
//}