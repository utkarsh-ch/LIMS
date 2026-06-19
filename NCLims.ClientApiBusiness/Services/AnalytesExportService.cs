//using Azure.Core;
//using ClosedXML.Excel;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business;
//using NCLims.ClientApiBusiness.Helper;
//using NCLims.ClientApiBusiness.ResponseModels;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;
//using Z.EntityFramework.Plus;
//using NCLims.ClientApiBusiness.RequestModels;

//namespace NCLims.ClientApiBusiness.Services
//{
//    public interface IAnalytesExportService
//    {
//        Task<byte[]> ExportSampleDataToExcelForClient(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null);
//        Task<byte[]> ExportWideSampleDataToExcel(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null);
//        Task<List<AnalytesBulkExportResponse>> ExportSampleDataToJsonForClient(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null);
//        Task<List<AnalytesBulkExportWideResponse>> ExportDataForWideExportAsJson(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null);
//        Task<List<AnalyteResponse>> QuickAnalyteList();
//        Task<List<AnalyteResponse>> AnalyteList();
//        Task<SampleBulkExportResultResponse> GetSamplePotencyTargetJsonData(SamplesBulkExportRequest searchModel, int labId);
//    }
//    public class AnalytesExportService : IAnalytesExportService
//    {
//        private readonly NCLimsContextFactory _ctxFactory;
//        private IPotencyTargetAnalyzerService _potencyAnalayzerService;

//        public AnalytesExportService(NCLimsContextFactory ctxFactory, IPotencyTargetAnalyzerService potencyAnalayzerService)
//        {
//            _ctxFactory = ctxFactory;
//            _potencyAnalayzerService = potencyAnalayzerService;
//        }
//        public async Task<byte[]> ExportSampleDataToExcelForClient(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            try
//            {
//                var workbook = await CreateWorkBookForClientBulkSampleData(searchModel, clientId, labId);
//                using (var stream = new MemoryStream())
//                {
//                    workbook.SaveAs(stream);
//                    workbook.Dispose();
//                    return stream.ToArray();
//                }
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }
//        public async Task<XLWorkbook> CreateWorkBookForWideExport(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            using var ctx = _ctxFactory.Create;

//            var startDate = DateTime.ParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", null);
//            var endDate = DateTime.ParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", null);

//            var analytes = ctx.SamplePanelAnalytes.Where(s =>
//                (s.SamplePanel.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                (s.SamplePanel.Sample.LabId == labId || labId == null) &&
//                (searchModel.Analytes.Count == 0 || searchModel.Analytes.Contains(s.Analyte.Cas)) &&
//                (searchModel.Tests.Count == 0 || searchModel.Tests.Contains(s.SamplePanel.Panel.Slug)) &&
//                (searchModel.TestCategories.Count == 0 || (s.SamplePanel.TestCategory != null && searchModel.TestCategories.Contains(s.SamplePanel.TestCategory.Name))) &&
//                (s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate));

//            var panels = ctx.SamplePanels.Where(s =>
//                (s.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                (s.Sample.LabId == labId || labId == null) &&
//                (s.Sample.ReceivedOn >= startDate && s.Sample.ReceivedOn <= endDate));

//            var bulkExportResult = ctx.Samples
//                .AsNoTracking()
//                .Where(s =>
//                    (s.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                    (s.LabId == labId || labId == null) &&
//                    (s.ReceivedOn >= startDate && s.ReceivedOn <= endDate))
//                .ProjectToBulkExportResultDtos(panels, analytes);

//            var columnNames = bulkExportResult
//                .SelectMany(x => x.AverageResults)
//                .Select(x => x.Key)
//                .Distinct()
//                .OrderBy(x => x)
//                .ToList();

//            var columnNamesPc = bulkExportResult
//                .SelectMany(x => x.AveragePc)
//                .Select(x => x.Key)
//                .Distinct()
//                .OrderBy(x => x)
//                .ToList();

//            var workbook = new XLWorkbook();
//            var worksheet = workbook.Worksheets.Add("Wide Export");

//            var properties = typeof(AnalytesBulkExportWideResponse).GetProperties()
//                .Where(p => !p.PropertyType.Name.Contains("IEnumerable`1"))
//                .ToList();

//            CreateColumnsDynamicallyInExcelSheet(properties, ref worksheet);
//            FormatExcelSheetColumns(columnNames, columnNamesPc, properties, ref worksheet);
//            AddRowsInExcelSheet(bulkExportResult, properties, columnNames, columnNamesPc, ref worksheet);

//            return await Task.FromResult(workbook);
//        }
//        public async Task<List<AnalytesBulkExportResponse>> ExportSampleDataToJsonForClient(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            try
//            {
//                var exportResult = await CreateSampleDataToJsonForClient(searchModel, clientId, labId);

//                return exportResult;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error occurred while exporting sample data to JSON", ex);
//            }
//        }
//        public async Task<byte[]> ExportWideSampleDataToExcel(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            try
//            {
//                var workbook = await CreateWorkBookForWideExport(searchModel, clientId, labId);

//                using (var stream = new MemoryStream())
//                {
//                    workbook.SaveAs(stream);
//                    workbook.Dispose();
//                    return stream.ToArray();
//                }
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }
//        public async Task<List<AnalytesBulkExportWideResponse>> ExportDataForWideExportAsJson(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            using var ctx = _ctxFactory.Create;

//            var startDate = DateTime.ParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", null);
//            var endDate = DateTime.ParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", null);

//            var analytes = ctx.SamplePanelAnalytes.Where(s =>
//                (s.SamplePanel.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                (s.SamplePanel.Sample.LabId == labId || labId == null) &&
//                (searchModel.Analytes.Count == 0 || searchModel.Analytes.Contains(s.Analyte.Cas)) &&
//                (searchModel.Tests.Count == 0 || searchModel.Tests.Contains(s.SamplePanel.Panel.Slug)) &&
//                (searchModel.TestCategories.Count == 0 || (s.SamplePanel.TestCategory != null && searchModel.TestCategories.Contains(s.SamplePanel.TestCategory.Name))) &&
//                (s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate));

//            var panels = ctx.SamplePanels.Where(s =>
//                (s.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                (s.Sample.LabId == labId || labId == null) &&
//                (s.Sample.ReceivedOn >= startDate && s.Sample.ReceivedOn <= endDate));

//            var bulkExportResult = ctx.Samples
//                .AsNoTracking()
//                .Where(s =>
//                    (s.Manifest.ClientStateLicense.ClientId == clientId || clientId == null) &&
//                    (s.LabId == labId || labId == null) &&
//                    (s.ReceivedOn >= startDate && s.ReceivedOn <= endDate))
//                .ProjectToBulkExportResultDtos(panels, analytes)
//                .ToList();

//            return await Task.FromResult(bulkExportResult);
//        }
//        private void AddRowsInExcelSheet(IList<AnalytesBulkExportWideResponse> bulkExportResult, List<System.Reflection.PropertyInfo> properties, List<string> columnNames, List<string> columnNamesPc, ref IXLWorksheet worksheet)
//        {
//            int avgColumnsCount = columnNames.Count();
//            int fixedColumnsCount = properties.Count();

//            for (int index = 1; index <= bulkExportResult.Count(); index++)
//            {
//                for (int subindex = 1; subindex <= fixedColumnsCount; subindex++)
//                {
//                    worksheet.Cell(index + 1, subindex).Value = (XLCellValue)bulkExportResult[index - 1].GetType().GetProperty(properties[subindex - 1].Name).GetValue(bulkExportResult[index - 1], null);
//                }

//                for (int subindex = 1; subindex <= columnNames.Count(); subindex++)
//                {
//                    var averageResult = bulkExportResult[index - 1].AverageResults.Where(x => x.Key == columnNames[subindex - 1]).FirstOrDefault();
//                    var value = averageResult == null ? null : averageResult.Value;
//                    if (value != null)
//                        worksheet.Cell(index + 1, subindex + fixedColumnsCount).Value = value;
//                }
//                for (int subindex = 1; subindex <= columnNamesPc.Count(); subindex++)
//                {
//                    var averagePc = bulkExportResult[index - 1].AveragePc.Where(x => x.Key == columnNamesPc[subindex - 1]).FirstOrDefault();
//                    var value = averagePc == null ? null : averagePc.Value;
//                    if (value != null)
//                        worksheet.Cell(index + 1, subindex + fixedColumnsCount + avgColumnsCount).Value = value;
//                }
//            }
//        }
//        private void FormatExcelSheetColumns(List<string> columnNames, List<string> columnNamesPc, List<System.Reflection.PropertyInfo> properties, ref IXLWorksheet worksheet)
//        {
//            worksheet.ColumnWidth = 20;
//            int initialColumnsCount = columnNames.Count();
//            int fixedColumnsCount = properties.Count();
//            for (int index = 1; index <= initialColumnsCount; index++)
//            {
//                worksheet.Cell(1, fixedColumnsCount + index).Value = columnNames[index - 1];
//                worksheet.Cell(1, fixedColumnsCount + index).Style.Font.Bold = true;
//                worksheet.Cell(1, fixedColumnsCount + index).Style.Fill.BackgroundColor = XLColor.Blue;
//                worksheet.Cell(1, fixedColumnsCount + index).Style.Font.FontColor = XLColor.White;
//            }
//            for (int index = 1; index <= columnNamesPc.Count(); index++)
//            {
//                worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Value = columnNamesPc[index - 1];
//                worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Font.Bold = true;
//                worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Fill.BackgroundColor = XLColor.Blue;
//                worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Font.FontColor = XLColor.White;
//            }
//        }
//        private async Task<XLWorkbook> CreateWorkBookForClientBulkSampleData(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            DateTime? startDate = DateTime.TryParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedEndDate) ? parsedEndDate : (DateTime?)null;

//            DateTime? endDate = DateTime.TryParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedStartDate) ? parsedStartDate : (DateTime?)null;

//            using var ctx = _ctxFactory.Create;

//            var bulkExportResult = await ctx.SamplePanelAnalytes
//                .Where(s =>
//                    (searchModel.ReceivedStartDate == null && searchModel.ReceivedEndDate == null
//                        ? true
//                        : s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate)
//                        && (searchModel.Tests.Count() == 0 ? true : searchModel.Tests.Contains(s.SamplePanel.Panel.Slug))
//                        && (s.SamplePanel.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null)
//                        && (s.SamplePanel.Sample.LabId == labId || labId == null)
//                        && (searchModel.Analytes.Count == 0 || searchModel.Analytes.Contains(s.Analyte.Cas))
//                        && (searchModel.TestCategories.Count == 0 || (s.SamplePanel.TestCategory != null && searchModel.TestCategories.Contains(s.SamplePanel.TestCategory.Name)))
//                ).AsNoTracking()
//                .ProjectToClientBulkExportResult()
//                .ToListAsync();

//            var workbook = new XLWorkbook();
//            IXLWorksheet worksheet = workbook.Worksheets.Add("Samples");

//            var properties = typeof(AnalytesBulkExportResponse)
//                .GetProperties()
//                .Where(p => !p.PropertyType.Name.Contains("IEnumerable`1"))
//                .ToList();

//            int fixedColumnsCount = properties.Count();

//            CreateColumnsDynamicallyInExcelSheet(properties, ref worksheet);
//            worksheet.ColumnWidth = 20;

//            for (int index = 1; index <= bulkExportResult.Count; index++)
//            {
//                for (int subindex = 1; subindex <= fixedColumnsCount; subindex++)
//                {
//                    var result = bulkExportResult[index - 1];

//                    switch (properties[subindex - 1].Name)
//                    {
//                        case nameof(AnalytesBulkExportResponse.AveragePc):
//                            worksheet.Cell(index + 1, subindex).Value =
//                                result.AveragePc.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                            break;
//                        case nameof(AnalytesBulkExportResponse.AverageResult):
//                            worksheet.Cell(index + 1, subindex).Value =
//                                result.AverageResult.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                            break;
//                        case nameof(AnalytesBulkExportResponse.Loq):
//                            worksheet.Cell(index + 1, subindex).Value =
//                                result.Loq.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                            break;
//                        case nameof(AnalytesBulkExportResponse.LoqPc):
//                            worksheet.Cell(index + 1, subindex).Value =
//                                result.LoqPc.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                            break;
//                        case nameof(AnalytesBulkExportResponse.Status):
//                            worksheet.Cell(index + 1, subindex).Value =
//                                string.IsNullOrEmpty(result.Status) ? "Not Batched" : result.Status;
//                            break;
//                        default:
//                            worksheet.Cell(index + 1, subindex).Value =
//                                (XLCellValue)result.GetType().GetProperty(properties[subindex - 1].Name)?.GetValue(result, null);
//                            break;
//                    }
//                }
//            }

//            return workbook;
//        }
//        public async Task<List<AnalytesBulkExportResponse>> CreateSampleDataToJsonForClient(AnalytesBulkExportRequest searchModel, int? clientId = null, int? labId = null)
//        {
//            DateTime? startDate = DateTime.TryParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedEndDate) ? parsedEndDate : (DateTime?)null;

//            DateTime? endDate = DateTime.TryParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedStartDate) ? parsedStartDate : (DateTime?)null;

//            using var ctx = _ctxFactory.Create;

//            var bulkExportResult = await ctx.SamplePanelAnalytes
//                .Where(s =>
//                    (searchModel.ReceivedStartDate == null && searchModel.ReceivedEndDate == null
//                        ? true
//                        : s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate)
//                         && (searchModel.Tests.Count() == 0 ? true : searchModel.Tests.Contains(s.SamplePanel.Panel.Slug))
//                        && (s.SamplePanel.Sample.Manifest.ClientStateLicense.ClientId == clientId || clientId == null)
//                        && (s.SamplePanel.Sample.LabId == labId || labId == null)
//                        && (searchModel.Analytes.Count == 0 || searchModel.Analytes.Contains(s.Analyte.Cas))
//                        && (searchModel.TestCategories.Count == 0 || (s.SamplePanel.TestCategory != null && searchModel.TestCategories.Contains(s.SamplePanel.TestCategory.Name)))
//                ).AsNoTracking()
//                .ProjectToClientBulkExportResult()
//                .ToListAsync();

//            return bulkExportResult;
//        }

//        public async Task<SampleBulkExportResultResponse> GetSamplePotencyTargetJsonData(SamplesBulkExportRequest searchModel, int labId)
//        {
//            DateTime? startDate = DateTime.TryParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedEndDate) ? parsedEndDate : (DateTime?)null;

//            DateTime? endDate = DateTime.TryParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedStartDate) ? parsedStartDate : (DateTime?)null;

//            SampleBulkExportResultResponse response = new SampleBulkExportResultResponse();

//            using var ctx = _ctxFactory.Create;

//            var bulkExportQuery = ctx.Samples
//                .Where(s =>
//                    (searchModel.ReceivedStartDate == null && searchModel.ReceivedEndDate == null
//                        ? true
//                        : s.ReceivedOn >= startDate && s.ReceivedOn <= endDate)
//                        && s.LabId == labId
//                ).AsNoTracking()
//                .ProjectToBulkExportResultDtos();

//            response.TotalRecords = await bulkExportQuery.CountAsync();

//            if (searchModel.PageSize > 0)
//            {
//                int recordsToSkip = (searchModel.PageNumber - 1) * searchModel.PageSize;

//                var bulkExportResult = await bulkExportQuery
//                    .Skip(recordsToSkip)
//                    .Take(searchModel.PageSize)
//                    .ToListAsync();

//                response.Samples = bulkExportResult;

//                return response;
//            }
//            else
//            {
//                var bulkExportResult = await bulkExportQuery.ToListAsync();

//                response.Samples = bulkExportResult;

//                return response;
//            }
//        }

//        private void CreateColumnsDynamicallyInExcelSheet(List<System.Reflection.PropertyInfo> properties, ref IXLWorksheet worksheet)
//        {

//            for (int index = 1; index <= properties.Count(); index++)
//            {
//                worksheet.Cell(1, index).Value = properties[index - 1].Name;
//                worksheet.Cell(1, index).Style.Font.Bold = true;
//                worksheet.Cell(1, index).Style.Fill.BackgroundColor = XLColor.Blue;
//                worksheet.Cell(1, index).Style.Font.FontColor = XLColor.White;
//                worksheet.Cell(1, index).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
//            }
//        }
//        public async Task<List<AnalyteResponse>> QuickAnalyteList()
//        {
//            await using var ctx = _ctxFactory.Create;

//            var quickCasList = new List<string>
//        {
//            "TOTTHC", "1972-08-3", "TOTCOLI", "ASPER", "TYAM", "SALM", "STEC"
//        };

//            var result = ctx.Analytes
//            .AsNoTracking()
//            .Where(a => quickCasList.Contains(a.Cas))
//            .ProjectToAnalyte();

//            return await result.ToListAsync();
//        }
//        public async Task<List<AnalyteResponse>> AnalyteList()
//        {
//            await using var ctx = _ctxFactory.Create;

//            var result = ctx.Analytes
//            .AsNoTracking()
//            .ProjectToAnalyte();

//            return await result.ToListAsync();
//        }
//    }
//}