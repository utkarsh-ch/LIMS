using System;
using System.Collections.Generic;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Models.Lims6000;

public class InstrumentFile : BaseModel
{
    public string ApplicationName { get; set; }
    public string ApplicationVersion { get; set; }
    public DateTime? ApplicationOutputOn { get; set; }
    public string ApplicationOutputFilePath { get; set; }
    public string InstrumentName { get; set; }
    public DateTime? InstrumentFileGeneratedOn { get; set; }
    public string InstrumentFileGeneratedBy { get; set; }
    public DateTime InstrumentFileModifiedOn { get; set; }
    public string InstrumentFileModifiedBy { get; set; }
    public string OperatorName { get; set; }
    public string AnalystName { get; set; }
    public DateTime AcquiredOn { get; set; }
    public DateTime ImportedOn { get; set; }
    public FileStorage FileStorage { get; set; }
    public int InstrumentId { get; set; }
    public Instrument Instrument { get; set; }
    public int InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }
    public int? ApplicationUserId { get; set; }
    public ApplicationUser ApplicationUser { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public ICollection<InstrumentSample> InstrumentSamples { get; set; } = new List<InstrumentSample>();
}

public class InstrumentSample : BaseModel
{
    public string RawSampleName { get; set; }
    public string LabSampleNr { get; set; }
    public int ReplicateNumber { get; set; } = 1;
    public int? Rack { get; set; }
    public int? Vial { get; set; }
    public string DetectorName { get; set; }
    public string DetectorId { get; set; }
    public DateTime AcquiredOn { get; set; }
    public int? AssayRequestId { get; set; }
    public AssayRequest AssayRequest { get; set; }
    public int InstrumentFileId { get; set; }

    // These three fields are temporary.  They are used to parse aliquot info from datafiles during automated 
    // file import for development purposes.
    public double? SampleWeightG { get; set; }
    public double? VolumeL { get; set; }
    public double? Dilution { get; set; }

    public InstrumentFile InstrumentFile { get; set; }

    public int AnalyticalBatchSampleId { get; set; }
    public AnalyticalBatchSample AnalyticalBatchSample { get; set; }

    public ICollection<InstrumentSampleAnalyte> InstrumentAnalytes { get; set; } = new List<InstrumentSampleAnalyte>();
}

public class InstrumentSampleAnalyte : BaseModel
{
    public int PeakIdNr { get; set; }
    public string InstrumentAnalyteName { get; set; }
    public string RawMeasuredResult { get; set; }
    public double MeasuredResult { get; set; }
    public string DetectorChannel { get; set; }
    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }
    public bool GroupResult { get; set; }
    public double? RetentionTime { get; set; }
    public double? StartTime { get; set; }
    public double? EndTime { get; set; }
    public double? PeakArea { get; set; }
    public double? PeakHeight { get; set; }
    public double? Mass { get; set; }
    public int InstrumentSampleId { get; set; }
    public InstrumentSample InstrumentSample { get; set; }
}

