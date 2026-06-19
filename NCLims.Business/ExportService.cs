//using ClosedXML.Excel;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NCLims.Data.Migrations;
//using NCLims.Models.DTOs;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace NCLims.Business;

//public interface IExportService
//{
//    Task<byte[]> ExportSampleDataToExcel(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate = null, DateTime? neededByEndDate = null);
//    Task<IEnumerable<string>> ExportSampleDataToCsv(DateTime startDate, DateTime? endDate, string client);
//    Task<byte[]> ExportSampleDataToExcelForClient(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate = null, DateTime? neededByEndDate = null);
//}
//public class ExportService : IExportService
//{
//    private readonly NCLimsContextFactory _ctxFactory;

//    public ExportService(NCLimsContextFactory ctxFactory)
//    {
//        _ctxFactory = ctxFactory;
//    }

//    public async Task<byte[]> ExportSampleDataToExcel(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate = null, DateTime? neededByEndDate = null)
//    {
//        try
//        {
//            var workbook = await CreateWorkBookForBulkSampleData(startDate, endDate, client, licenseNumber, analyteIds, labId, panelIds, testCategoryIds, selectedStatus, neededByStartDate, neededByEndDate);
//            using (var stream = new MemoryStream())
//            {
//                workbook.SaveAs(stream);
//                workbook.Dispose();
//                return stream.ToArray();
//            }
//        }
//        catch (Exception)
//        {
//            throw;
//        }
//    }

//    public async Task<IEnumerable<string>> ExportSampleDataToCsv(DateTime startDate, DateTime? endDate, string client)
//    {
//        try
//        {
//            //var workbook = await CreateWorkBookForBulkSampleData(startDate, endDate, client, "" new List<int>());
//            //var contents = workbook.Worksheet("Samples").RowsUsed().Select(row =>
//            //    string.Join(";", row.Cells(1, row.LastCellUsed(false).Address.ColumnNumber)
//            //        .Select(cell => cell.GetValue<string>()))).ToList();
//            //workbook.Dispose();
//            //return contents;
//            return null;
//        }
//        catch (Exception)
//        {
//            throw;
//        }
//    }

//    private async Task<XLWorkbook> CreateWorkBookForBulkSampleData(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate = null, DateTime? neededByEndDate = null)
//    {
//        using var ctx = _ctxFactory.Create;

//        var analytes = ctx.SamplePanelAnalytes.Where(s => s.SamplePanel.Sample.LabId == labId && ((client == "" || client == null) ? true : s.SamplePanel.Sample.Manifest.ClientStateLicense.Client.Name == client) && (analyteIds.Count() == 0 ? true : analyteIds.Contains(s.Analyte.Id)) && (panelIds.Count() == 0 ? true : panelIds.Contains(s.SamplePanel.Panel.Id)) && (testCategoryIds.Count() == 0 || (s.SamplePanel.TestCategory != null && testCategoryIds.Contains(s.SamplePanel.TestCategory.Id))) && (startDate == null && endDate == null ? true : s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate) && (neededByStartDate == null && neededByEndDate == null ? true : (s.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? s.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue) >= neededByStartDate && (s.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? s.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue) <= neededByEndDate) && ((licenseNumber == "" || licenseNumber == null) ? true : s.SamplePanel.Sample.Manifest.ClientStateLicense.Client.ClientLicenses.Any(x => x.LicenseNumber == licenseNumber))
//        && ((selectedStatus.Any(x => x == "Fail") ? s.Failed == true : false) || (selectedStatus.Any(x => x == "Pass") ? s.Failed == false : false) || (selectedStatus.Any(x => x == "No Value") ? s.Failed == null : false) || (selectedStatus.Count() == 0 ? true : false)));
//        var panels = ctx.SamplePanels
//            .Where(s =>
//                s.Sample.LabId == labId
//                && ((client == "" || client == null) ? true : s.Sample.Manifest.ClientStateLicense.Client.Name == client)
//                && (startDate == null && endDate == null ? true : s.Sample.ReceivedOn >= startDate && s.Sample.ReceivedOn <= endDate)
//                && ((licenseNumber == "" || licenseNumber == null) ? true : s.Sample.Manifest.ClientStateLicense.Client.ClientLicenses
//                    .Any(x => x.LicenseNumber == licenseNumber)));

//        var bulkExportResult = ctx.Samples
//            .AsNoTracking()
//            .Where(s =>
//                s.LabId == labId
//                && ((client == "" || client == null) ? true : s.Manifest.ClientStateLicense.Client.Name == client)
//                && (startDate == null && endDate == null ? true : s.ReceivedOn >= startDate && s.ReceivedOn <= endDate)
//                && ((licenseNumber == "" || licenseNumber == null) ? true : s.Manifest.ClientStateLicense.Client.ClientLicenses
//                    .Any(x => x.LicenseNumber == licenseNumber)))
//            .ProjectToBulkExportResultDtos(panels, analytes);

//        var columnNames = bulkExportResult
//            .SelectMany(x => x.AverageResults)
//            .Select(x => x.Key)
//            .Distinct()
//            .OrderBy(x => x).ToList();
//        var columnNamesPc = bulkExportResult
//            .SelectMany(x => x.AveragePc)
//            .Select(x => x.Key)
//            .Distinct()
//            .OrderBy(x => x).ToList();

//        var workbook = new XLWorkbook();
//        IXLWorksheet worksheet = workbook.Worksheets.Add("Samples");

//        var properties = typeof(BulkExportResultDto).GetProperties().Where(p => !p.PropertyType.Name.Contains("IEnumerable`1")).Select(p => p).ToList();

//        CreateColumnsDynamicallyInExcelSheet(properties, ref worksheet);

//        FormatExcelSheetColumns(columnNames, columnNamesPc, properties, ref worksheet);

//        AddRowsInExcelSheet(bulkExportResult, properties, columnNames, columnNamesPc, ref worksheet);

//        return await Task.FromResult(workbook);
//    }

//    private void CreateColumnsDynamicallyInExcelSheet(List<System.Reflection.PropertyInfo> properties, ref IXLWorksheet worksheet)
//    {

//        for (int index = 1; index <= properties.Count(); index++)
//        {
//            worksheet.Cell(1, index).Value = properties[index - 1].Name;
//            worksheet.Cell(1, index).Style.Font.Bold = true;
//            worksheet.Cell(1, index).Style.Fill.BackgroundColor = XLColor.Blue;
//            worksheet.Cell(1, index).Style.Font.FontColor = XLColor.White;
//            worksheet.Cell(1, index).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
//        }
//    }

//    private void FormatExcelSheetColumns(List<string> columnNames, List<string> columnNamesPc, List<System.Reflection.PropertyInfo> properties, ref IXLWorksheet worksheet)
//    {
//        worksheet.ColumnWidth = 20;
//        int initialColumnsCount = columnNames.Count();
//        int fixedColumnsCount = properties.Count();
//        for (int index = 1; index <= initialColumnsCount; index++)
//        {
//            worksheet.Cell(1, fixedColumnsCount + index).Value = columnNames[index - 1];
//            worksheet.Cell(1, fixedColumnsCount + index).Style.Font.Bold = true;
//            worksheet.Cell(1, fixedColumnsCount + index).Style.Fill.BackgroundColor = XLColor.Blue;
//            worksheet.Cell(1, fixedColumnsCount + index).Style.Font.FontColor = XLColor.White;
//        }
//        for (int index = 1; index <= columnNamesPc.Count(); index++)
//        {
//            worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Value = columnNamesPc[index - 1];
//            worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Font.Bold = true;
//            worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Fill.BackgroundColor = XLColor.Blue;
//            worksheet.Cell(1, initialColumnsCount + fixedColumnsCount + index).Style.Font.FontColor = XLColor.White;
//        }
//    }

//    private void AddRowsInExcelSheet(IList<BulkExportResultDto> bulkExportResult, List<System.Reflection.PropertyInfo> properties, List<string> columnNames, List<string> columnNamesPc, ref IXLWorksheet worksheet)
//    {
//        int avgColumnsCount = columnNames.Count();
//        int fixedColumnsCount = properties.Count();

//        for (int index = 1; index <= bulkExportResult.Count(); index++)
//        {
//            for (int subindex = 1; subindex <= fixedColumnsCount; subindex++)
//            {
//                worksheet.Cell(index + 1, subindex).Value = (XLCellValue)bulkExportResult[index - 1].GetType().GetProperty(properties[subindex - 1].Name).GetValue(bulkExportResult[index - 1], null);
//            }

//            for (int subindex = 1; subindex <= columnNames.Count(); subindex++)
//            {
//                var averageResult = bulkExportResult[index - 1].AverageResults.FirstOrDefault(x => x.Key == columnNames[subindex - 1]);
//                var value = averageResult == null ? null : averageResult.Value;
//                if (value != null)
//                    worksheet.Cell(index + 1, subindex + fixedColumnsCount).Value = value;
//            }
//            for (int subindex = 1; subindex <= columnNamesPc.Count(); subindex++)
//            {
//                var averagePc = bulkExportResult[index - 1].AveragePc.FirstOrDefault(x => x.Key == columnNamesPc[subindex - 1]);
//                var value = averagePc == null ? null : averagePc.Value;
//                if (value != null)
//                    worksheet.Cell(index + 1, subindex + fixedColumnsCount + avgColumnsCount).Value = value;
//            }
//        }
//    }

//    public async Task<byte[]> ExportSampleDataToExcelForClient(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate = null, DateTime? neededByEndDate = null)
//    {
//        try
//        {
//            var workbook = await CreateWorkBookForClientBulkSampleData(startDate, endDate, client, licenseNumber, analyteIds, labId, panelIds, testCategoryIds, selectedStatus, neededByStartDate, neededByEndDate);
//            using (var stream = new MemoryStream())
//            {
//                workbook.SaveAs(stream);
//                workbook.Dispose();
//                return stream.ToArray();
//            }
//        }
//        catch (Exception)
//        {
//            throw;
//        }
//    }

//    private async Task<XLWorkbook> CreateWorkBookForClientBulkSampleData(DateTime? startDate, DateTime? endDate, string client, string licenseNumber, List<int> analyteIds, int labId, List<int> panelIds, List<int> testCategoryIds, List<string> selectedStatus, DateTime? neededByStartDate, DateTime? neededByEndDate)
//    {
//        using var ctx = _ctxFactory.Create;

//        var bulkExportResult = await ctx.SamplePanelAnalytes
//            .Where(s =>
//                s.SamplePanel.Sample.LabId == labId
//                && ((client == "" || client == null) ? true : s.SamplePanel.Sample.Manifest.ClientStateLicense.Client.Name == client)
//                && (analyteIds.Count() == 0 ? true : analyteIds.Contains(s.Analyte.Id)) && (panelIds.Count() == 0 ? true : panelIds.Contains(s.SamplePanel.Panel.Id)) && (testCategoryIds.Count() == 0 || (s.SamplePanel.TestCategory != null && testCategoryIds.Contains(s.SamplePanel.TestCategory.Id)))
//                && (startDate == null && endDate == null ? true : s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate)
//                && (neededByStartDate == null && neededByEndDate == null ? true : (s.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? s.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy).Date : DateTime.MinValue) >= neededByStartDate.Value.Date && (s.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? s.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy).Date : DateTime.MinValue) <= neededByEndDate.Value.Date)
//                && ((licenseNumber == "" || licenseNumber == null) ? true : s.SamplePanel.Sample.Manifest.ClientStateLicense.Client.ClientLicenses.Any(x => x.LicenseNumber == licenseNumber))
//                && ((selectedStatus.Any(x => x == "Fail") ? s.Failed == true : false) || (selectedStatus.Any(x => x == "Pass") ? s.Failed == false : false) || (selectedStatus.Any(x => x == "No Value") ? s.Failed == null : false) || (selectedStatus.Count() == 0 ? true : false)
//        )).AsNoTracking()
//            .ProjectToClientBulkExportResultDtos().ToListAsync();

//        var workbook = new XLWorkbook();
//        IXLWorksheet worksheet = workbook.Worksheets.Add("Samples");

//        var properties = typeof(CientBulkExportResultDto).GetProperties().Where(p => !p.PropertyType.Name.Contains("IEnumerable`1")).Select(p => p).ToList();
//        int fixedColumnsCount = properties.Count();

//        CreateColumnsDynamicallyInExcelSheet(properties, ref worksheet);

//        worksheet.ColumnWidth = 20;

//        for (int index = 1; index <= bulkExportResult.Count(); index++)
//        {
//            for (int subindex = 1; subindex <= fixedColumnsCount; subindex++)
//            {
//                var result = bulkExportResult[index - 1];

//                switch (properties[subindex - 1].Name)
//                {
//                    case nameof(CientBulkExportResultDto.AveragePc):
//                        worksheet.Cell(index + 1, subindex).Value = result.AveragePc.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    case nameof(CientBulkExportResultDto.AverageResult):
//                        worksheet.Cell(index + 1, subindex).Value = result.AverageResult.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    case nameof(CientBulkExportResultDto.Loq):
//                        worksheet.Cell(index + 1, subindex).Value = result.Loq.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    case nameof(CientBulkExportResultDto.LoqPc):
//                        worksheet.Cell(index + 1, subindex).Value = result.LoqPc.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    case nameof(CientBulkExportResultDto.Status):
//                        worksheet.Cell(index + 1, subindex).Value = string.IsNullOrEmpty(result.Status) ? "Not Batched" : result.Status;
//                        break;
//                    case nameof(CientBulkExportResultDto.TestCategory):
//                        worksheet.Cell(index + 1, subindex).Value = ctx.Panels.FirstOrDefault(p => p.Name == result.TestCategory && p.LabId == labId)?.Slug;
//                        break;
//                    case nameof(CientBulkExportResultDto.ServingResult):
//                        worksheet.Cell(index + 1, subindex).Value = result.ServingResult.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    case nameof(CientBulkExportResultDto.ContainerResult):
//                        worksheet.Cell(index + 1, subindex).Value = result.ContainerResult.FormatDouble(result.SignificantDigits, result.DecimalFormatType);
//                        break;
//                    default:
//                        worksheet.Cell(index + 1, subindex).Value = (XLCellValue)bulkExportResult[index - 1].GetType().GetProperty(properties[subindex - 1].Name).GetValue(bulkExportResult[index - 1], null);
//                        break;
//                }

//            }
//        }
//        return workbook;
//    }
//}