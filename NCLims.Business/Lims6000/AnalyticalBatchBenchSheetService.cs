//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Data;
//using NCLims.Models.Lims6000;
//using NCLims.Models.Lims6000.Analytical;

//namespace NCLims.Business.Lims6000;

//public interface IAnalyticalBatchBenchSheetService
//{
//    Task<AnalyticalBatchBenchSheetVm> FetchAnalyticalBatchBenchSheetVm(int analyticalBatchId);
//}

//public class AnalyticalBatchBenchSheetService : IAnalyticalBatchBenchSheetService
//{
//    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly ISelectorService _selectorService;
//    private readonly IMoistureContentService _moistureContentService;
//    private readonly IAnalyticalBatchService _analyticalBatchService;

//    public AnalyticalBatchBenchSheetService(
//        INCLimsContextFactory ctxFactory,
//        ISelectorService selectorService,
//        IMoistureContentService moistureContentService,
//        IAnalyticalBatchService analyticalBatchService
//        )
//    {
//        _ctxFactory = ctxFactory;
//        _selectorService = selectorService;
//        _moistureContentService = moistureContentService;
//        _analyticalBatchService = analyticalBatchService;
//    }

//    public async Task<AnalyticalBatchBenchSheetVm> FetchAnalyticalBatchBenchSheetVm(int analyticalBatchId)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var vm = await AnalyticalBatchBenchSheetVm.FetchBenchSheetVms(analyticalBatchId, ctx, _selectorService, _moistureContentService);
//        return vm;
//    }

//    public async Task UpsertAnalyticalBatchBenchSheet( AnalyticalBatchBenchSheetVm vm)
//    {
//        if (vm == null) throw new ArgumentNullException(nameof(vm));
//        await using var ctx = _ctxFactory.Create;

//        var anBatchGraph = await _analyticalBatchService.FetchAnalyticalBatchGraph(vm.AnalyticalBatchId, null, ctx);

//        BatchObject.UpdateWritableSingleValueBatchObjects(vm.SingleValuedBatchObjects, anBatchGraph.BatchObjects.OfType<SingleValueBatchObject>());
//        UpdateSampleTable(vm.AnalyticalBatchSamples, anBatchGraph.AnalyticalBatchSamples);
//        UpdateAnalyticalBatch(vm, anBatchGraph);
//    }

//    private void UpdateAnalyticalBatch(AnalyticalBatchBenchSheetVm vm, AnalyticalBatch anBatchGraph)
//    {
//        anBatchGraph.AnalystNotes = vm.AnalystNotes;
//    }

//    private void UpdateSampleTable(
//         IEnumerable<AnalyticalBatchSampleVm> vmAnalyticalBatchSamples,
//         IEnumerable<AnalyticalBatchSample> analyticalBatchSamples)
//    {
//        if (vmAnalyticalBatchSamples == null) throw new ArgumentNullException(nameof(vmAnalyticalBatchSamples));
//        if (analyticalBatchSamples == null) throw new ArgumentNullException(nameof(analyticalBatchSamples));
//        if (vmAnalyticalBatchSamples.Count() != analyticalBatchSamples.Count())
//            throw new InvalidOperationException($"Vm count is not equal to sample count in anBatch.");

//        foreach (var sampleVm in vmAnalyticalBatchSamples)
//        {
//            var sample = analyticalBatchSamples.Single(s => s.Id == sampleVm.AnalyticalBatchSampleId);
//            //if (sample is AnalyticalBatchPrepSample prepSample)
//            //    sampleVm.UpdateAnalyticalBatchSample(prepSample);
//        }
//        throw new NotImplementedException();
//    }
//}