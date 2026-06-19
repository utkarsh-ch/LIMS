using System;
using System.Collections.Generic;
using System.Linq;
using Ardalis.GuardClauses;
using Telerik.Windows.Documents.Spreadsheet.Model;

namespace NCLims.Business.FileParsers;

public class ExcelTableParser : BaseTableParser
{
    protected void Parse(Worksheet worksheet, int headerRowAbsolute, int firstColumnAbsolute, int senseColumnRelative, List<string> excludedColumns = null)
    {
        Guard.Against.Null(worksheet, nameof(worksheet));
        Guard.Against.Null(FieldSpecs, "Missing FieldSpecs");
        Guard.Against.Empty(FieldSpecs, "Missing FieldSpecs");

        var nrColumns = FieldSpecs.Count();
        if (firstColumnAbsolute < senseColumnRelative || senseColumnRelative >= nrColumns + firstColumnAbsolute)
            throw new ArgumentException("Sense column outside of specified columns");


        for (var relativeColumn = 0; relativeColumn < nrColumns; relativeColumn++)
            worksheet.Columns[firstColumnAbsolute + relativeColumn]
                .SetFormat(new CellValueFormat("Text"));

        var headerCellValues = Enumerable.Range(0, nrColumns)
            .Select(relativeCellPosition => worksheet.Cells[headerRowAbsolute, firstColumnAbsolute + relativeCellPosition]
                .GetValue().Value.RawValue).ToList();

        Errors = FileParserFieldSpec.ValidateHeader(headerCellValues, FieldSpecs.ToList());
        if (Errors.Any()) return;

        var dataRowAbsolute = headerRowAbsolute + 1;
        while (true)
        {
            var dataRowValues = Enumerable.Range(0, nrColumns)
                .Select(columnRelative => worksheet.Cells[dataRowAbsolute, firstColumnAbsolute + columnRelative]
                    .GetValue().Value.RawValue).ToList();
            if (string.IsNullOrWhiteSpace(dataRowValues[senseColumnRelative]))
                break;

            Errors.AddRange(FileParserFieldSpec.ValidateRow(dataRowValues, FieldSpecs, dataRowAbsolute, excludedColumns));
            if (Errors.Any()) return;

            var rowValues = new Dictionary<string, object>();
            foreach (var column in Enumerable.Range(0, nrColumns))
            {
                var valueName = FieldSpecs[column].FieldName;

                if (!FileParserFieldSpec.TryParse(dataRowValues[column], FieldSpecs[column], out var value) && !excludedColumns.Contains(valueName))
                    throw new InvalidOperationException($"Parse error in field {FieldSpecs[column].FieldName} in row {dataRowAbsolute}");
                rowValues.Add(valueName, value);
            }

            Values.Add(rowValues);
            dataRowAbsolute++;
        }
    }
}
