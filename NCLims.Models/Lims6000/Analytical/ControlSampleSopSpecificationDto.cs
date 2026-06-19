using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Utilities;

namespace NCLims.Models.Lims6000.Analytical;

public class ControlSampleSopSpecificationDto 
{
    public ControlSampleSpecification ControlSampleSpecification { get; set; }

    public List<PrepBatchControlSampleAnalyteSopSpecification> PrepBatchControlSampleAnalyteSopSpecifications
    { get; set; } = [];
    public List<AnalyticalBatchControlAnalyteSopSpecification> AnalyticalBatchControlAnalyteSopSpecifications
    { get; set; } = [];

    public List<ControlSampleAnalyteSopSpecification> ControlSampleAnalyteSopSpecifications =>
        PrepBatchControlSampleAnalyteSopSpecifications.Any()
            ? PrepBatchControlSampleAnalyteSopSpecifications.Cast<ControlSampleAnalyteSopSpecification>().ToList()
            : AnalyticalBatchControlAnalyteSopSpecifications.Cast<ControlSampleAnalyteSopSpecification>().ToList();
            
    public int? QCFactor1 { get; set; }
    public int? QCFactor2 { get; set; }
    public int? QCTargetRangeLow { get; set; }
    public int? QCTargetRangeHigh { get; set; }
    public int? HistoricalDays { get; set; }
    public string TargetUnits { get; set; }

    public string QCMethod()
    {
        var method = string.Empty;
        var criteria = ControlSampleSpecification.PassCriteria.GetEnumDescription();

        criteria = criteria.Replace("{!S}", ControlSampleSpecification.QCSource.GetEnumDescription());

        switch (ControlSampleSpecification.PassCriteria)
        {
            case ControlSamplePassCriteria.TBD:
                break;
            case ControlSamplePassCriteria.NotDetected:
            case ControlSamplePassCriteria.Detected:
            case ControlSamplePassCriteria.LessThanILLOQ:
                method = criteria;
                break;
            case ControlSamplePassCriteria.LessThanFactor:
                method = criteria.Replace("{!F1}", QCFactor1?.ToString());
                break;
            case ControlSamplePassCriteria.PlusMinus_Factor1_x_StdDev_Internal:
                method = criteria.Replace("{!F1}", QCFactor1?.ToString());
                break;
            case ControlSamplePassCriteria.PlusMinus_Factor1_x_StdDev_Historical:
                method = criteria
                    .Replace("{!F1}", QCFactor1?.ToString() ?? "??")
                    .Replace("{!F1}", HistoricalDays?.ToString() ?? "??");
                break;
            case ControlSamplePassCriteria.PercentRecoveryWithinTargetRange:
                method = criteria
                    .Replace("{!L}", QCTargetRangeLow?.ToString() ?? "??")
                    .Replace("{!H}", QCTargetRangeHigh?.ToString() ?? "??");
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        var qcCondition = ControlSampleSpecification.QCCondition.GetEnumDescription()
            .Replace("{!S}", ControlSampleSpecification.QCSource.GetEnumDescription());
            
        switch (ControlSampleSpecification.QCCondition)
        {
            case QCCondition.None:
                break;
            case QCCondition.GreaterThan_Factor2_x_LLOQ:
                method += qcCondition.Replace("{!F2}", QCFactor2?.ToString() ?? "??");
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return method;
    }

    public double? GetSource(AnalyticalBatchSampleAnalyteResult result)
    {
        var source = ControlSampleSpecification.QCSource switch
        {
            ControlSampleQCSource.MeasuredResult => result.MeasuredResult,
            ControlSampleQCSource.Concentration => result.Concentration,
            ControlSampleQCSource.PeakArea_InternalStdAnalyte => result.PeakArea,
            ControlSampleQCSource.RDP => result.DuplicateRpd,
            _ => throw new ArgumentOutOfRangeException()
        };
        return source;
    }

        

}