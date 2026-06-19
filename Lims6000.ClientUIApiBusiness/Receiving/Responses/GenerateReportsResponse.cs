using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses;

public class GenerateReportsResponse
{
    public int TotalRequested { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public List<ReportResult> Results { get; set; } = new();
    public List<DownloadFile> DownloadFiles { get; set; } = new();
}

public class ReportResult
{
    public int SampleId { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public string PdfFilePath { get; set; } = string.Empty;
    public string CsvFilePath { get; set; } = string.Empty;
}

public class DownloadFile
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int SampleId { get; set; }
    public string FileType { get; set; } = string.Empty; // "PDF" or "CSV"
}