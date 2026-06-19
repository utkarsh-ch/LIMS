# FileParser Configuration Guide for Raw Data Import

## Overview

The Import Raw Data functionality uses the **FileParser** system to parse instrument output files. Each instrument type needs a FileParser configuration that defines:

- File format (CSV, TXT, XLSX, etc.)
- Field delimiter (tab, comma, space)
- Sample multiplicity (single or multi-sample files)
- Field mappings for timestamps, sample info, and analyte values

## Database Tables

### FileParser
Defines the overall parser configuration for an instrument type.

```sql
- Id (primary key)
- Version (e.g., "1.0", "2.0")
- FileType (Txt, Csv, Xlsx, Xlsm)
- FieldDelimiter (Tab, Space, Comma)
- SampleMultiplicity (SingleSample, MultiSample)
- InstrumentTypeId (foreign key to InstrumentType)
- Active (bool)
```

### FileParserField
Defines individual fields to extract from the data file.

```sql
- Id (primary key)
- FileParserId (foreign key to FileParser)
- FieldName (name in the file, e.g., "Sample Name")
- BindingProperty (property name in code, e.g., "SampleName")
- DataFileLevel (File, Sample, or Analyte)
- SectionOrTableName (section header or table name)
- Required (bool)
- FieldType (SingleValue or TableValue)
- NotApplicableSignal (value meaning N/A, e.g., "N/A", "---")
- UseDefaultIfNoParse (bool)
- DefaultValue (fallback value if parsing fails)
```

## Example: Agilent GC-MS Terpenes Parser

### Sample Data File Structure (Agilent_Terpenes.txt)

```
[Header]
Instrument Name	Agilent 7890B GC
Software Version	OpenLab CDS 2.5
Analysis Date	01/14/2025 08:30:15
Completion Date	01/14/2025 12:45:22

[Sample Information]
Sample Name	TER_PR20251006_01-01
Sample Type	Unknown
Acquired On	01/14/2025 08:35:00
Analyzed By	Adam Scavone

[Results Table]
Analyte Name	RT	Area	Concentration	Units
α-Pinene	5.23	125678	0.52	%
β-Pinene	5.89	98543	0.31	%
β-Myrcene	6.12	278912	0.87	%
Limonene	7.45	398234	1.24	%
```

### SQL Script to Create Parser

```sql
-- Step 1: Create the FileParser
DECLARE @InstrumentTypeId INT = (SELECT Id FROM InstrumentType WHERE Name = 'GC-MS Agilent 7890B' AND Active = 1);
DECLARE @FileParserId INT;

INSERT INTO FileParser (Version, FileType, FieldDelimiter, SampleMultiplicity, InstrumentTypeId, Active, Name)
VALUES ('1.0', 'Txt', 'Tab', 'SingleSample', @InstrumentTypeId, 1, 'Agilent GC-MS Terpenes Parser v1.0');

SET @FileParserId = SCOPE_IDENTITY();

-- Step 2: Add File-Level Fields (timestamps, instrument info)
INSERT INTO FileParserField (FileParserId, FieldName, BindingProperty, DataFileLevel, SectionOrTableName, Required, FieldType)
VALUES
    (@FileParserId, 'Analysis Date', 'InstrumentFileGeneratedOn', 'File', '[Header]', 1, 'SingleValue'),
    (@FileParserId, 'Modified Date', 'InstrumentFileModifiedOn', 'File', '[Header]', 0, 'SingleValue'),
    (@FileParserId, 'Instrument Name', 'InstrumentName', 'File', '*', 1, 'SingleValue'),
    (@FileParserId, 'Software Version', 'ApplicationVersion', 'File', '[Header]', 0, 'SingleValue'),
    (@FileParserId, 'Application', 'ApplicationName', 'File', '[Header]', 0, 'SingleValue');

-- Step 3: Add Sample-Level Fields
INSERT INTO FileParserField (FileParserId, FieldName, BindingProperty, DataFileLevel, SectionOrTableName, Required, FieldType)
VALUES
    (@FileParserId, 'Sample Name', 'RawSampleName', 'Sample', '[Sample Information]', 1, 'SingleValue'),
    (@FileParserId, 'Acquired On', 'AcquiredOn', 'Sample', '[Sample Information]', 0, 'SingleValue'),
    (@FileParserId, 'Rack', 'Rack', 'Sample', '[Sample Information]', 0, 'SingleValue'),
    (@FileParserId, 'Vial', 'Vial', 'Sample', '[Sample Information]', 0, 'SingleValue');

-- Step 4: Add Analyte-Level Fields (Results Table columns)
INSERT INTO FileParserField (FileParserId, FieldName, BindingProperty, DataFileLevel, SectionOrTableName, Required, FieldType)
VALUES
    (@FileParserId, 'Analyte Name', 'InstrumentAnalyteName', 'Analyte', '[Results Table]', 1, 'TableValue'),
    (@FileParserId, 'RT', 'RetentionTime', 'Analyte', '[Results Table]', 0, 'TableValue'),
    (@FileParserId, 'Area', 'PeakArea', 'Analyte', '[Results Table]', 0, 'TableValue'),
    (@FileParserId, 'Result', 'MeasuredResult', 'Analyte', '[Results Table]', 1, 'TableValue'),
    (@FileParserId, 'Height', 'PeakHeight', 'Analyte', '[Results Table]', 0, 'TableValue');
```

## Creating a FileParser for Your Instrument

### Step 1: Analyze Your Instrument's Data File

1. Export a sample data file from your instrument
2. Identify:
   - File extension (.txt, .csv, etc.)
   - Field delimiter (tab, comma, space)
   - Section headers (e.g., `[Header]`, `[Results]`)
   - Field names and their corresponding values
   - Table structure for analyte results

### Step 2: Map to LIMS Data Model

Identify which fields map to:

**File Level** (InstrumentFileRaw properties):
- `InstrumentFileGeneratedOn` - Analysis start timestamp
- `InstrumentFileModifiedOn` - File modification timestamp
- `InstrumentName` - Instrument name
- `ApplicationVersion` - Instrument software version
- `ApplicationName` - Application name
- `AnalystName` - Analyst name

**Sample Level** (InstrumentSampleRaw properties):
- `RawSampleName` - Sample identifier
- `AcquiredOn` - Sample acquisition time (string, will be parsed to DateTime)
- `Rack` - Rack position
- `Vial` - Vial position
- `DetectorName` - Detector name
- `SampleWeightG` - Sample weight in grams
- `VolumeL` - Volume in liters
- `Dilution` - Dilution factor

**Analyte Level** (InstrumentSampleAnalyteRaw properties):
- `InstrumentAnalyteName` - Analyte/compound name
- `MeasuredResult` - Measured result (string, will be parsed to double)
- `PeakArea` - Chromatography peak area (string)
- `RetentionTime` - Retention time (string)
- `PeakHeight` - Peak height (string)
- `Mass` - Mass (string)

### Step 3: Create FileParser Records

Use the SQL template above, adjusting:
- Section names to match your file format
- Field names to match your file's field labels
- BindingProperty values to match the LIMS data model

### Step 4: Test the Parser

1. Navigate to Terpenes Analysis Dashboard
2. Click "Import Raw Data"
3. Select your new parser from the dropdown
4. Upload a sample file
5. Verify the data is parsed correctly

## Common Parser Patterns

### CSV Format (Comma-Delimited)

```sql
INSERT INTO FileParser (Version, FileType, FieldDelimiter, ...)
VALUES ('1.0', 'Csv', 'Comma', ...);
```

### Multi-Sample Files

For files containing multiple samples:

```sql
INSERT INTO FileParser (Version, FileType, FieldDelimiter, SampleMultiplicity, ...)
VALUES ('1.0', 'Txt', 'Tab', 'MultiSample', ...);
```

### Handling "N/A" Values

If your instrument uses a special value for "not applicable":

```sql
INSERT INTO FileParserField (FileParserId, FieldName, BindingProperty, NotApplicableSignal, ...)
VALUES (@FileParserId, 'Concentration', 'Concentration', 'N/A', ...);
```

### Default Values for Failed Parsing

To use a default value when parsing fails:

```sql
INSERT INTO FileParserField (
    FileParserId, FieldName, BindingProperty,
    UseDefaultIfNoParse, DefaultValue, ...
)
VALUES (
    @FileParserId, 'Analysis Date', 'AcquiredOn',
    1, '2000-01-01', ...
);
```

## QC Sample Naming Conventions

The Import Raw Data service identifies QC samples by the `RawSampleName` field:

- **SSC** (System Suitability Check): Sample names containing "SSC"
- **ICV** (Independent Calibration Verification): Sample names containing "ICV"
- **IS** (Internal Standards): Sample names containing "IS" or "INTERNAL"

Example QC sample names in your data files:
- `SSC-1`, `SSC-2`
- `ICV-Terpenes-01`
- `IS-D-Limonene`, `INTERNAL-STD-1`

**Important:** Make sure your FileParser extracts the sample name into the `RawSampleName` binding property for QC detection to work correctly.

## Troubleshooting

### "Cannot find parser for Instrument X"

- Verify the `InstrumentType` has an active `FileParser`
- Check that `FileParser.InstrumentTypeId` matches your instrument's type

### "Missing field 'FieldName'"

- Field is marked as Required but not found in the file
- Check that `SectionOrTableName` matches exactly (case-sensitive)
- Verify field name spelling matches the file

### "Cannot parse X for field Y"

- Value in file doesn't match expected data type
- Use `UseDefaultIfNoParse = 1` and provide `DefaultValue`
- Or change field to nullable by setting `Required = 0`

### Timestamps not updating in Overview

- Ensure SopFields named "AnalysisStart" and "AnalysisEnd" exist in the AnalyticalBatchSop
- Check that the FileParser extracts `AcquiredOn` and `CompletedOn` correctly

## Next Steps

1. **Create your FileParser configuration** using the SQL script template
2. **Test with a sample file** to verify parsing works correctly
3. **Create additional parsers** for different instrument types or file versions
4. **Document your parser** for future reference and troubleshooting

For questions or issues, refer to the DataFileParsingService implementation in:
`NCLims.Business/Lims6000/Parsers/DataFileParsingService.cs`
