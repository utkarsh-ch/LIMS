using System;
using System.ComponentModel.DataAnnotations;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models;

public class FileStorage : BaseModel
{
    [Required]
    [StringLength(150)]
    public string FileName { get; set; }
    [Required]
    [StringLength(500)]
    public string NewFileName { get; set; }
    [Required]
    [StringLength(500)]
    public string FolderPath { get; set; }
    public int? ClientId { get; set; }
    public int? SampleId { get; set; }
    public int? ReportFileId { get; set; }
    public int? RawDataFileId { get; set; }
    public int? InstrumentFileId { get; set; }
    public int? LabDocumentVersionId { get; set; }
    public DateTime FileCreatedOn { get; set; }
    public DateTime? FileModifiedOn { get; set; }
    public virtual Client Client { get; set; }
    public virtual Sample Sample { get; set; }
    public virtual ReportFile ReportFile { get; set; }
    public InstrumentFile InstrumentFile { get; set; }
    public virtual LabDocumentVersion LabDocumentVersion { get; set; }
}