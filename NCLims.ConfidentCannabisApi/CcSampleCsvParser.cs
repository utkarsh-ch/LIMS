using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;

namespace NCLims.ConfidentCannabisApi;

public interface ICcSampleCsvParser
{
    List<string> Errors { get; }
    IEnumerable<CcSampleImport> Samples { get; set; }
    CcSampleCsvParser ParseToCsv(Stream stream, string manifestId);
}

public class CcSampleCsvParser : ICcSampleCsvParser
{
    private readonly IReader _csvReader;

    public List<string> Errors { get; protected set; } = new List<string>();
    public IEnumerable<CcSampleImport> Samples { get; set; }

    public CcSampleCsvParser()
    {
    }

    public CcSampleCsvParser ParseToCsv(Stream stream, string manifestId)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        return ParseToCsv(stream, manifestId, csv);
    }

    // This is for unit testing purposes (maybe)
    protected CcSampleCsvParser ParseToCsv(Stream stream, string manifestId, IReader csv)
    {
        try
        {
            var ccSamples = csv.GetRecords<CcSampleImport>().ToList();

            if (!ValidateCsv(ccSamples, manifestId))
            {
                Errors.Add($"Selected file is not for Manifest Id: {manifestId}");
            }

            Samples = ccSamples;
        }
        catch (Exception e)
        {
            Errors.Add($"Incorrect Confident Cannabis Sample file: {e.Message}");
            return this;
        }

        return this;
    }

    private bool ValidateCsv(IEnumerable<CcSampleImport> samples, string manifestId)
    {
        var isValid = samples.All(s => s.ManifestId.PadLeft(10, '0') == manifestId);
        return isValid;
    }
}