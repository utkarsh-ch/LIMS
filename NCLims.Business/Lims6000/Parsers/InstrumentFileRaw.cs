using System;
using System.Collections.Generic;
using NCLims.Models;
using NCLims.Models.Lims6000;
using static System.DateTime;


namespace NCLims.Business.Lims6000.Parsers
{
    public class InstrumentFileRaw
    {
        public string ImportedFileName { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationVersion { get; set; }
        public DateTime? ApplicationOutputDate { get; set; }
        public string ApplicationOutputTime { get; set; }
        public string ApplicationOutputFilePath { get; set; }
        public string InstrumentName { get; set; }
        public DateTime? InstrumentFileGeneratedOn { get; set; }
        public string InstrumentFileGeneratedBy { get; set; }
        public DateTime? InstrumentFileModifiedOn { get; set; }
        public string InstrumentFileModifiedBy { get; set; }
        public string AnalystName { get; set; }
        public string OperatorName { get; set; }
        public DateTime ImportedOn { get; set; }
        public int InstrumentId { get; set; }
        public Instrument Instrument { get; set; }
        public int InstrumentTypeId { get; set; }
        public InstrumentType InstrumentType { get; set; }

        public ICollection<InstrumentSampleRaw> InstrumentSampleRaws { get; set; } = new List<InstrumentSampleRaw>();

        public InstrumentFile MapToInstrumentFile(
            int applicationUserId,
            int labid)
        {
            var instFile = new InstrumentFile
            {
                AcquiredOn = InstrumentFileGeneratedOn ?? ImportedOn,
                AnalystName = InstrumentFileGeneratedBy,
                ApplicationName = ApplicationName,
                ApplicationVersion = ApplicationVersion,
                ApplicationOutputFilePath = ApplicationOutputFilePath,
                InstrumentName = InstrumentName,
                InstrumentFileGeneratedOn = InstrumentFileGeneratedOn,
                InstrumentFileGeneratedBy = InstrumentFileGeneratedBy,
                ImportedOn = ImportedOn,
                ApplicationUserId = applicationUserId,
                InstrumentId = InstrumentId,
                InstrumentTypeId = InstrumentTypeId,
                LabId = labid,
            };

            return instFile;
        }
    }

    public class InstrumentSampleRaw
    {
        public string RawSampleName { get; set; }
        public int? Rack { get; set; }
        public int? Vial { get; set; }
        public string DetectorName { get; set; }
        public string DetectorId { get; set; }
        public string AcquiredOn { get; set; }

        // These three fields are temporary.  They are used to parse aliquot info from datafiles during automated 
        // file import for development purposes.
        public double? SampleWeightG { get; set; }
        public double? VolumeL { get; set; }
        public double? Dilution { get; set; }


        public ICollection<InstrumentSampleAnalyteRaw> InstrumentAnalyteRaws { get; set; } = new List<InstrumentSampleAnalyteRaw>();

        public InstrumentSample MapToInstrumentSample(int? assayRequestId, int analyticalBatchSampleId)
        {
            TryParse(AcquiredOn, out var acquiredOn);
            var ret = new InstrumentSample
            {
                RawSampleName = RawSampleName,
                Rack = Rack,
                Vial = Vial,
                DetectorName = DetectorName,
                AcquiredOn = acquiredOn,
                SampleWeightG = SampleWeightG,
                VolumeL = VolumeL,
                Dilution = Dilution,
                AssayRequestId = assayRequestId,
                AnalyticalBatchSampleId = analyticalBatchSampleId
            };
            return ret;
        }
    }

    public class InstrumentSampleAnalyteRaw
    {
        public int PeakIdNr { get; set; }
        public string InstrumentAnalyteName { get; set; }
        public string MeasuredResult { get; set; }
        public string DetectorChannel { get; set; }
        public bool GroupResult { get; set; }
        public string RetentionTime { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string PeakArea { get; set; }
        public string PeakHeight { get; set; }
        public string Mass { get; set; }

        public InstrumentSampleAnalyte MapToInstrumentSampleAnalyte(int analyteId)
        {
            var ret = new InstrumentSampleAnalyte
            {
                PeakIdNr = PeakIdNr,
                InstrumentAnalyteName = InstrumentAnalyteName,
                DetectorChannel = DetectorChannel,
                GroupResult = GroupResult,
                RetentionTime = DoubleTryParse(RetentionTime),
                StartTime = DoubleTryParse(StartTime),
                EndTime = DoubleTryParse(EndTime),
                PeakArea = DoubleTryParse(PeakArea),
                PeakHeight = DoubleTryParse(PeakHeight),
                Mass = DoubleTryParse(Mass),
                MeasuredResult = DoubleTryParse(MeasuredResult) ?? 0D,
                RawMeasuredResult = MeasuredResult,
                AnalyteId = analyteId
            };
            return ret;
        }

        private int? IntTryParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            if (!int.TryParse(input, out var parsed)) return null;
            return parsed;
        }

        private double? DoubleTryParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            if (!double.TryParse(input, out var parsed)) return null;
            return parsed;
        }


    }
}
