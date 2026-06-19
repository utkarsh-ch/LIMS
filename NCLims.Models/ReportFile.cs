using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ReportFile : BaseModel
{
    [Required]
    [StringLength(150)]
    public string FileName { get; set; }
    public ReportType ReportType { get; set; }
    public int? SampleId { get; set; }
    public Sample Sample { get; set; }

    [Obsolete]
    public byte[] FileContents { get; set; }
    public bool Downloaded { get; set; }
    public FileContentType FileContentType { get; set; }
    public DateTime FiledOn { get; set; }
    public DateTime? DownloadedOn { get; set; }
    public DateTime CreatedOn { get; set; }
    [Required]
    [StringLength(150)]
    public string DestinationFolder { get; set; }
    public int? ManifestId { get; set; }
    public virtual ICollection<ReportHistory> ReportHistories { get; set; } = new List<ReportHistory>();
    public virtual FileStorage FileStorage { get; set; }
    public virtual Manifest Manifest { get; set; }
}

public enum ReportType
{
    MetrcCsv = 1,
    CoA = 2,
    CcResults = 3,
    ManifestReport = 4
}

public enum FileContentType
{
    Binary = 0,
    CompressedText = 1,
}