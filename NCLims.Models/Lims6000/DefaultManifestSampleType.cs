namespace NCLims.Models.Lims6000;

public class DefaultManifestSampleType : DynamicRowModel
{
    public int ManifestSampleTypeId { get; set; }
    public ManifestSampleType ManifestSampleType { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
}