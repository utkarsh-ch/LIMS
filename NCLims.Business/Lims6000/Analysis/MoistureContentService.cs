namespace NCLims.Business.Lims6000.Analysis;

public interface IMoistureContentService
{
    double? WetWeightG(double? panTareG, double? grossWetWeightG);
    double? DryWeight(double? panTareG, double? grossDryWeightG);
    double? PercentLossOnDrying(double? wetWeightG, double? dryWeightG);
    double? DryWeightFromPcAndWetWeight(double? percent, double? wetWeightG);
}

public class MoistureContentService : IMoistureContentService
{
    public double? WetWeightG(double? panTareG, double? grossWetWeightG)
    {
        if (panTareG is null) return null;
        if (grossWetWeightG is null) return null;
        return grossWetWeightG.Value - panTareG.Value;
    }

    public double? DryWeight(double? panTareG, double? grossDryWeightG)
    {
        if (panTareG is null) return null;
        if (grossDryWeightG is null) { return null; }
        return grossDryWeightG.Value - panTareG.Value;
    }

    public double? PercentLossOnDrying(double? wetWeightG, double? dryWeightG)
    {
        if (wetWeightG is null) return null;
        if (dryWeightG < 0.001) return null;
        if (dryWeightG is null) return null;
        return (1 - (dryWeightG.Value / wetWeightG.Value)) * 100;
    }

    public double? DryWeightFromPcAndWetWeight(double? percent, double? wetWeightG)
    {
        if (percent is null) return null;
        if (wetWeightG is null) return null;
        var dryWeight = wetWeightG - (wetWeightG * percent / 100D) ;
        return dryWeight;
    }
}