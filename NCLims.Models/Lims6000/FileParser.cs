using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000;

public class FileParser : BaseModel
{
    [StringLength(50)] public string Version { get; set; }
    [Column(TypeName = "nvarchar(20)")] public DataFileType FileType { get; set; }
    [Column(TypeName = "nvarchar(20)")] public FieldDelimiterType FieldDelimiter { get; set; }

    [NotMapped] 
    public char Delimiter 
    {
        get
        {
            return FieldDelimiter switch
            {
                FieldDelimiterType.Tab => '\t',
                FieldDelimiterType.Space => ' ',
                FieldDelimiterType.Comma => ',',
                _ => throw new Exception("Unknown FieldDelimiter")
            };
        }
    }
        
    [Column(TypeName = "nvarchar(20)")]
    public DataFileSampleMultiplicity SampleMultiplicity { get; set; }
    public int InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }

    [NotMapped] 
    public int InstrumentId { get; set; }

    public ICollection<FileParserField> Fields { get; set; }
}

public enum FieldDelimiterType
{
    [Description("/t")]
    Tab = 1,
    [Description(" ")]
    Space = 2,
    [Description(",")]
    Comma = 3,
}

public enum DataFileType
{
    Txt = 1,
    Csv = 2,
    Xlsx = 3,
    Xlsm = 4
}

public enum DataFileSampleMultiplicity
{
    SingleSample = 1,
    MultiSample = 2
}