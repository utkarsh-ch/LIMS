using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000.Analytical;

public class ControlSampleSpecification : BaseModel
{
    [Column(TypeName = "nvarchar(50)")]
    public ControlSampleType ControlSampleType { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public ControlSampleCategory Category { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public ControlSampleAnalysis AnalysisType { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public ControlSampleQCSource  QCSource { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public ControlSamplePassCriteria PassCriteria { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public QCCondition QCCondition { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
}

public enum ControlSampleType
{
    [Description("Test Sample")]
    None,
    [Description("Reagent Blank Internal Standard")]
    RBIS,   // Reagent Blank Internal Standard
    [Description("Solvent Blank Internal Standard")]
    SBIS,   // Solvent Blank Internal Standard
    [Description("Compound Internal Standard")]
    ISTD,   // Compound Internal Standard
    [Description("Internal Calibration Verification")]
    ICV,    // Internal Calibration Verification
    [Description("System Suitability Check")]
    SSC,    // System Suitability Check
    [Description("Continuing Calibration Blank")]
    CCB,    // Continuing Calibration Blank
    [Description("Laboratory Control Blank")]
    LCB,    // Laboratory Control Blank
    [Description("Matrix Spike")]
    MS,     // Matrix Spike
    [Description("Matrix Spike Duplicate")]
    MSD,    // Matrix Spike Duplicate
    [Description("Homogenized Flower Sample")]
    HFS,    // Homogenized Flower Sample
    [Description("Laboratory  Control Sample")]
    LCS,    // Laboratory  Control Sample
    [Description("Sample Duplicate")]
    DUP,    // Sample Duplicate
    [Description("Laboratory Fortified Matrix")]
    LFM,    // Laboratory Fortified Matrix
    [Description("Laboratory Fortified Blank")]
    LFB,    // Laboratory Fortified Blank
    [Description("Positive Control Sample")]
    POS,    // Positive Control Sample
    [Description("Negative Control Sample")]
    NEG,    // Negative Control Sample
    [Description("Post Spike")]
    PS,     // Post Spike
    [Description("Reporting Limit Check")]
    RLC,    // Reporting Limit Check
    [Description("High Level Check")]
    HLC,    // High Level Check
}

public enum ControlSampleAnalysis
{
    None,
    ScaleBy_Vol_Dil_SW,
    ScaleBy_Vol_Dil
}

public enum ControlSampleCategory
{
    Blank,
    Matrix,
    Neat,
    Dup,
    ATTC
}

public enum ControlSampleQCSource
{
    [Description("Measured Result")]
    MeasuredResult,
    [Description("Concentration")]
    Concentration,
    [Description("Peak Area")]
    PeakArea_InternalStdAnalyte,
    [Description("RDP")]
    RDP
}

public enum ControlSamplePassCriteria
{
    TBD,
    [Description("{!S} Not Detected")]
    NotDetected,
    [Description("{!S} Detected")]
    Detected,
    [Description("{!S} < ILLOQ")]
    LessThanILLOQ,
    [Description("{!S} < {!F1}")]
    LessThanFactor,
    [Description("{!S} +/-{!F1} * StdDev")]
    PlusMinus_Factor1_x_StdDev_Internal,
    [Description("{!S} +/-{!F1} * StdDev over past {!H} days")]
    PlusMinus_Factor1_x_StdDev_Historical,
    [Description("{!S} Recovery Between {!L}% and {!H}%")]
    PercentRecoveryWithinTargetRange,
}

public enum QCCondition
{
    [Description("")]
    None,
    [Description(", when {!S} > {!F2} x LLOQ")]
    GreaterThan_Factor2_x_LLOQ
}

