using System;
using System.Collections.Generic;
using System.Linq;
using Ardalis.GuardClauses;

namespace NCLims.Business.FileParsers;

public class FileParserFieldSpec
{
    public string FieldName { get; set; }
    public Type FieldType { get; set; }
    public string HeaderSignature { get; set; }
    public int MaxLength { get; set; }
    public bool Required { get; set; }

    public FileParserFieldSpec(string fieldName, string headerSignature, Type fieldType, bool required, int maxLength = 50)
    {
        FieldName = fieldName;
        FieldType = fieldType;
        HeaderSignature = headerSignature;
        MaxLength = maxLength;
        Required = required;
    }

    public static bool TryParse(string fieldValue, FileParserFieldSpec spec, out object result)
    {
        result = null;
        if (spec == null) throw new ArgumentNullException(nameof(spec));
        try
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                if (spec.Required) return false;
                return true;
            }

            var trimmedFieldValue = fieldValue.Trim();

            if (spec.FieldType == typeof(string))
            {
                result = trimmedFieldValue;
                return true;
            }

            if (spec.FieldType == typeof(DateTime))
            {
                result = double.TryParse(trimmedFieldValue, out var doubleValue);
                result = DateTime.FromOADate(doubleValue);
                return true;
            }

            result = Convert.ChangeType(trimmedFieldValue, spec.FieldType);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static List<string> ValidateHeader(List<string> header, List<FileParserFieldSpec> fieldSpecs)
    {
        if (header == null) throw new ArgumentNullException(nameof(header));
        if (fieldSpecs == null) throw new ArgumentNullException(nameof(fieldSpecs));

        var errors = new List<string>();
        if (header.Count() != fieldSpecs.Count())
        {
            errors.Add($"Header has {header.Count} values, expected {fieldSpecs.Count}. ");
            return errors;
        }

        var specCount = fieldSpecs.Count;
        for (var i = 0; i < specCount; i++)
        {
            var columnHeader = header[i];
            var fieldSpec = fieldSpecs[i];

            if (string.IsNullOrWhiteSpace(columnHeader) || !columnHeader.Contains(fieldSpec.HeaderSignature))
            {
                errors.Add($"Column Header number {i+1}, Contains '{columnHeader}', expecting '{fieldSpec.HeaderSignature}'.");
            }
        }

        return errors;
    }

    public static List<string> ValidateRow(List<string> values, List<FileParserFieldSpec> fieldSpecs, int row, List<string> excludedColumns)
    {
        excludedColumns = excludedColumns ?? new List<string>();
        Guard.Against.Null(values, nameof(values));
        Guard.Against.Null(fieldSpecs, nameof(fieldSpecs));

        var errors = new List<string>();
        for (var i = 0; i < fieldSpecs.Count(); i++)
        {
            var value = values[i];
            var fieldSpec = fieldSpecs[i];

            if (!TryParse(value, fieldSpec, out object thing) && !excludedColumns.Contains(fieldSpec.FieldName))
                errors.Add($"Invalid value '{value}' for field '{fieldSpec.HeaderSignature}' in row {row}.");

            if(fieldSpec.FieldType == typeof(string) && value.Length > fieldSpec.MaxLength)
                errors.Add($"Column '{fieldSpec.HeaderSignature}' value exceeds maximum length of '{fieldSpec.MaxLength}' in row {row}.");
        }

        return errors;
    }
}
