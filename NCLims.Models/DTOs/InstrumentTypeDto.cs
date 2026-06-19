using NCLims.Models.Enums;
using System.Linq;

namespace NCLims.Models.DTOs;

public class InstrumentTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string MeasurementType { get; set; }
    public string DataFolder { get; set; }
    public InstrumentFileParserType InstrumentFileParser { get; set; }
}
public static class InstrumentTypeDTOExtension
{
    public static IQueryable<InstrumentTypeDto> ToInstrumentTypeDTO(this IQueryable<InstrumentType> instrumentType)
    {
        var ret = instrumentType.Select(i => new InstrumentTypeDto
        {
            Id = i.Id,
            DataFolder = i.DataFolder,
            InstrumentFileParser = i.InstrumentFileParser,
            MeasurementType = i.MeasurementType,
            Name = i.Name
        });

        return ret;
    }
}