using System.ComponentModel;

namespace NCLims.Models.Lims6000;

public enum PrepBatchState
{
    [Description("In Process")] InProcess = 10,
    [Description("Ready for Analysis")] ReadyForAnalysis = 20,
    [Description("Sent to Analysis")] SentToAnalysis = 30
}