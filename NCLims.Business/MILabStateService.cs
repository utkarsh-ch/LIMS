namespace NCLims.Business;

public class MIStateService : USStateService
{
    public override bool FullManifestImport => true;

    public override bool ServingAndContainerResults => true;
}