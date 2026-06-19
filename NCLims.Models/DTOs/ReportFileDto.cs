using System;
using System.Linq;

namespace NCLims.Models.DTOs;

public class ReportFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public ReportType ReportType { get; set; }
    public int? SampleId { get; set; }
    public byte[] FileContents { get; set; }
    public bool Downloaded { get; set; }
    public FileContentType FileContentType { get; set; }
    public DateTime FiledOn { get; set; }
    public DateTime? DownloadedOn { get; set; }
    public string DestinationFolder { get; set; }
    public string FolderPath { get; set; }
    public string NewFileName { get; set; }
}

public static class ReportFileDTOExtension
{
    public static IQueryable<ReportFileDto> ToReportFileDTO(this IQueryable<ReportFile> reportFile)
    {
        var ret = reportFile.Select(r => new ReportFileDto
        {
            Id = r.Id,
            FileContents = Array.Empty<byte>(),
            DestinationFolder = r.DestinationFolder,
            Downloaded = r.Downloaded,
            DownloadedOn = r.DownloadedOn,
            FileContentType = r.FileContentType,
            FiledOn = r.FiledOn,
            FileName = r.FileName,
            ReportType = r.ReportType,
            SampleId = r.SampleId,
            FolderPath = r.FileStorage.FolderPath,
            NewFileName = r.FileStorage.NewFileName
        });

        return ret;
    }
}