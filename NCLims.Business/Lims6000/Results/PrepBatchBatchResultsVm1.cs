using System;
using System.Collections.Generic;
using NCLims.Models.Enums;
using NCLims.Utilities.Constants;

namespace NCLims.Business.Lims6000.Results
{
    public class PrepBatchBatchResultsVm
    {
        #region Binding Properties ------------------------
        public string PrepLabBatchNr { get; set; }
        public string AnalyticalLabBatchNr { get; set; }
        public string Sop { get; set; }
        public string ProcessedBy { get; set; } = "tbd";
        public string Comments { get; set; }
        public string MeasuredUnits { get; set; }
        public string ConcentrationUnits { get; set; }
        public string PrepBatchAcceptedFmt => PrepBatchAccepted ? "Accepted" : string.Empty;
        public string AnalyticalBatchAcceptedFmt => AnalyticalBatchAccepted ? "Accepted" : string.Empty;
        public string ProcessedOnFmt => ProcessedOn.ToString(TimeFormats.QCShortDateTime);

        public List<AnalyteLookupVm> AnalyteLookupVms { get; set; } = [];

        public List<PrepBatchResultsSampleVm> PrepBatchResultsSampleVms { get; set; } = [];
        #endregion  -----------------------------------------

        public bool PrepBatchAccepted { get; set; }
        public bool AnalyticalBatchAccepted { get; set; }
        public DateTime ProcessedOn { get; set; }


        public int PrepBatchId { get; set; }
        public int AnalyticalBatchId { get; set; }
        public int SopId { get; set; }

        public DecimalFormatType DecimalFormatType { get; set; }
        public int SignificantDigits { get; set; }

    }
}