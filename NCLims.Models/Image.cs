using System;

namespace NCLims.Models;

[Obsolete]
public class Image : BaseModel
{
    [Obsolete]
    public string Name { get; set; }
    [Obsolete]
    public ImageType ImageType { get; set; }
    [Obsolete]
    public bool Compressed { get; set; }
    [Obsolete]
    public byte[] ImageBytes { get; set; }
    [Obsolete]
    public int? SampleId { get; set; }
    [Obsolete]
    public virtual Sample Sample { get; set; }
}

public enum ImageType
{
    Unknown = 1,
    Bitmap = 2,
    Jpeg = 3
}