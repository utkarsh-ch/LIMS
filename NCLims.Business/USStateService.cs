namespace NCLims.Business;

public interface IUSStateService
{
    bool FullManifestImport { get; }
    bool SpecialProcessProduct { get; }
    bool ServingAndContainerResults { get; }
}

public abstract class USStateService : IUSStateService
{
    protected USStateService()
    {
    }
    public abstract bool FullManifestImport { get; }

    public virtual bool SpecialProcessProduct => true;
    public virtual bool ServingAndContainerResults => false;

    public static USStateService Create(string stateAbbreviation)
    {
        if (string.IsNullOrWhiteSpace(stateAbbreviation))
        {
            throw new System.ArgumentException($"'{nameof(stateAbbreviation)}' cannot be null or whitespace",
                nameof(stateAbbreviation));
        }

        return stateAbbreviation switch
        {
            "OH" => new OHStateService(),
            "MI" => new MIStateService(),
            _ => throw new System.ArgumentOutOfRangeException(nameof(stateAbbreviation),
                $"Unknown state abbreviation '{stateAbbreviation}'.")
        };
    }
}