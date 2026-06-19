using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Models.Lims6000;

public class PrepBatchSopControlSample : BaseModel
{
    public SopBatchPositionType SopBatchPositionType { get; set; }
    public int ControlSampleOrder { get; set; }
    public int PrepBatchSopId { get; set; }
    public PrepBatchSop PrepBatchSop { get; set; }
    public int? QCFactor1 { get; set;  }
    public int? QCFactor2 { get; set; }
    public int? QCTargetRangeLow { get; set; }
    public int? QCTargetRangeHigh { get; set; }
    public int? HistoricalDays { get; set; }
    public int ControlSampleSpecificationId { get; set; }
    public ControlSampleSpecification ControlSampleSpecification { get; set; }

    public ICollection<PrepBatchControlSampleAnalyteSopSpecification>
        ControlSampleAnalyteSopSpecifications { get; set; } = [];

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
            dto.PrepBatchControlSampleAnalyteSopSpecifications = [..ControlSampleAnalyteSopSpecifications.ToList()];

        return dto;
    }


    public virtual PrepBatchControlSample CreateControlSample(
        [NotNull] string labBatchNr, 
        int replicateNumber, 
        PrepBatchSample partnerSample = null)
    {
        ArgumentNullException.ThrowIfNull(labBatchNr);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(replicateNumber);
        if (partnerSample is not null) throw new InvalidOperationException("This is not a dup sop control sample.");

        var prepBatchControlSample = new PrepBatchControlSample();

        InitPrepBatchControlSample(labBatchNr, replicateNumber, prepBatchControlSample, PrepBatchSop);

        return prepBatchControlSample;
    }

    protected void InitPrepBatchControlSample(string labBatchNr, int replicateNumber,
        PrepBatchControlSample prepBatchControlSample, PrepBatchSop prepBatchSop)
    {
        prepBatchControlSample.Description = ControlSampleSpecification.ControlSampleType.ToString();
        prepBatchControlSample.PrepBatchSopControlSample = this;
        prepBatchControlSample.RepNumber = replicateNumber;
        prepBatchControlSample.SampleWeightG = prepBatchSop?.NominalWeightG;
        prepBatchControlSample.Dilution = prepBatchSop?.DefaultDilution;
        prepBatchControlSample.ExtractionVolumeMl = prepBatchSop?.DefaultExtractionVolumeMl;
    }
}

public class PrepBatchSopDupControlSample : PrepBatchSopControlSample
{
    public int? PartnerSopControlSampleId { get; set; }

    public PrepBatchSopControlSample PartnerSopControlSample { get; set; }

    public override PrepBatchControlSample CreateControlSample(
        [NotNull] string labBatchNr,
        int replicateNumber,
        PrepBatchSample partnerSample = null)
    {
        ArgumentNullException.ThrowIfNull(labBatchNr);
        ArgumentNullException.ThrowIfNull(partnerSample);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(replicateNumber);

        var prepBatchControlSample = new PrepBatchDupControlSample();

        var baseNr = partnerSample is PrepBatchManifestSample
            ? partnerSample.BatchSampleNr
            : labBatchNr;

        InitPrepBatchControlSample(baseNr, replicateNumber, prepBatchControlSample, PrepBatchSop);

        prepBatchControlSample.PartnerSample = partnerSample;

        return prepBatchControlSample;
    }

}


