//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Ardalis.GuardClauses;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using NCLims.Business.FileStorage;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Business.Lims6000.LabAssets;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Lims6000;

//namespace NCLims.NewBatchTests;

//public class TerpeneDataLoadService
//{
//    private readonly INCLimsContextFactory _ncLimsContextFactory;
//    private readonly IPrepBatchService _prepBatchService;
//    private readonly IAnalyticalBatchService _analyticalBatchService;
//    private readonly NewBatchTestHelper _newBatchTestHelper;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _fileStorageFolder;
//    private readonly InstrumentFileImportService _instrumentFileImportService;
//    private readonly INBAnalysisService _analysisService;
//    private readonly ILabAssetsService _labAssetService;

//    private int[] labSampleNrs1 = [
//        123733,
//        123734,
//        123735,
//        123736,
//        123762,
//        123763
//    ];

//    private int[] labSampleNrs2 = [
//        123778,
//        123789,
//        123793,
//        123797,
//        123800,
//        123801,
//        123802,
//        123805,
//        123816,
//        123817,
//        123818,
//        123819
//    ];


//    private readonly Guid TestTag = Guid.Parse("e457795f-b70c-4440-8beb-8cdbe2c17c40");

//    public TerpeneDataLoadService(
//        INCLimsContextFactory ncLimsContextFactory,
//        IPrepBatchService prepBatchService,
//        IAnalyticalBatchService analyticalBatchService,
//        NewBatchTestHelper newBatchTestHelper,
//        IFileStorageService fileStorageService,
//        AzureFileStorageFolder fileStorageFolder,
//        InstrumentFileImportService instrumentFileImportService,
//        INBAnalysisService analysisService,
//        ILabAssetsService labAssetService)
//    {
//        _ncLimsContextFactory = ncLimsContextFactory;
//        _prepBatchService = prepBatchService;
//        _analyticalBatchService = analyticalBatchService;
//        _newBatchTestHelper = newBatchTestHelper;
//        _fileStorageService = fileStorageService;
//        _fileStorageFolder = fileStorageFolder;
//        _instrumentFileImportService = instrumentFileImportService;
//        _analysisService = analysisService;
//        _labAssetService = labAssetService;

//        _prepBatchService.TestTag = TestTag;
//        _analyticalBatchService.TestTag = TestTag;
//    }

//    //public async Task DoItAll()
//    //{
//    //    await using var ctx = _ncLimsContextFactory.Create;

//    //    var sampleNrs = labSampleNrs1.Concat(labSampleNrs2);

//    //    foreach (var sample in sampleNrs)
//    //        await DeleteAllNewBatchStuff(sample);

//    //    var termSamplePanels = await ctx.SamplePanels
//    //        .Include(sp => sp.Sample)
//    //        .Where(sp => 
//    //            sampleNrs.Contains(sp.Sample.LabSampleNr)
//    //            && sp.Panel.PanelType == Panel.PanelTypes.Terpenes
//    //            && sp.Sample.ReceivedOn < new DateTime(2024, 11, 1))
//    //        .ToListAsync();
         
//    //    //var reasonId = await ctx.Reasons
//    //    //    .Where(r =>
//    //    //        r.Name == "From Manifest"
//    //    //            && r.LabId == 1001)
//    //    //    .Select(r => r.Id)
//    //    //    .SingleAsync();

//    //    var manifestSampleType = await ctx.ManifestSampleTypes
//    //        .SingleAsync(m => 
//    //            m.Slug == "Conc"
//    //            && m.LabId == 1001);

//    //    var assayRequests = new List<AssayRequest>();
//    //    foreach (var samplePanel in termSamplePanels)
//    //    {
//    //        var assayRequest = new AssayRequest()
//    //        {
//    //            FromManifest = true, 
//    //            NumberOfReplicates = 1, 
//    //            Comments = "xTerpenesTestx",
//    //            ManifestSampleTypeId = manifestSampleType.Id
//    //        };
//    //        assayRequests.Add(assayRequest);
//    //        samplePanel.AssayRequests.Add(assayRequest);
//    //        samplePanel.Sample.ManifestSampleTypeId = manifestSampleType.Id;
//    //    }

//    //    await ctx.SaveChangesAsync();

//    //    var assayRequestsForFirstPrepBatch = assayRequests
//    //        .Where(ar => labSampleNrs1.Contains(ar.SamplePanel.Sample.LabSampleNr))
//    //        .ToList();

//    //    var prepBatch1 = await CreatePrepBatch(assayRequestsForFirstPrepBatch);

//    //    var assayRequestsForSecondPrepBatch = assayRequests
//    //        .Where(ar => labSampleNrs2.Contains(ar.SamplePanel.Sample.LabSampleNr))
//    //        .ToList();

//    //    var prepBatch2 = await CreatePrepBatch(assayRequestsForSecondPrepBatch);

//    //    var analyticalBatchSopId =
//    //        await _analyticalBatchService.EffectiveAnalyticalBatchSopId(prepBatch1.PrepBatchSopId, DateTime.Today);

//    //    var analyticalBatch = await _analyticalBatchService.UpsertAnalyticalBatch(
//    //        analyticalBatchSopId, null, [prepBatch1.Id, prepBatch2.Id]);

//    //    await ctx.SaveChangesAsync();

//    //    await ImportTerpeneDataFiles(prepBatch1.LabBatchId, prepBatch2.LabBatchId, analyticalBatch.LabBatchId);
//    //}

//    private async Task<PrepBatch> CreatePrepBatch(List<AssayRequest> assayRequests)
//    {
  
//        var prepBatchSopId =
//            await _prepBatchService.FindEffectivePrepBatchSopId(assayRequests.First());

//        var prepBatchVm = new PrepBatchVm { PrepBatchSopId = prepBatchSopId };

//        var prepBatchSampleVms = assayRequests
//            .Select(ar => new PrepBatchSampleVm
//            {
//                AssayRequestId = ar.Id,
//                SampleId = ar.SamplePanel.SampleId,
//                NumberOfReplicates = 1,
//                BatchSampleNr = ar.SamplePanel.Sample.LabSampleNr.ToString()
//            }).ToList();

//        prepBatchVm.Samples = prepBatchSampleVms;

//        var prepBatch = await _prepBatchService.UpsertPrepBatch(prepBatchVm);
//        return prepBatch;
//    }

//    private async Task ImportTerpeneDataFiles(string prepBatch1Nr, string prepBatch2Nr, string analyticalBatchNr)
//    {
//        var dataFileNames = new[] 
//        {
//            "SSC_1262024_002.txt:[anBatch]-SSC",
//            "SBIS_1262024_003.txt:[anBatch]-SBIS",
//            "ICV_1262024_004.txt:[anBatch]-ICV",
//            "PR87374-RBIS_1262024_017.txt:[prepBatch1]-RBIS",
//            "123733_1262024_004.txt",
//            "123734_1262024_005.txt",
//            "123735_1262024_006.txt",
//            "123736_1262024_007.txt",
//            "123736-DUP_1262024_002.txt:[prepBatch1Dup]",
//            "123762_1262024_008.txt",
//            "123763_1262024_009.txt",

//            "PR87375-RBIS_1262024_001.txt:[prepBatch2]-RBIS",
//            "123778_1262024_019.txt",
//            "123789_1262024_020.txt",
//            "123793_1262024_021.txt",
//            "123797_1262024_022.txt",
//            "123800_1262024_023.txt",
//            "123801_1262024_024.txt",
//            "123802_1262024_025.txt",
//            "123805_1262024_010.txt",
//            "123805-DUP_1262024_018.txt:[prepBatch2Dup]",
//            "123816_1262024_011.txt",
//            "123817_1262024_012.txt",
//            "123818_1262024_013.txt",
//            "123819_1262024_014.txt",
//            "AN87408-ICV2_1262024_015.txt:[anBatch]-ICV2",
//            "AN87408-SBIS2_1262024_016.txt:[anBatch]-SBIS2"
//        };

//        var fileNameBase = "Ohio.Terpenes - Shimadzu GCMS.";

//        // Find the duplicate partner in each prep batch
//        var dupPartner1 = await FindDuplicateSampleName(prepBatch1Nr);
//        var dupPartner2 = await FindDuplicateSampleName(prepBatch2Nr);

//        foreach (var dataFileName in dataFileNames)
//        {
//            Debug.WriteLine("------------------------------------------------ " + dataFileName);
//            var fields = dataFileName.Split(':', StringSplitOptions.RemoveEmptyEntries);
//            var fileName = fields[0];
//            var signal = fields.Length > 1 ? fields[1] : string.Empty;

//            var newSignal = signal
//                .Replace("[prepBatch1]", prepBatch1Nr)
//                .Replace("[prepBatch2]", prepBatch2Nr)
//                .Replace("[anBatch]", analyticalBatchNr)
//                .Replace("[prepBatch1Dup]", dupPartner1)
//                .Replace("[prepBatch2Dup]", dupPartner2);

//            var fileNames = _newBatchTestHelper.GetResourceTestFileNames("Ohio", fileName);

//            var dataFile = _newBatchTestHelper.ReadTextFileFromResource(fileNames.First());

//            if (dataFile.IsNullOrEmpty())
//                throw new NotFoundException($"File not found in dll resources.", $"{fileName}");

//            if (!signal.IsNullOrEmpty())
//                dataFile = _newBatchTestHelper.EditInstrumentFileValue(dataFile, "Sample Name", '\t', newSignal);

//            var justFileName = Path.GetFileName(fileName);

//            await using var ctx = _ncLimsContextFactory.Create;

//            var analyticalSampleId = await _instrumentFileImportService.ImportInstrumentDataTextFile(
//                dataFile,
//                justFileName,
//                1001,
//                "NCTL",
//                ctx);

//            await ctx.SaveChangesAsync();

//            Debug.WriteLine($"FileName: {justFileName}");

//            await _analysisService.Analyze(analyticalSampleId, DateTime.Today, true);
//        }
//    }

//    private async Task<string?> FindDuplicateSampleName(string prepBatch1Nr)
//    {
//        await using var ctx = _ncLimsContextFactory.Create;

//        var dupSampleName = await ctx.PrepBatchSamples
//            .Where(s => 
//                s.BatchSampleNr.Contains("DUP")
//                && s.PrepBatch.LabBatchId == prepBatch1Nr)
//            .Select(s => s.BatchSampleNr)
//            .SingleOrDefaultAsync();

//        return dupSampleName;
//    }

//    public async Task DeleteAllNewBatchStuff(int legacyLabBatchSampleNr)
//    {
//        await using var ctx = _ncLimsContextFactory.Create;
//        await using var transaction = await ctx.Database.BeginTransactionAsync();

//        await ctx.Database.ExecuteSqlRawAsync(@$"
//                declare @legacyLabSampleNr int = {legacyLabBatchSampleNr}

//                declare @analyticalBatchIds table (abId int)
//                declare @prepBatchIds table (pbId int)

//                insert into @prepBatchIds
//                select pb.Id 
//                from Batch pb 
//                where pb.disc = 'prep'
//                and pb.TestTag = '{TestTag}'
//                and pb.TestTag is not null

//                select * from @prepBatchIds

//                insert into @analyticalBatchIds
//                select ab.Id
//                from Batch ab
//                where ab.disc = 'ana'
//                and ab.TestTag = '{TestTag}'
//                and ab.TestTag is not null

//                select * from @analyticalBatchIds

//                delete insa
//                from InstrumentSampleAnalyte insa
//                join InstrumentSample ins on insa.InstrumentSampleId = ins.Id
//                join AnalyticalBatchSample abs on ins.AnalyticalBatchSampleId = abs.Id
//                join @analyticalBatchIds abids on abs.AnalyticalBatchId = abids.abId

//                declare @instrumentFileIds table (insfid int)

//                insert into @instrumentFileIds
//                select ins.Id
//                from InstrumentSample ins 
//                join AnalyticalBatchSample abs on ins.AnalyticalBatchSampleId = abs.Id
//                join @analyticalBatchIds abids on abs.AnalyticalBatchId = abids.abId

//                delete fs
//                from FileStorage fs
//                join @instrumentFileIds insfids on fs.InstrumentFileId = insfids.insfid

//                delete insan
//                from InstrumentSampleAnalyte insan
//                join InstrumentSample ins on insan.InstrumentSampleId = ins.Id
//                join InstrumentFile insf on ins.InstrumentFileId = insf.Id
//                join @instrumentFileIds insfids on insf.Id = insfids.insfid

//                delete ins
//                from InstrumentSample ins 
//                join AnalyticalBatchSample abs on ins.AnalyticalBatchSampleId = abs.Id
//                join @analyticalBatchIds abids on abs.AnalyticalBatchId = abids.abId

//                delete insf
//                from InstrumentFile insf
//                join @instrumentFileIds ifids on insf.Id = ifids.insfid

//                delete absa
//                --select absa.*
//                from AnalyticalBatchSampleAnalyteResult absa
//                join AnalyticalBatchSample abss on absa.AnalyticalBatchSampleId = abss.id
//                join @analyticalBatchIds abid on abss.AnalyticalBatchId = abid

//                delete abss
//                --select abss.*
//                from AnalyticalBatchSample abss
//                join @analyticalBatchIds abids on abss.AnalyticalBatchId = abids.abId

//                delete pbs
//                from PrepBatchSample pbs 
//                join @prepBatchIds pbids on pbs.PrepBatchId = pbids.pbId

//                delete bo
//                from BatchObject bo
//                join @prepBatchIds pbids on bo.BatchId = pbids.pbId

//                delete ar
//                from AssayRequest ar
//                join @prepBatchIds pbids on ar.PrepBatchId = pbids.pbId

//                delete ar
//                from AssayRequest ar
//                join SamplePanel sp on ar.SamplePanelId = sp.Id
//                join Sample s on sp.SampleId = s.Id
//                where s.LabSampleNr = @legacyLabSampleNr

//                delete bo
//                from BatchObject bo 
//                join @analyticalBatchIds abids on bo.BatchId = abids.AbId

//              delete bo
//                from BatchObject bo 
//                join @prepBatchIds pbids on bo.BatchId = pbids.PbId


//                delete ab
//                from Batch ab 
//                left join @analyticalBatchIds abids on ab.Id = abids.abId

//                delete pb
//                from Batch pb 
//                left join @prepBatchIds pbids on pb.Id = pbids.PbId

                 
//                delete sagr
//                from SampleAnalyteAggregateResult sagr
//                join SamplePanel sp on sagr.SamplePanelId = sp.Id
//                join Sample s on sp.SampleId = s.Id
//                where s.LabSampleNr = @legacyLabSampleNr
//                ");

//        await transaction.CommitAsync();
//    }
//}