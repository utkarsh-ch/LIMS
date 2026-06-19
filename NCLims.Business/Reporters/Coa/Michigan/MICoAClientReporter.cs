namespace NCLims.Business.Reporters.Coa.Michigan;

/// <summary>
/// Michigan-specific client reporter
/// Currently uses same positioning as base class
/// </summary>
public class MICoAClientReporter : CoAClientReporter
{
    public MICoAClientReporter()
    {
        // Michigan uses same positioning as base
        Left = 490;
        Top = 74;
    }
}
