using System;
using NCLims.Data.Utilities;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;
using static NCLims.Models.Lims6000.Analytical.QCStatus;

namespace NCLims.Business.Lims6000.Results
{
    public abstract class PrepBatchResultsSampleAnalyteResultVm
    {
        protected PrepBatchResultsSampleAnalyteResultVm(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType)
        {
            QCStatus = sar.QCStatus;
            Concentration = sar.Concentration;
            MeasuredResult = sar.MeasuredResult;
            AboveULoq = sar.AboveULoq;
            ControlSampleType = controlSampleType ?? ControlSampleType.None;
            AnalyteId = sar.AnalyticalBatchSopAnalyte.AnalyteId;
            AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name;
            BelowLLoq = sar.BelowLLoq;
            SignificantDigits = sar.AnalyticalBatchSopAnalyte.AnalyticalBatchSop.SignificantDigits;
            DecimalFormatType = sar.AnalyticalBatchSopAnalyte.AnalyticalBatchSop.DecimalFormatType;
            ULOQ = sar.ULoq;
            LLOQ = sar.LLoq;
            Order = sar.AnalyticalBatchSopAnalyte.AnalystDisplayOrder ?? 0;
            IsComputed = sar.AnalyticalBatchSopAnalyte.Computed;
        }
        #region Binding Properties

        public virtual string? ValueFmt { get; set; }
        public virtual string? Status { get; set; }
        #endregion

        public int AnalyteId { get; set; }
        public string AnalyteName { get; set; }
        public ControlSampleType ControlSampleType { get; set; }
        public QCStatus? QCStatus { get; set; }
        public DecimalFormatType DecimalFormatType { get; set; } = DecimalFormatType.SignificantDigits;
        public int SignificantDigits { get; set; } = 3;
        public int Order { get; set; }
        public bool IsComputed { get; set; }
        public double? Concentration { get; set; }
        public double? MeasuredResult { get; set; }
        public bool? BelowLLoq { get; set; }
        public bool? AboveULoq { get; set; }
        public double? LLOQ { get; set; }
        public double? ULOQ { get; set; }

        public static PrepBatchResultsSampleAnalyteResultVm Create(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType controlType)
        {
            PrepBatchResultsSampleAnalyteResultVm analyteVm;

            switch (controlType)
            {
                case ControlSampleType.None:
                    analyteVm = sar.AnalyticalBatchSopAnalyte.Computed 
                        ? new PrepBatchTestSampleComputedAnalyteResultsVm1(sar, controlType) 
                        : new PrepBatchTestSampleAnalyteResultsVm1(sar, controlType);
                    break;
                case ControlSampleType.DUP:
                    analyteVm = sar.AnalyticalBatchSopAnalyte.Computed
                        ? new PrepBatchDupResultsSampleComputedAnalyteVm1(sar, controlType)
                        : new PrepBatchDupResultsSampleAnalyteVm1(sar, controlType);
                    break;
                case ControlSampleType.RBIS:
                    analyteVm = sar.AnalyticalBatchSopAnalyte.Computed
                        ? new PrepBatchBlankResultsSampleComputedAnalyteVm1(sar, controlType)
                        : new PrepBatchBlankResultsSampleAnalyteVm1(sar, controlType);
                    break;

                case ControlSampleType.SBIS:
                case ControlSampleType.ISTD:
                case ControlSampleType.ICV:
                case ControlSampleType.SSC:
                case ControlSampleType.CCB:
                case ControlSampleType.LCB:
                case ControlSampleType.MS:
                case ControlSampleType.MSD:
                case ControlSampleType.HFS:
                case ControlSampleType.LCS:
                case ControlSampleType.LFM:
                case ControlSampleType.LFB:
                case ControlSampleType.POS:
                case ControlSampleType.NEG:
                case ControlSampleType.PS:
                case ControlSampleType.RLC:
                case ControlSampleType.HLC:
                    throw new NotImplementedException();
                default:
                {
                    throw new InvalidOperationException("Unknown ControlSampleType.");
                }
            }

            return analyteVm;
        }
    }

 

    public class PrepBatchTestSampleAnalyteResultsVm1 : PrepBatchResultsSampleAnalyteResultVm
    {
        public override string ValueFmt
        {
            get
            {
                if (BelowLLoq ?? false) return $"<{LLOQ.FormatDouble(3, DecimalFormatType.SignificantDigits)}";
                if (AboveULoq ?? false) return ">ULOQ";
                return Concentration switch
                {
                    null => "No Data",
                    0D => "ND",
                    _ => Concentration.FormatDouble(3, DecimalFormatType.SignificantDigits)
                };
            }
        }

        public override string? Status
        {
            get
            {
                if (Concentration is null) return "-";
                if (AboveULoq ?? false) return ">ULOQ";
                return "Valid";
            }
        }

        public PrepBatchTestSampleAnalyteResultsVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType) 
            : base(sar, controlSampleType)
        {
        }
    }

    public class PrepBatchTestSampleComputedAnalyteResultsVm1 : PrepBatchTestSampleAnalyteResultsVm1
    {
        public override string ValueFmt
        {
            get
            {
                if (BelowLLoq ?? false) return $"<LOQ";
                if (AboveULoq ?? false) return $">{ULOQ.FormatDouble(3, DecimalFormatType.SignificantDigits)}";
                return Concentration switch
                {
                    null => "Missing Data",
                    0D => "<LOQ",
                    _ => Concentration.FormatDouble(3, DecimalFormatType.SignificantDigits)
                };
            }
        }

        public override string? Status
        {
            get
            {
                if (Concentration is null) return "-";
                if (AboveULoq ?? false) return ">ULOQ";
                return "Valid";
            }
        }

        public PrepBatchTestSampleComputedAnalyteResultsVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType) 
            : base(sar, controlSampleType)
        {
        }
    }

    public class PrepBatchBlankResultsSampleAnalyteVm1 : PrepBatchResultsSampleAnalyteResultVm
    {
        #region Binding Properties

        public override string ValueFmt =>
            MeasuredResult is null
                ? "No Data"
                : MeasuredResult.FormatDouble(SignificantDigits, DecimalFormatType);

        public override string? Status => MeasuredResult is null ? "-" : QCStatus?.GetDescription();

        #endregion

        public PrepBatchBlankResultsSampleAnalyteVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType) 
            : base(sar, controlSampleType)
        {
        }
    }


    public class PrepBatchBlankResultsSampleComputedAnalyteVm1 : PrepBatchBlankResultsSampleAnalyteVm1
    {
        #region Binding Properties

        public override string ValueFmt
        {
            get
            {
                if (BelowLLoq ?? false) return $"<LOQ";
                if (AboveULoq ?? false) return $">{ULOQ.FormatDouble(3, DecimalFormatType.SignificantDigits)}";
                return MeasuredResult switch
                {
                    null => "Missing Data",
                    0D => "<LOQ",
                    _ => MeasuredResult.FormatDouble(3, DecimalFormatType.SignificantDigits)
                };
            }
        }

        public override string? Status => string.Empty;

        #endregion

        public PrepBatchBlankResultsSampleComputedAnalyteVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType) 
            : base(sar, controlSampleType)
        {
        }
    }

    public class PrepBatchDupResultsSampleAnalyteVm1 : PrepBatchTestSampleAnalyteResultsVm1
    {
        public double? RpdPc { get; set; }
        public PrepBatchTestSampleAnalyteResultsVm1 PartnerAnalyteResultVm { get; set; }

        #region Binding Properties

        public override string? Status
        {
            get
            {
                if (RpdPc is null) return "-";
                if (QCStatus == NoQCPerCondition) return "<10xLLOQ";
                return $"{RpdPc.FormatDouble(1, DecimalFormatType.DigitsAfterTheDecimalPoint)}%";
            }
        }

        public virtual string PartnerValueFmt => PartnerAnalyteResultVm.ValueFmt;
        

        #endregion

        public PrepBatchDupResultsSampleAnalyteVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType) 
            : base(sar, controlSampleType)
        {
        }
    }

    public class PrepBatchDupResultsSampleComputedAnalyteVm1 : PrepBatchDupResultsSampleAnalyteVm1
    {
        public double? RpdPc { get; set; }
        public PrepBatchTestSampleAnalyteResultsVm1 PartnerAnalyteResultVm { get; set; }

        #region Binding Properties

        public override string ValueFmt
        {
            get
            {
                if (BelowLLoq ?? false) return $"<LOQ";
                if (AboveULoq ?? false) return $">{ULOQ.FormatDouble(3, DecimalFormatType.SignificantDigits)}";
                return Concentration switch
                {
                    null => "Missing Data",
                    0D => "<LOQ",
                    _ => Concentration.FormatDouble(3, DecimalFormatType.SignificantDigits)
                };
            }
        }

        public override string? Status => string.Empty;
        
        public virtual string PartnerValueFmt => PartnerAnalyteResultVm.ValueFmt;


        #endregion

        public PrepBatchDupResultsSampleComputedAnalyteVm1(AnalyticalBatchSampleAnalyteResult sar, ControlSampleType? controlSampleType)
            : base(sar, controlSampleType)
        {
        }
    }

}
