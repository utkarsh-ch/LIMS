using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000.LabAssets;

public abstract class LabDocument : BaseModel
{
    [StringLength(250)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Folder { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public DocFormatType DocFormatType { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public List<LabDocumentVersion> Versions { get; set; } = [];
    [StringLength(100)]
    public string DocumentType { get; set; }
}

public enum DocFormatType
{
    [Description("Pdf")]
    Pdf,
    [Description("Text")]
    Text,
    [Description("Zip")]
    Zip,
    [Description("Image")]
    Image
}

public class MiscLabDocument : LabDocument
{
    public const string Discriminator = "miscdoc";
}

public class InstrumentLabDocument : LabDocument
{
    public const string Discriminator = "instdoc";
    public int InstrumentId { get; set; }
    public Instrument Instrument { get; set; }
}

public class InstrumentTypeLabDocument : LabDocument
{
    public const string Discriminator = "insttypedoc";
    public int InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }

}

public class SopLabDocument : LabDocument
{
    public const string Discriminator = "sopdoc";
    public int BatchSopId { get; set; }
    public BatchSop BatchSop { get; set; }
}

public class LabAssetTypeLabDocument : LabDocument
{
    public const string Discriminator = "assettypedoc";
    public int LabAssetTypeId { get; set; }
    public LabAssetType LabAssetType { get; set; }
 }

public class LabAssetLabDocument : LabDocument
{
    public const string Discriminator = "assetdoc";
    public int LabAssetId { get; set; }
    public LabAsset LabAsset { get; set; }
}