using System;
using Telerik.Windows.Documents.Spreadsheet.Model;
using Telerik.Windows.Documents.Spreadsheet.Utilities;

namespace NCLims.Business.Lims6000;

public class CellLocation
{
    public CellIndex StartCellIndex { get; set; }
    public string SheetName { get; set; }

    protected const char _bang = '!';
    protected const char _colon = ':';

    public static CellLocation Create(string refersTo)
    {
        ValidateRefersTo(refersTo);
        var containsColon = refersTo.Contains(_colon);
        return containsColon
            ? new CellRangeLocation(refersTo)
            : new CellLocation(refersTo);
    }
    /// <summary>
    /// Parses a RefersTo spreadsheet name.
    /// </summary>
    /// <param name="refersTo">Expects the form =sheet!A1 or =sheet!A1:B2</param>
    public CellLocation( string refersTo)
    {
        ParseStartCellAndSheetName(refersTo);
    }

    protected CellLocation()
    {

    }

    public void ParseStartCellAndSheetName(string refersTo)
    {
        var invalid = ValidateRefersTo(refersTo);
        if (invalid != null) throw new ArgumentException(invalid);

        if (refersTo.Contains(_colon))
            throw new ArgumentOutOfRangeException($"refersTo {refersTo} should not have a colon.");

        var refTo = refersTo
            .Replace("=", string.Empty)
            .Replace("\"", string.Empty);
        var fields = refTo.Split(_bang, StringSplitOptions.RemoveEmptyEntries);


        SheetName = fields[0];
        var startReference = fields[1];

        NameConverter.ConvertCellNameToIndex(
            startReference, out var isRowAbsolute, out var row,
            out var isColumnAbsolute, out var column);

        StartCellIndex = new CellIndex(row, column);
    }

    public static string ValidateRefersTo(string refersTo)
    {
        if (refersTo == null) throw new ArgumentNullException(nameof(refersTo));
        if (!refersTo.Contains("=")) return $"Missing '=' in refersTo: '{refersTo}'";
        if (!refersTo.Contains("!")) return $"Missing '!' in refersTo: '{refersTo}'";

        var refTo = refersTo
            .Replace("=", string.Empty)
            .Replace(@"\", string.Empty);
        var fields = refTo.Split(_bang, StringSplitOptions.RemoveEmptyEntries);
        if (fields.Length != 2) return $"No sheet name in '{refersTo}'";

        var range = fields[1];
        var rangeFields = range.Split(_colon, StringSplitOptions.RemoveEmptyEntries);
        if (rangeFields.Length > 2)
            return $"Malformed reference string '{refersTo}'";
        return null;
    }
}

public class CellRangeLocation : CellLocation
{
    public CellIndex EndCellIndex { get; set; }

    public CellRangeLocation(string refersTo)
    {
        ValidateRefersTo(refersTo);
        var rangeFields = refersTo.Split(_colon, StringSplitOptions.RemoveEmptyEntries);
        var endReference = rangeFields.Length == 2 ? rangeFields[1] : null;

        if (endReference is null)
            throw new ArgumentOutOfRangeException($"RefersTo {refersTo} is not a valid range.");

        NameConverter.ConvertCellNameToIndex(
            endReference,
            out var isRowAbsolute1,
            out var row1,
            out var isColumnAbsolute1,
            out var column1);

        EndCellIndex = new CellIndex(row1, column1);

        ParseStartCellAndSheetName(rangeFields[0]);
    }

    public int Rows => EndCellIndex.RowIndex - StartCellIndex.RowIndex + 1;
    public int Columns => EndCellIndex.ColumnIndex - StartCellIndex.ColumnIndex + 1;
    public int FirstColumnIndex => StartCellIndex.ColumnIndex;
    public int LastColumnIndex => EndCellIndex.ColumnIndex;
    public int FirstRowIndex => StartCellIndex.RowIndex;
    public int LastRowIndex => EndCellIndex.RowIndex;

}