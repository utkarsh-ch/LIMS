using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EnumerableExtensions;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;
using Telerik.DataSource.Extensions;

namespace NCLims.Business.Lims6000.Parsers
{
    public interface IDataFileParsingService
    {
        FileParser FileParser { get; }
        Task<InstrumentFileRaw> ParseAllLevels(object fileText, string fileName, int labId);
        InstrumentFileRaw ParseAllLevels(IEnumerable<FileParserField> fields);
        Task<InstrumentFileRaw> ParseAll(object fileText, string fileName, int labId);
        Task<FileParser> FetchFileParser(string instrumentName, DataFileType dataFileType, string version, int labId);
        string FindInstrumentName();
        string FindVersion();
        InstrumentFileRaw ParseInstrumentFileLevel(IEnumerable<FileParserField> fields);
        InstrumentSampleRaw ParseInstrumentSampleLevel(IEnumerable<FileParserField> fields);
        List<InstrumentSampleAnalyteRaw> ParseInstrumentAnalyteLevel(IEnumerable<FileParserField> fields);
        List<InstrumentSampleAnalyteRaw> ParseTableValues(StringReader reader, IGrouping<string, TableValueParserField> columnGroup);
        string[] MoveToStartOfTable(StringReader reader, IGrouping<string, TableValueParserField> columnGroup, int range);
        void ParseForSingleFieldValue(SingleValueParserField field, string line, object instrumentFileRaw);
        void ParseAndBindValue(FileParserField field, string value, object bindToInstance);
        string MoveTo(StringReader reader, string token, bool required = true, int range = 10000000);
        string GetSingleValueLine(string section, string fieldName, bool required = false, int range = 1000000);
        void EditSingleValue(string section, string fieldName, string newValue);
        void EditTableValue(string section, string columnName, IGrouping<string, TableValueParserField> columnGroup, string newValue);
    }

    public class DataFileParsingService : IDataFileParsingService
    {
        private readonly INCLimsContextFactory _ctxFactory;
        private string _fileText;
        private string _importedFileName;
        private char _fieldDelimiter;

        public FileParser FileParser { get; private set; }

        public DataFileParsingService(INCLimsContextFactory ctxFactory)
        {
            _ctxFactory = ctxFactory;
        }

        public virtual async Task<InstrumentFileRaw> ParseAllLevels(object fileText, string fileName, int labId)
        {
            return await ParseAll(fileText, fileName, labId);
        }

        public virtual async Task<InstrumentFileRaw> ParseAll(object fileText, string fileName, int labId)
        {
            _fileText = (string)fileText;
            var dataFileType = ToDataFileType(fileName);
            var instrumentName = FindInstrumentName();
            FileParser = await FetchFileParser(instrumentName, dataFileType, null, labId);
            if (FileParser is null || !FileParser.Fields.Any())
                throw new Exception($"Cannot find parser for Instrument {instrumentName} ");

            var ret = ParseAllLevels(FileParser.Fields);
            ret.InstrumentTypeId = FileParser.InstrumentTypeId;
            return ret;

        }

        /// <summary>
        /// Parse file data using a known instrument ID (skips reading instrument name from file)
        /// </summary>
        public virtual async Task<InstrumentFileRaw> ParseAllByInstrumentId(object fileText, string fileName, int instrumentId)
        {
            _fileText = (string)fileText;
            var dataFileType = ToDataFileType(fileName);

            // Fetch FileParser directly using instrumentId instead of reading from file
            FileParser = await FetchFileParserByInstrumentId(instrumentId, dataFileType);
            if (FileParser is null || !FileParser.Fields.Any())
                throw new Exception($"Cannot find parser for Instrument ID {instrumentId}");

            // Set the field delimiter from the FileParser configuration
            _fieldDelimiter = FileParser.Delimiter;

            // Filter out "Instrument Name" field since we already know the instrument
            // This allows FileParser configurations to work whether or not they include Instrument Name
            var fieldsToProcess = FileParser.Fields
                .Where(f => !f.FieldName.Equals("Instrument Name", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var ret = ParseAllLevels(fieldsToProcess);
            ret.InstrumentTypeId = FileParser.InstrumentTypeId;
            return ret;
        }

        /// <summary>
        /// Fetch FileParser by instrument ID instead of name
        /// </summary>
        public virtual async Task<FileParser> FetchFileParserByInstrumentId(int instrumentId, DataFileType dataFileType)
        {
            await using var ctx = _ctxFactory.Create;

            var instrument = await ctx.Instruments
                .Where(ins => ins.Id == instrumentId)
                .Select(ins => new { ins.Id, ins.InstrumentTypeId })
                .SingleOrDefaultAsync();

            if (instrument == null)
                throw new Exception($"Instrument with ID {instrumentId} not found");

            // Find active FileParser for this InstrumentType and FileType
            var parser = await ctx.FileParsers
                .Include(fp => fp.Fields.Where(f => f.Active)) // Only load active fields
                .Where(fp => fp.InstrumentTypeId == instrument.InstrumentTypeId
                          && fp.FileType == dataFileType
                          && fp.Active)
                .OrderByDescending(fp => fp.Id) // Get latest version
                .FirstOrDefaultAsync();

            if (parser == null)
                return null;

            parser.InstrumentId = instrument.Id;
            return parser;
        }

        public virtual async Task<FileParser> FetchFileParser(string instrumentName, DataFileType dataFileType, string version, int labId)
        {
            await using var ctx = _ctxFactory.Create;

            var instrumentInfo = await ctx.Instruments
                .Where(ins =>
                    ins.InstrumentType.LabId == labId
                    && ins.Name == instrumentName)
                .Select(ins => new { ins.Id, ins.InstrumentTypeId })
                .SingleOrDefaultAsync();

            if (instrumentInfo is null)
                throw new InvalidOperationException($"Instrument {instrumentName} not found");


            var parser = await ctx.FileParsers
                .Include(fp => fp.Fields)
                .Where(fp =>
                    fp.InstrumentTypeId == instrumentInfo.InstrumentTypeId
                    && (string.IsNullOrWhiteSpace(version) || fp.Version == version)
                    && fp.FileType == dataFileType)
                .SingleOrDefaultAsync();

            if (parser is null)
                throw new InvalidOperationException($"Parser for {instrumentName} not found");

            parser.InstrumentId = instrumentInfo.Id;
            return parser;
        }

        public virtual string FindInstrumentName()
        {
            const string instrumentNameKey = "Instrument Name";
            var reader = new StringReader(_fileText);
            var line = GetSingleValueLine("*", instrumentNameKey, true);
            var delimiter = line.Substring(instrumentNameKey.Length)[0];
            _fieldDelimiter = delimiter;
            var instrumentName = ExtractValue(line, instrumentNameKey);
            return instrumentName;
        }

        public virtual string FindVersion()
        {
            var reader = new StringReader(_fileText);
            var line = GetSingleValueLine("*", "Version", true);
            var version = ExtractValue(line, "Version");
            return version;
        }

        public virtual InstrumentFileRaw ParseAllLevels(IEnumerable<FileParserField> fields)
        {
            var fileLevel = ParseInstrumentFileLevel(fields);
            var sampleLevel = ParseInstrumentSampleLevel(fields);
            var analyteLevel = ParseInstrumentAnalyteLevel(fields);

            sampleLevel.InstrumentAnalyteRaws.AddRange(analyteLevel);
            fileLevel.InstrumentSampleRaws.Add(sampleLevel);
            return fileLevel;
        }

        public virtual InstrumentFileRaw ParseInstrumentFileLevel(IEnumerable<FileParserField> fields)
        {
            var fileLevelFields = fields
                .Where(f => f.DataFileLevel == DataFileLevel.File)
                .Cast<SingleValueParserField>()
                .ToList();

            var instrumentFileRaw = new InstrumentFileRaw();
            foreach (var field in fileLevelFields)
            {
                var line = GetSingleValueLine(field.SectionOrTableName, field.FieldName);
                if (line is null && field.Required)
                    throw new Exception($"Missing field '{field.FieldName}'");

                ParseForSingleFieldValue(field, line, instrumentFileRaw);
            }

            instrumentFileRaw.ImportedFileName = _importedFileName;
            instrumentFileRaw.InstrumentId = fileLevelFields[0].FileParser.InstrumentId;
            return instrumentFileRaw;
        }

        public virtual InstrumentSampleRaw ParseInstrumentSampleLevel(IEnumerable<FileParserField> fields)
        {
            var fileLevelFields = fields
                .Where(f => f.DataFileLevel == DataFileLevel.Sample)
                .Cast<SingleValueParserField>()
                .ToList();

            var instrumentSampleRaw = new InstrumentSampleRaw();
            foreach (var field in fileLevelFields)
            {
                var line = GetSingleValueLine(field.SectionOrTableName, field.FieldName);
                if (line is null && field.Required)
                    throw new Exception($"Missing field '{field.FieldName}'");

                ParseForSingleFieldValue(field, line, instrumentSampleRaw);
            }

            return instrumentSampleRaw;
        }

        public virtual List<InstrumentSampleAnalyteRaw> ParseInstrumentAnalyteLevel(IEnumerable<FileParserField> fields)
        {
            var columnsGroup = fields
                .OfType<TableValueParserField>()
                .Where(f => f.DataFileLevel == DataFileLevel.Analyte)
                .GroupBy(f => f.SectionOrTableName)
                .ToList();

            var analytes = new List<InstrumentSampleAnalyteRaw>();

            foreach (var columnGroup in columnsGroup)
            {
                var reader = new StringReader(_fileText);
                var tableIsRequired = columnGroup.Any(cg => cg.Required);
                var tableHeader = MoveTo(reader, columnGroup.Key, tableIsRequired);
                if (tableHeader is null) continue;
                var columnHeaderLine = MoveToStartOfTable(reader, columnGroup, 3);
                IndexColumnsInTable(columnHeaderLine, columnGroup);

                var instrumentAnalyteRaws = ParseTableValues(reader, columnGroup);
                analytes.AddRange(instrumentAnalyteRaws);
            }

            return analytes;
        }

        public virtual List<InstrumentSampleAnalyteRaw> ParseTableValues(StringReader reader, IGrouping<string, TableValueParserField> columnGroup)
        {
            var analytes = new List<InstrumentSampleAnalyteRaw>();
            while (true)
            {
                var valuesLine = reader.ReadLine();
                if (valuesLine == null) return analytes;
                var valueTerms = valuesLine.Split(new[] { _fieldDelimiter });
                if (!valueTerms.Any()
                    || string.IsNullOrWhiteSpace(valueTerms[0])
                    || valueTerms[0].StartsWith("["))
                    return analytes;
                var analyte = new InstrumentSampleAnalyteRaw();

                foreach (var column in columnGroup)
                {
                    var value = valueTerms[column.ColumnIndex];
                    ParseAndBindValue(column, value, analyte);
                }
                analytes.Add(analyte);
            }
        }

        protected virtual void IndexColumnsInTable(string[] columnNames, IGrouping<string, TableValueParserField> columnsGroup)
        {
            if (columnsGroup.Count() > columnNames.Length)
                throw new Exception($"Cannot find all columns in the header for table {columnsGroup.Key}");

            columnsGroup.ForEach(cg => cg.ColumnIndex = columnNames.IndexOf(cg.FieldName));
        }

        public virtual string[] MoveToStartOfTable(StringReader reader, IGrouping<string, TableValueParserField> columnGroup, int range)
        {
            var fields = columnGroup.Select(g => g.FieldName).ToList();

            while (range-- > 0)
            {
                var line = reader.ReadLine();
                if (line is null) break;
                var terms = line.Split(new[] { _fieldDelimiter });
                if (terms.Length < columnGroup.Count()) continue;
                var intersected = fields.Intersect(terms);
                if (intersected.Count() == fields.Count()) return terms;
            }

            throw new Exception($"Cannot find column header row for {columnGroup.Key}");
        }


        public virtual void ParseForSingleFieldValue(SingleValueParserField field, string line, object instrumentFileRaw)
        {
            var value = ExtractValue(line, field.FieldName, field.Required);
            ParseAndBindValue(field, value, instrumentFileRaw);
        }

        protected virtual string? ExtractValue(string line, string fieldName, bool required = false)
        {
            var terms = line.Split(
                new[] { _fieldDelimiter },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            //Debug.WriteLine($"ExtractValue for {fieldName} from {line}");
            return terms.Length switch
            {
                < 2 when required => throw new Exception($"Missing value for required field {fieldName}"),
                > 2 => throw new Exception($"Too many terms in field {fieldName}"),
                _ => (terms.Length < 2) ? null : terms[1]
            };
        }

        public virtual void ParseAndBindValue(FileParserField field, string value, object bindToInstance)
        {

            var bindingProperty = bindToInstance.GetType().GetProperty(field.BindingProperty);
            if (bindingProperty is null)
                throw new Exception($"Property {field.BindingProperty} not found.");
            var type = bindingProperty.PropertyType;
            var isNullable = Nullable.GetUnderlyingType(type) != null;

            if (field.NotApplicableSignal is not null && value == field.NotApplicableSignal)
            {
                if (isNullable)
                    bindingProperty.SetValue(bindToInstance, null);
                else
                    throw new Exception($"Binding Property is not nullable for field {field.FieldName}");
                return;
            }

            if (value is null && !isNullable)
                throw new Exception($"Binding Property is not nullable for field {field.FieldName}");

            if (value is null)
                bindingProperty.SetValue(bindToInstance, null);

            else if (type == typeof(string))
                bindingProperty.SetValue(bindToInstance, value);
            else if (type == typeof(DateTime) || type == typeof(DateTime?))
            {
                DateTime parsedValue;
                // Try parsing with InvariantCulture first, then current culture
                if (!DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out parsedValue) &&
                    !DateTime.TryParse(value, out parsedValue))
                {
                    if (!field.UseDefaultIfNoParse)
                        throw new Exception($"Cannot parse '{value}' as DateTime for field {field.FieldName}");
                    parsedValue = DateTime.Parse(field.DefaultValue);
                }

                bindingProperty.SetValue(bindToInstance, parsedValue);
            }
            else if (type == typeof(int) || type == typeof(int?))
            {
                if (!int.TryParse(value, out var parsedValue))
                {
                    if (!field.UseDefaultIfNoParse)
                        throw new Exception($"Cannot parse {value} for field {field.FieldName}");
                    parsedValue = int.Parse(field.DefaultValue);
                }

                bindingProperty.SetValue(bindToInstance, parsedValue);
            }
            else if (type == typeof(double) || type == typeof(double?))
            {
                if (!double.TryParse(value, out var parsedValue))
                {
                    if (!field.UseDefaultIfNoParse)
                        throw new Exception($"Cannot parse {value} for field {field.FieldName}");
                    parsedValue = double.Parse(field.DefaultValue);
                }

                bindingProperty.SetValue(bindToInstance, parsedValue);
            }
        }

        public virtual string MoveTo(StringReader reader, string token, bool required = true, int range = 10000000)
        {
            while (range-- > 0)
            {
                var line = reader.ReadLine();
                //Debug.WriteLine(line);
                if (line is null) break;
                if (token == "[Group Table]" && !line.Contains("77789"))
                {
                    var x = 5;
                    if (line.StartsWith("[Group Table]"))
                    {
                        var y = 5;
                    }
                }
                if (line.StartsWith(token))
                    return line;
            }

            if (required)
                throw new Exception($"Cannot find {token}");
            return null;
        }

        public virtual string GetSingleValueLine(string section, string fieldName, bool required = false, int range = 1000000)
        {
            var reader = new StringReader(_fileText);
            if (section != "*") MoveTo(reader, section, required: true);
            var line = MoveTo(reader, fieldName, required, range);
            return line;
        }

        public virtual void EditSingleValue(string section, string fieldName, string newValue)
        {
            var reader = new StringReader(_fileText);
            if (section != "*") MoveTo(reader, section, required: true);
            var oldline = MoveTo(reader, fieldName, true, 10000);
            var oldValue = ExtractValue(oldline, fieldName);
            var newline = oldline.Replace(oldValue, newValue);
            _fileText.Replace(oldline, newline);
        }

        public virtual void EditTableValue(string section, string columnName, IGrouping<string, TableValueParserField> columnGroup, string newValue)

        {

        }

        protected DataFileType ToDataFileType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return extension switch
            {
                ".txt" => DataFileType.Txt,
                ".text" => DataFileType.Txt,
                ".csv" => DataFileType.Csv,
                ".xlsm" => DataFileType.Xlsm,
                ".xlsx" => DataFileType.Xlsx,
                _ => throw new Exception($"Unknown extension {fileName}")
            };
        }
    }

}