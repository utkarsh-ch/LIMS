//using Ardalis.GuardClauses;
//using ClosedXML.Excel;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business.FileStorage;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;
//using NCLims.Utilities;
//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace NCLims.Business
//{
//    public interface IManifestReportService
//    {
//        Task<byte[]> GetReport(string metrcManifestId, int labId);
//    }
//    public class ManifestReportService : IManifestReportService
//    {
//        private readonly INCLimsContextFactory _ctxFactory;
//        private readonly IFileStorageService _fileStorageService;
//        private readonly AzureFileStorageFolder _azureFileStorageFolder;
//        private readonly ManifestService _manifestService;
//        private readonly string _additionalTests = "Additional Tests";
//        private readonly string _researchAndDevelopment = "Research/Development";
//        protected List<string> VoluntaryTestCategories = new List<string>() { "Voluntary Testing - Terpenes (Plant Material)", "Voluntary Testing - Terpenes (Processed Products)" };
//        public ManifestReportService(NCLimsContextFactory ctxFactory, IFileStorageService fileStorageService, AzureFileStorageFolder azureFileStorageFolder, ManifestService manifestService)
//        {
//            Guard.Against.Null(ctxFactory, nameof(ctxFactory));

//            _ctxFactory = ctxFactory;
//            _fileStorageService = fileStorageService;
//            _azureFileStorageFolder = azureFileStorageFolder;
//            _manifestService = manifestService;
//        }

//        public async Task<byte[]> GetReport(string metrcManifestId, int labId)
//        {
//            var reportAsBytes = await PrepareXlsxBytes(metrcManifestId, labId);

//            return reportAsBytes;
//        }
//        private async Task<byte[]> PrepareXlsxBytes(string metrcManifestId, int labId)
//        {
//            await using var ctx = _ctxFactory.Create;

//            var manifest = await ctx.Manifests
//                .Include(x => x.Lab)
//                .Include(x => x.ClientStateLicense)
//                .ThenInclude(x => x.Client)
//                .Include(x => x.TransferMetrc)
//                .SingleOrDefaultAsync(m =>
//                    m.MetrcManifestId == metrcManifestId
//                    && m.LabId == labId);

//            var samples = await ctx.Samples
//                .Include(x => x.ItemCategory)
//                .Include(x => x.SamplePanels)
//                .ThenInclude(x => x.TestCategory)
//                .Include(x => x.SamplePanels)
//                .ThenInclude(x => x.Panel)
//                .Include(x => x.SamplePanels)
//                .ThenInclude(x => x.SamplePanelAnalytes)
//                .ThenInclude(x=>x.Analyte).
//                Where(s => 
//                    s.ManifestId == manifest.Id 
//                    && s.LabId == labId)
//                .ToListAsync();

//            using var wbook = new XLWorkbook();

//            var worksheet = wbook.AddWorksheet("Sheet1");

//            //worksheet.Cell(1, 1).Value = "Manifest #";
//            //worksheet.Cell(1, 2).Value = "License";
//            worksheet.Cell(1, 1).Value = "CC ID #";
//            worksheet.Cell(1, 2).Value = "LIMS #";
//            worksheet.Cell(1, 3).Value = "Package";
//            worksheet.Cell(1, 4).Value = "Tests";
//            worksheet.Cell(1, 5).Value = "CoA Due Date";
//            worksheet.Cell(1, 6).Value = "Source Harvest(s)";
//            worksheet.Cell(1, 7).Value = "Source Package(s)";
//            worksheet.Cell(1, 8).Value = "Item";
//            worksheet.Cell(1, 9).Value = "Category";
//            worksheet.Cell(1, 10).Value = "Item Strain";
//            worksheet.Cell(1, 11).Value = "Shipped Quantity";
//            worksheet.Cell(1, 12).Value = "Gross Weight";
//            worksheet.Cell(1, 13).Value = "Notes";
//            worksheet.Cell(1, 14).Value = "THC Target";
//            worksheet.Cell(1, 15).Value = "CBD Target";
//            worksheet.Cell(1, 16).Value = "Driver Vehicle License Number";
//            DateTime receivedDate = DateTime.Now;
//            for (int row = 1; row <= samples.Count(); row++)
//            {
//                var sample = samples[row - 1];
//                var tests = await GetTests(sample);

//                //worksheet.Cell(row + 1, 1).SetValue<string>(manifest.MetrcManifestId);
//                //worksheet.Cell(row + 1, 2).Value = manifest.ClientStateLicense.LicenseNumber;
//                worksheet.Cell(row + 1, 1).SetValue($".{sample.ConfidentCannabisId?.Split('.')[1]}");
//                worksheet.Cell(row + 1, 2).Value = sample.LabSampleNr;
//                worksheet.Cell(row + 1, 3).Value = sample.MetrcPackageNr;
//                worksheet.Cell(row + 1, 4).Value = tests;
//                worksheet.Cell(row + 1, 5).Value = sample.SamplePanels
//                    .SelectMany(sp => sp.AssayRequests)
//                    .Any(ar => ar.FromManifest) ? sample.SamplePanels
//                    .SelectMany(sp => sp.AssayRequests)
//                    .Where(ar => ar.FromManifest)
//                    .Max(ar => ar.NeededBy)
//                    .ToString("MM/dd/yyyy", CultureInfo.InvariantCulture) : DateTime.MinValue;
//                worksheet.Cell(row + 1, 6).Value = sample.SourceHarvestInfo;
//                worksheet.Cell(row + 1, 7).Value = sample.SourcePackageNr;
//                worksheet.Cell(row + 1, 8).Value = sample.ItemBrand;
//                worksheet.Cell(row + 1, 9).Value = sample.ItemCategory.Name;
//                worksheet.Cell(row + 1, 10).Value = sample.Strain;
//                worksheet.Cell(row + 1, 11).Value = sample.ShippedQty;
//                worksheet.Cell(row + 1, 12).Value = sample.GrossWeightG;
//                worksheet.Cell(row + 1, 13).Value = sample.Notes;
//                worksheet.Cell(row + 1, 14).Value = GetTHCTarget(sample);
//                worksheet.Cell(row + 1, 15).Value = GetCBDTarget(sample);
//                worksheet.Cell(row + 1, 16).Value = manifest.DriverVehicleLicenseNumber;
//            }

//            var rowCount = samples.Count();

//            worksheet.Range($"A{rowCount + 4}:F{rowCount + 4}").Row(1).Merge();
//            worksheet.Range($"A{rowCount + 5}:C{rowCount + 5}").Row(1).Merge();
//            worksheet.Range($"A{rowCount + 6}:E{rowCount + 6}").Row(1).Merge();
//            worksheet.Range($"A{rowCount + 7}:C{rowCount + 7}").Row(1).Merge();

//            worksheet.Cell(rowCount + 4, 1).Value = ($"{manifest.ReceivedOn.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)}  {manifest.ClientStateLicense.Client.Name}  Manifest   {manifest.MetrcManifestId} / Confident Cannabis Order # {manifest.ConfidentCannabisId}");
//            worksheet.Cell(rowCount + 5, 1).Value = ($"CoA Completion Due Date: {(manifest.Samples.SelectMany(s => s.SamplePanels)
//                               .SelectMany(sp => sp.AssayRequests)
//                               .Any(ar => ar.FromManifest) ?
//                                manifest.Samples.SelectMany(s => s.SamplePanels)
//                               .SelectMany(sp => sp.AssayRequests)
//                               .Where(ar => ar.FromManifest)
//                              .Max(ar => ar.NeededBy).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture):DateTime.MinValue)}");
//            worksheet.Cell(rowCount + 6, 1).Value = "Sampling Method: NCTL SOP-230 Medical Marijuana Sampling Procedure";
//            worksheet.Cell(rowCount + 7, 1).Value = ($"Field Balance: {manifest.TransferMetrc?.VehicleLicensePlateNumber}");

//            FormatExcelWorksheet(worksheet);

//            var bytes = GetBytes(wbook);

//            string folderpath = Path.Combine(manifest.Lab.Slug, _azureFileStorageFolder.ManifestReportFolder);

//            var manifestReportFile = ToReportFile(manifest, ".xlsx", ReportType.ManifestReport, FileContentType.Binary);
//            var fileStorage = _fileStorageService.SaveFile(folderpath, manifestReportFile.FileName, bytes);
//            manifestReportFile.FileStorage = fileStorage;
//            await ctx.ReportFiles.AddAsync(manifestReportFile);

//            try
//            {
//                await ctx.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                _fileStorageService.DeleteFile(fileStorage);
//            }

//            return bytes;
//        }

//        private ReportFile ToReportFile(
//       Manifest manifest,
//       string extension,
//       ReportType reportType,
//       FileContentType fileContentType)
//        {
//            var now = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
//            var fileName = ($"{manifest.MetrcManifestId}_{manifest.ClientStateLicense.Client.Name}_{now}" + extension).ToValidFileName();
//            var reportFile = new ReportFile
//            {
//                Active = true,
//                DestinationFolder = manifest.Lab.ManifestReportFolder,
//                FileName = fileName,
//                ManifestId = manifest.Id,
//                FiledOn = DateTime.Now,
//                FileContentType = fileContentType,
//                ReportType = reportType
//            };
//            return reportFile;
//        }
//        private async Task<string> SelectedAdditionalPanels(Sample sample, List<string> testCategories, int labId)
//        {
//            var additionalTests = "";
//            var testCategoryName = testCategories.SingleOrDefault(tc => !VoluntaryTestCategories.Contains(tc));
//            if (testCategoryName != null && _researchAndDevelopment != testCategoryName)
//            {
//                var parentPanel = await _manifestService.GetParentPanel(testCategoryName, labId);
//                var childPanels = await _manifestService.GetChildPanels(parentPanel.Id);
//                var additonalPanels = sample.SamplePanels.Where(ap => ap.TestCategory?.Name == testCategoryName && !childPanels.Select(cp => cp.Id).Contains(ap.PanelId)).ToList().Select(x => x.Panel.Slug).ToList();
//                additionalTests = string.Join(", ", additonalPanels);
//            }
//            else
//            {
//                var additonalPanels = sample.SamplePanels.Select(sp => sp.Panel.Slug).ToList();
//                additionalTests = string.Join(", ", additonalPanels);
//            }
//            return additionalTests;
//        }
//        private async Task<string> GetTests(Sample sample)
//        {
//            using var ctx = _ctxFactory.Create;
//            var labId = sample.LabId;
//            var tests = "";
//            var additionalPanels = "";
//            var testCategories = sample.SamplePanels.Where(p => p.TestCategoryId != null).Select(x => x.TestCategory.Name).Distinct().ToList();
//            var isOhio = IsOhio(labId);
//            if (isOhio)
//            {
//                additionalPanels = await SelectedAdditionalPanels(sample, testCategories, labId);
//            }

//            var testCategoryNames = string.Join(", ", testCategories.Where(t => t != _researchAndDevelopment && t != _additionalTests).Select(t => sample.Retest ? "Retest - " + t : t));

//            tests = string.Join(", ", ctx.Panels.Where(t => testCategoryNames.Contains(t.Name) && !VoluntaryTestCategories.Contains(t.Name) && t.LabId == labId).Select(t => t.Slug).ToList());

//            if (testCategories.Any(test => test == _researchAndDevelopment || test == _additionalTests))
//            {
//                var panels = sample.SamplePanels.Where(p => p.TestCategoryId != null && (p.TestCategory.Name == _researchAndDevelopment || p.TestCategory.Name == _additionalTests)).Select(m => sample.Retest ? "Retest - " + (m.TestCategory.Name == _researchAndDevelopment ? "R&D " : "") + m.Panel.Slug : (m.TestCategory.Name == _researchAndDevelopment ? "R&D " : "") + m.Panel.Slug).ToList();
//                if (!string.IsNullOrEmpty(tests))
//                    tests += ", ";
//                tests += string.Join(", ", panels);
//            }
//            return tests = (isOhio && !testCategories.Contains(_researchAndDevelopment) && testCategories.Count() != 0) ? string.Concat(tests, additionalPanels == "" ? "" : ", ", additionalPanels) : (isOhio && testCategories.Count() == 0) ? additionalPanels : tests;
//        }
//        private bool IsOhio(int labId)
//        {
//            using var ctx = _ctxFactory.Create;
//            var stateId = ctx.Labs.Where(x => x.Id == labId).Select(x => x.StateId).Single();
//            var state = ctx.States.Single(s => s.Id == stateId);
//            var isOhio = state.Abbreviation == "OH";
//            return isOhio;
//        }
//        private void FormatExcelWorksheet(IXLWorksheet excelWorksheet)
//        {
//            excelWorksheet.Columns().AdjustToContents();

//            excelWorksheet.Column(1).CellsUsed().Style.NumberFormat.Format = "@";
//            excelWorksheet.Column(3).CellsUsed().Style.NumberFormat.Format = "@";
//            excelWorksheet.Column(4).CellsUsed().Style.NumberFormat.Format = "@";

//            excelWorksheet.Row(1).Style.Fill.SetBackgroundColor(XLColor.Gray);
//            excelWorksheet.Row(1).Style.Font.FontColor = XLColor.White;
//        }
//        private string GetTHCTarget(Sample sample)
//        {
//            var samplePanelAnalyte = sample.SamplePanels.Where(sp => sp.Panel.Slug == "POT").SelectMany(x => x.SamplePanelAnalytes).FirstOrDefault(x=>x.Analyte.Cas == "TOTTHC");

//            if (samplePanelAnalyte == null)
//                return "-";

//            if (samplePanelAnalyte.PotencyTargetLow == null && samplePanelAnalyte.PotencyTargetHigh == null)
//                return "-";

//            var thcTarget = samplePanelAnalyte.PotencyTargetLow == samplePanelAnalyte.PotencyTargetHigh ? samplePanelAnalyte.PotencyTargetLow + " " + Convert.ToString(sample.PotencyTargetUnit?.GetEnumDescription()) : samplePanelAnalyte.PotencyTargetLow + "-" + samplePanelAnalyte.PotencyTargetHigh + " " + Convert.ToString(sample.PotencyTargetUnit?.GetEnumDescription());

//            if (sample.PotencyTargetUnit == PotencyTargetUnitEnum.Percentage)
//            {
//                thcTarget = thcTarget.Replace(" ", "");
//            }
//            return thcTarget;
//        }
//        private string GetCBDTarget(Sample sample)
//        {
//            var samplePanelAnalyte = sample.SamplePanels.Where(sp => sp.Panel.Slug == "POT").SelectMany(x => x.SamplePanelAnalytes).FirstOrDefault(x => x.Analyte.Cas == "13956-29-1");

//            if (samplePanelAnalyte == null)
//                return "-";

//            if (samplePanelAnalyte.PotencyTargetLow == null && samplePanelAnalyte.PotencyTargetHigh == null)
//                return "-";

//            var cbdTarget = samplePanelAnalyte.PotencyTargetLow == samplePanelAnalyte.PotencyTargetHigh ? samplePanelAnalyte.PotencyTargetLow + " " + Convert.ToString(sample.PotencyTargetUnit?.GetEnumDescription()) : samplePanelAnalyte.PotencyTargetLow + "-" + samplePanelAnalyte.PotencyTargetHigh + " " + Convert.ToString(sample.PotencyTargetUnit?.GetEnumDescription());

//            if (sample.PotencyTargetUnit == PotencyTargetUnitEnum.Percentage)
//            {
//                cbdTarget = cbdTarget.Replace(" ", "");
//            }
//            return cbdTarget;
//        }
//        private byte[] GetBytes(XLWorkbook excelWorkbook)
//        {
//            var workbookBytes = new byte[0];
//            using (var ms = new MemoryStream())
//            {
//                excelWorkbook.SaveAs(ms);
//                workbookBytes = ms.ToArray();
//            }
//            return workbookBytes;
//        }
//    }
//}
