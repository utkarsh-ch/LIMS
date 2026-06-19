using System.Collections.Generic;
using NCLims.Data.Utilities;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

public class BlankStandardResultSampleVm
{
    public ControlSampleType ControlSampleType { get; set; }
    public QCStatus? QCStatus { get; set; }


    #region Binding Properties
    public string FileName { get; set; }
    public string LabSampleNr { get; set; }

    public string PassFmt => QCStatus?.GetDescription() ?? "Missing Data";
    public List<BlankStandardResultSampleAnalyteVm> Analytes { get; set; } = [];
    public bool Removed { get; set; }
    #endregion
}