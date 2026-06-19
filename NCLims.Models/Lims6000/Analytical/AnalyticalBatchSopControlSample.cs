using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NCLims.Models.Lims6000.Analytical;

public class AnalyticalBatchSopControlSample : BaseModel
{
    [Column(TypeName = "nvarchar(50)")] 
    public SopBatchPositionType SopBatchPositionType { get; set; }
    public int EveryNSamples { get; set; }
    public int ControlSampleOrder { get; set; }
    public int ControlSampleSpecificationId { get; set; }
    public ControlSampleSpecification ControlSampleSpecification { get; set; }
    public int? QCFactor1 { get; set; }
    public int? QCFactor2 { get; set; }
    public int? QCTargetRangeLow { get; set; }
    public int? QCTargetRangeHigh { get; set; }
    public int? HistoricalDays { get; set; }

    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchSop AnalyticalBatchSop { get; set; }

    public ICollection<AnalyticalBatchControlAnalyteSopSpecification>
        ControlSampleAnalyteSopSpecifications { get; set; } = [];
    public ICollection<AnalyticalBatchControlSample> AnalyticalBatchControlSamples { get; set; }

    public ControlSampleSopSpecificationDto GetControlSampleSpecificationDto()
    {
        var dto = new ControlSampleSopSpecificationDto
        {
            ControlSampleSpecification = ControlSampleSpecification,
            QCFactor1 = QCFactor1,
            QCFactor2 = QCFactor2,
            QCTargetRangeHigh = QCTargetRangeHigh,
            QCTargetRangeLow = QCTargetRangeLow,
            HistoricalDays = HistoricalDays
        };

        if (dto.ControlSampleSpecification.PassCriteria == ControlSamplePassCriteria.PercentRecoveryWithinTargetRange)
            dto.AnalyticalBatchControlAnalyteSopSpecifications = [.. ControlSampleAnalyteSopSpecifications.ToList()];

        return dto;
    }


    public AnalyticalBatchControlSample CreateControlSample(AnalyticalBatch analyticalBatch, int controlIndex)
    {
        ArgumentNullException.ThrowIfNull(analyticalBatch);
        var sampleSpec = new SampleSpecification(analyticalBatch.LabBatchId, ControlSampleSpecification.ControlSampleType, controlIndex);
            
        var sample = new AnalyticalBatchControlSample
        {
            AnalyticalBatchSopControlSample = this,
            AnalyticalBatch = analyticalBatch,
            AnalyticalControlSampleName = sampleSpec.FullSampleName,
            RepNumber = controlIndex
        };
        return sample;
    }
}