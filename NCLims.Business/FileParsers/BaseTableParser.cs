using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NCLims.Data.Utilities;
using NCLims.Models;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;

namespace NCLims.Business.FileParsers;

public abstract class BaseTableParser
{
    public List<string> Errors { get; protected set; } = new List<string>();
    public List<FileParserFieldSpec> FieldSpecs { get; set; }
    public List<Dictionary<string, object>> Values { get; protected set; } = new List<Dictionary<string, object>>();

    protected bool AsBool(string value)
    {
        if (value is null) return false;

        value = value.ToLower();
        if (value == "yes" || value == "true" || value == "1") return true;

        return false;
    }

    protected bool? AsNullableBool(string value)
    {
        if (value is null) return null;

        value = value.ToLower();
        if (value == "null") return null;
        if (value == "yes" || value == "true" || value == "1") return true;

        return false;
    }

    protected void DoubleWithinRange(string key, double minimumValue, double maximumValue)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as double?;
            if (value is null)
                Errors.Add($"{columnHeader} in row {row + 2} is not a number");
            else if (value < minimumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is less than {minimumValue}");
            else if (value > maximumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is greater than {maximumValue}");
        }
    }

    protected void Contains(string key, string subString)
    {
        var values = new List<string>();
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (!values.Any()) continue;
            if (!value.Contains(subString))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} does not contain the string '{subString}' ");
        }
    }

    protected void DoesNotContain(string key, string subString)
    {
        var values = new List<string>();
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (!values.Any()) continue;
            if (value.Contains(subString))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} contains the string '{subString}' ");
        }
    }

    protected void EarlierThan(string key, DateTime when)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        DateTime? parsedDate = DateTime.MinValue;
        for (var row = 0; row < Values.Count; row++)
        {
            parsedDate = Values[row][key] as DateTime?;
            if (parsedDate is null)
                Errors.Add($"Invalid {columnHeader} in row {row + 2}");
            else if (parsedDate >= when)
                Errors.Add($"{columnHeader}: {parsedDate:d} is not earlier than {when:d}");
        }
    }

    protected void LaterThan(string key, DateTime when)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        DateTime? parsedDate = DateTime.MinValue;
        for (var row = 0; row < Values.Count; row++)
        {
            parsedDate = Values[row][key] as DateTime?;
            if (parsedDate is null)
                Errors.Add($"Invalid {columnHeader} in row {row + 2}");
            else if (parsedDate <= when)
                Errors.Add($"{columnHeader}: {parsedDate:d} is not later than {when:d}");
        }
    }

    protected void HasValidSelectorValues(string key, SelectorVm selector)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        var columnValueIsRequired = FieldSpecs.Single(fs => fs.FieldName == key).Required;

        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;

            if (string.IsNullOrWhiteSpace(value) && !columnValueIsRequired) continue;

            if (selector.Value(value) == null && columnValueIsRequired)
                if (string.IsNullOrEmpty(value))
                    Errors.Add($"'{columnHeader}' value is required in row {row + 2}");
                else
                    Errors.Add($"{columnHeader} '{value}' is invalid in row {row + 2}");
            else
            {
                if (selector.Value(value) == null)
                    Errors.Add($"'{value}' is not a valid '{columnHeader}' in row {row + 2}");
            }
        }
    }

    protected void HasAllSameValues(string key)
    {
        string firstValue = null;
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key].ToString();
            if (firstValue is null)
            {
                firstValue = value;
                continue;
            }
            if (value != firstValue)
                Errors.Add($"{columnHeader}: {value} in row {row + 2} is not the same as the first {columnHeader}: {firstValue} ");
        }
    }

    protected void HasMinimumLength(string key, int minimumLength)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (string.IsNullOrWhiteSpace(value))
                Errors.Add($"{columnHeader} in row {row + 2} is null or blank");
            else if (value.Length < minimumLength)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} has less than {minimumLength} characters");
        }
    }

    protected void HasMaximumLength(string key, int maximumLength)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (string.IsNullOrWhiteSpace(value))
                Errors.Add($"{columnHeader} in row {row + 2} is null or blank");
            else if (value.Length > maximumLength)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} has more than {maximumLength} characters");
        }
    }

    protected void HasStringLength(string key, int length)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (value.Length != length)
                Errors.Add($"{columnHeader}: {value} is not {length} characters in row {row + 2}");
        }
    }

    protected void HasUniqueValues(string key)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        var values = new List<string>();
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var x = rowValues[key];
            var value = Convert.ToString(rowValues[key]);
            if (!string.IsNullOrEmpty(value) && values.Contains(value))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} is not unique");
            values.Add(value);
        }
    }

    protected void HasValidTests(string key, SelectorVm compositePanelSelector, SelectorVm panelSelector, bool allowNull)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var value = Values[row][key] as string;

            if (string.IsNullOrWhiteSpace(value) && allowNull) continue;
            var tests = value.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (tests.Length == 0)
                Errors.Add($"Invalid {columnHeader} in row {row + 2}");

            tests = tests.Select(t => t.Trim()).ToArray();

            foreach (var test in tests)
            {
                var isComposite = compositePanelSelector.Selectors.ContainsKey(test);
                var isSingle = panelSelector.Selectors.ContainsKey(test);
                if (!isComposite && !isSingle)
                    Errors.Add($"Invalid test '{value}' in {columnHeader} in row {row + 2}");
            }

            var compositePanels = tests.Where(t => compositePanelSelector.Selectors.ContainsKey(t)).ToList();
            if (compositePanels.Count > 1)
            {
                Errors.Add($"Multiple Composite Panels in {columnHeader}, row {row + 2}");
            }
        }
    }

    protected void HasProperValuesInAssayList(string key, List<Assay> assayList, SelectorVm compositeAssaySelector, SelectorVm assaySelector)
    {
        HasProperValuesInAssayList(key, assayList, compositeAssaySelector, assaySelector, null);
    }

    protected void HasProperValuesInAssayList(string key, List<Assay> assayList, SelectorVm compositeAssaySelector, SelectorVm assaySelector, IEnumerable<string> bundleSlugs)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        var bundleSlugSet = bundleSlugs?.Select(s => s.ToUpper()).ToHashSet() ?? new HashSet<string>();

        for (var row = 0; row < Values.Count; row++)
        {
            var value = Values[row][key] as string;

            if (string.IsNullOrWhiteSpace(value)) continue;
            var testItems = value.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (testItems.Length == 0)
                Errors.Add($"Invalid {columnHeader} in row {row + 2}");

            testItems = testItems.Select(t => t.Trim()).ToArray();

            foreach (var item in testItems)
            {
                // Check if it's a bundle slug first
                if (bundleSlugSet.Contains(item.ToUpper()))
                    continue;

                var assay = assayList.FirstOrDefault(a => a.Slug == item.ToUpper());
                if (assay is null)
                {
                    Errors.Add($"Invalid test slug '{item}' in {columnHeader} in row {row + 2}");
                    continue;
                }

                var isComposite = compositeAssaySelector.Selectors.ContainsKey(assay.Name);
                var isSingle = assaySelector.Selectors.ContainsKey(assay.Name);
                if (!isComposite && !isSingle)
                    Errors.Add($"Invalid test '{value}' in {columnHeader} in row {row + 2}");
            }

            var assayNames = assayList.Where(a => testItems.Contains(a.Slug)).Select(a => a.Name);
            var compositeAssays = assayNames.Where(cs => compositeAssaySelector.Selectors.ContainsKey(cs)).ToList();
            if (compositeAssays.Count > 1)
            {
                Errors.Add($"Multiple Composite Assays in {columnHeader}, row {row + 2}");
            }
        }
    }

    protected void HasYesNoOrBlank(string key)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (!(string.IsNullOrWhiteSpace(value) || value.ToLower() == "no" || value.ToLower() == "yes"))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} must be Yes, No or <empty> ");
        }
    }

    protected void IntegerWithinRange(string key, int minimumValue, int maximumValue)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as int?;
            if (value is null)
                Errors.Add($"{columnHeader} in row {row + 2} is not an integer");
            else if (value < minimumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is less than {minimumValue}");
            else if (value > maximumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is greater than {maximumValue}");
        }
    }

    protected void IntegerWithinRange(string key, long minimumValue, long maximumValue)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as long?;
            if (value is null)
                Errors.Add($"{columnHeader} in row {row + 2} is not an integer");
            else if (value < minimumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is less than {minimumValue}");
            else if (value > maximumValue)
                Errors.Add($"{columnHeader}: {value}  in row {row + 2} is greater than {maximumValue}");
        }
    }

    protected void MatchesRegex(string key, string regexExpression, string errorMessage = "is not valid")
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (!string.IsNullOrEmpty(value) && !Regex.IsMatch(value, regexExpression))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} {errorMessage}.");
        }
    }

    protected void StartsWith(string key, string subString)
    {
        var columnHeader = FieldSpecs.Single(fs => fs.FieldName == key).HeaderSignature;
        for (var row = 0; row < Values.Count; row++)
        {
            var rowValues = Values[row];
            var value = rowValues[key] as string;
            if (value != null && !value.StartsWith(subString))
                Errors.Add($"{columnHeader}: {value} in row {row + 2} does not start with '{subString}' ");
        }
    }
}
