using Telerik.Windows.Documents.Fixed.Model.ColorSpaces;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Standard colors used in Certificate of Analysis reports
/// </summary>
public static class CoAColors
{
    /// <summary>Represents the Black color.</summary>
    public static RgbColor Black => new RgbColor();

    /// <summary>Represents the Grey color (RGB 150,150,150).</summary>
    public static RgbColor Grey => new RgbColor(150, 150, 150);

    /// <summary>Represents the Light Grey color (RGB 210,210,210).</summary>
    public static RgbColor LightGrey => new RgbColor(210, 210, 210);

    /// <summary>Represents the Muted Green color.</summary>
    public static RgbColor MutedGreen => new RgbColor(100, 46, 73, 0);

    /// <summary>Represents the Red color for failed tests (RGB 128,0,0).</summary>
    public static RgbColor Red => new RgbColor(128, 0, 0);

    /// <summary>Represents the Green color for passed tests (RGB 0,128,0).</summary>
    public static RgbColor Green => new RgbColor(0, 128, 0);

    /// <summary>Represents the Transparent color.</summary>
    public static RgbColor Transparent => new RgbColor(0, 0, 0, 0);

    /// <summary>Represents the White color.</summary>
    public static RgbColor White => new RgbColor(byte.MaxValue, byte.MaxValue, byte.MaxValue);

    /// <summary>Represents the Dark Blue color for headers (RGB 0,51,102).</summary>
    public static RgbColor DarkBlue => new RgbColor(0, 51, 102);
}
