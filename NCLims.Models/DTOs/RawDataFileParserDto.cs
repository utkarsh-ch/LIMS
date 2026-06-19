using NCLims.Models.Enums;
using System;

namespace NCLims.Models.DTOs;

public class RawDataFileParserDto
{
    public string FilePath { get; set; }
    public string FileExtension { get; set; }
    public int InstrumentTypeId { get; set; }
    public string FileText { get; set; }
    public byte[] FileContent { get; set; }
    public DateTime FileCreationTime { get; set; }
    public InstrumentFileParserType InstrumentFileParser { get; set; }
}