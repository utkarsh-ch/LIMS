namespace NCLims.Business;

public class OHStateService : USStateService
{
    public override bool FullManifestImport => true;
}