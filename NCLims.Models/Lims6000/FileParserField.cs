using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000;

public abstract class FileParserField : BaseModel
{
    [StringLength(50)]
    public string FieldName { get; set; }
    public bool Required { get; set; }
    public bool FileVersionSignal { get; set; }
    [StringLength(50)]
    public string BindingProperty { get; set; }
    [StringLength(50)]
    public string Minimum { get; set; }
    [StringLength(50)]
    public string Maximum { get; set; }
    public string DefaultValue { get; set; }
    [StringLength(50)]
    public string NotApplicableSignal { get; set; }
    public bool UseDefaultIfNoParse { get; set; }
    [StringLength(250)]
    public string RegexFormat { get; set; }
    [Column(TypeName = "nvarchar(20)")]
    public DataFileLevel DataFileLevel { get; set; }
    [StringLength(50)]
    public string SectionOrTableName { get; set; }
    public int FileParserId { get; set; }
    public FileParser FileParser { get; set; }
}

public class SingleValueParserField : FileParserField
{
}

public class TableValueParserField : SingleValueParserField
{
    public int ColumnIndex { get; set; }
}


public enum DataFileLevel
{
    File = 1,
    Sample = 2,
    Analyte = 3
}

public enum ParserType
{
    LabSolutionsOutput = 1
}

