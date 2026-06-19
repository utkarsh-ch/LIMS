using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Analysis.Responses
{
    /// <summary>
    /// Response type for instrument sample data displayed in the raw data table
    /// </summary>
    public class InstrumentSampleDataRs
    {
        public int InstrumentSampleId { get; set; }

        // Fixed columns
        public string LabSampleNr { get; set; }
        public string FileName { get; set; }
        public string ClientName { get; set; }
        public double? SampleWeightG { get; set; }
        public double? VolumeML { get; set; }  // Converted from liters to mL
        public double? Dilution { get; set; }

        // Metadata
        public DateTime AcquiredOn { get; set; }
        public string RawSampleName { get; set; }

        // Dynamic analyte results - keyed by analyte name
        public Dictionary<string, AnalyteResultRs> AnalyteResults { get; set; } = new();
    }

    /// <summary>
    /// Individual analyte measurement result
    /// </summary>
    public class AnalyteResultRs
    {
        public int AnalyteId { get; set; }
        public string AnalyteName { get; set; }
        public double? MeasuredResult { get; set; }  // Null for non-detect
        public string RawMeasuredResult { get; set; }  // Original string from instrument
        public bool IsNonDetect { get; set; }  // True if should display as "ND"
        public double? RetentionTime { get; set; }
        public double? PeakArea { get; set; }
        public double? PeakHeight { get; set; }
    }

    /// <summary>
    /// Request to fetch sample data
    /// </summary>
    public class FetchSampleDataRequest
    {
        public int? AnalyticalBatchId { get; set; }
        public int? InstrumentId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
