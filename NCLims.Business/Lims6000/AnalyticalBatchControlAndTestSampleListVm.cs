using NCLims.Data.Utilities;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000
{
    public class AnalyticalBatchControlAndTestSampleListVm
    {
        public AnalyticalBatchControlAndTestSampleListVm(PrepBatchSample pbSample)
        {
            AnalyticalBatchId = pbSample.AnalyticalBatchPrepSample.AnalyticalBatchId;
            PrepBatchId = pbSample.PrepBatchId;
            PrepBatchSampleId = pbSample.Id;
            AnalyticalBatchSampleId = pbSample.AnalyticalBatchPrepSample.Id;
            PrepBatchLabNr = pbSample.PrepBatch.LabBatchId;
            AnalyticalBatchLabNr = pbSample.AnalyticalBatchPrepSample.AnalyticalBatch.LabBatchId;
            Dilution = pbSample.Dilution;
            WeightG = pbSample.SampleWeightG;
            VolumeL = pbSample.ExtractionVolumeMl;
            SampleName = pbSample.BatchSampleNr;
            Order = pbSample.AnalyticalBatchPrepSample.SampleOrder;
            SampleType = (pbSample as PrepBatchControlSample)?.PrepBatchSopControlSample.ControlSampleSpecification
                .ControlSampleType
                .GetDescription() ?? ControlSampleType.None.GetDescription();
        }

        public AnalyticalBatchControlAndTestSampleListVm(AnalyticalBatchControlSample anBatchControlSample)
        {
            AnalyticalBatchId = anBatchControlSample.AnalyticalBatchId;
            PrepBatchId = null;
            PrepBatchSampleId = null;
            AnalyticalBatchSampleId = anBatchControlSample.Id;
            PrepBatchLabNr = null;
            AnalyticalBatchLabNr = anBatchControlSample.AnalyticalBatch.LabBatchId;
            Dilution = 1D;
            WeightG = 1D;
            VolumeL = 1D;
            SampleName = anBatchControlSample.AnalyticalControlSampleName;
            Order = anBatchControlSample.SampleOrder;
            SampleType = anBatchControlSample.AnalyticalBatchSopControlSample.ControlSampleSpecification
                .ControlSampleType.GetDescription();
        }
        public int AnalyticalBatchId { get; set; }
        public int? PrepBatchId { get; set; }
        public int? PrepBatchSampleId { get; set; }
        public int AnalyticalBatchSampleId { get; set; }
        public double? WeightG { get; set; }
        public double? VolumeL { get; set; }
        public double? Dilution { get; set; }
        public int? Vial { get; set; }
        public ControlSampleType ControlSampleType { get; set; }
        public int Order { get; set; }

        #region Binding Properties
        public string AnalyticalBatchLabNr { get; set; }
        public string? PrepBatchLabNr { get; set; }
        public string SampleName { get; set; }
        public string SampleType { get; set; }

        public string WeightGFmt =>
            WeightG is null ? "-" : WeightG.FormatDouble(4, DecimalFormatType.SignificantDigits);

        public string VolumeLFmt =>
            VolumeL is null ? "-" : VolumeL.FormatDouble(3, DecimalFormatType.SignificantDigits);

        public string DilutionFmt => Dilution is null ? "-" : ((int)Dilution.Value).ToString();


        #endregion
    }
}
