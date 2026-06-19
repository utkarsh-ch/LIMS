using System;
using System.Linq;
using System.Text;
using NCLims.Models.Lims6000.Analytical;
using static System.Char;
using static System.String;

namespace NCLims.Models.Lims6000;

public interface ISampleSpecification
{
    string FullSampleName { get; }
    string LabSampleNr { get;  }
    string PrepBatchNr { get; }
    string AnalyticalBatchNr { get;  }
    string ControlType { get;  }
    int ControlTypeIndex { get;  }
    int ReplicateIndex { get;  }
    bool IsImage { get;  }
}

/// <summary>
/// Sample Name format: Type 1: {ManifestSampleNr}{ReplicateLetter*}
///                  or Type 2: {ManifestSampleNr}{ReplicateLetter*}-{ControlType}{ControlIndexNumber*}
///                  or Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
///                  or Type 4: {AnalyticalBatchNr}-{ControlType}{ControlTypeIndex*}
///
///                  (* = optional)
///
/// Special Format: Type 5: {ManifestSampleNr}_{IMG}
///
/// where,  ManifestSampleNr is the existing sample number scheme such as 876543
///         PrepBatchNr is the existing prepbatch number scheme such as PR456788
///         AnalyticalBatchNr is the existing scheme such as AN45678
///
///         ReplicateLetter denotes a the replicate index, starting with "a" for the first replicate.  If missing, "a" is assumed.
///         ControlType is the type of control sample, such as LCB, LCS, etc.
///         ControlIndex is an index for each Nth repeat of a particular control type.  If missing, 1 is assumed.
/// 
/// </summary>
public class SampleSpecification : ISampleSpecification
{
    private const string PrepBatchSignal = "PR";
    private const string AnalyticalBatchSignal = "AN";
    private const char ControlTypeDelimiter = '-';
    private const char ImageDelimiter = '_';

    public SampleSpecification(string fullSampleName)
    {
        FullSampleName = fullSampleName;
        SetFullSampleName(fullSampleName);
    }

    public SampleSpecification(string baseNr, int repNumber) 
        : this(baseNr, repNumber, null, null)
    {
    }

    public SampleSpecification(string baseNr, ControlSampleType? controlSampleType, int controlIndex)
        : this(baseNr, null, controlSampleType, controlIndex)
    {
    }

    public SampleSpecification(string baseNr, int? repNumber = null, ControlSampleType? controlSampleType = null, int? controlIndex = null)
    {
        ArgumentNullException.ThrowIfNull(baseNr); 
        if (repNumber is not null and < 1)
            throw new ArgumentOutOfRangeException(nameof(repNumber), repNumber, "Cannot be less than 1.");

 
        if (baseNr.StartsWith(PrepBatchSignal))
        {
            if (repNumber is not null)
                throw new InvalidOperationException("repNumber must be null.");

            PrepBatchNr = baseNr;
            ControlSampleType = controlSampleType;
        }
        else if (baseNr.StartsWith(AnalyticalBatchSignal))
        {
            if (repNumber is not null)
                throw new InvalidOperationException("repNumber must be null.");

            AnalyticalBatchNr = baseNr;
            ControlSampleType = controlSampleType;
        }
        else
        {
            LabSampleNr = baseNr;
            ControlSampleType = controlSampleType;
        }

        ReplicateIndex = repNumber ?? 1;
        ControlTypeIndex = controlIndex ?? 1;

        IsImage = false;
        ComposeSampleName();
        ValidateClass();
    }

    public ControlSampleType? FindControlSampleType(string controlType)
    {
        if (controlType is null) return null;
        return Enum.Parse<ControlSampleType>(controlType);
    }

    public string FullSampleName { get; protected set; }
    public string LabSampleNr { get; protected set; }
    public string PrepBatchNr { get; protected set; }
    public string AnalyticalBatchNr { get; protected set; }
    public ControlSampleType? ControlSampleType { get; protected set; }
    public string ControlType => ControlSampleType?.ToString();
    public int ControlTypeIndex { get; protected set; } = 1;
    public int ReplicateIndex { get; protected set; } = 1;
    public bool IsImage { get; protected set; }
        
    #region Parse Raw SampleName
    private void SetFullSampleName(string fullSampleName)
    {
        ArgumentNullException.ThrowIfNull(fullSampleName);

        FullSampleName = fullSampleName;
        fullSampleName = fullSampleName.Trim().ToUpper();

        if (FullSampleName.Contains("IMG", StringComparison.InvariantCultureIgnoreCase))
            ParseType5(fullSampleName);

        else if (fullSampleName.ToUpper().StartsWith(AnalyticalBatchSignal))
            ParseType4(fullSampleName);

        else if (fullSampleName.StartsWith(PrepBatchSignal))
            ParseType3(fullSampleName);

        else if (fullSampleName.Contains(ControlTypeDelimiter))
            ParseType2(fullSampleName);

        else ParseType1(fullSampleName);

        ValidateClass();
    }

    private void ParseType5(string rawSampleName)
    {
        if (!rawSampleName.Contains(ImageDelimiter))
            throw new ArgumentException($"Malformed image Sample Name: {rawSampleName}");

        var terms = rawSampleName.Split(ImageDelimiter, StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length != 2)
            throw new ArgumentException($"Malformed image Sample Name: {rawSampleName}");

        ParseLabSampleNr(terms[0]);
    }

    // {ManifestSampleNr}{ReplicateLetter*}
    private void ParseType1(string sampleName)
    {
        if (IsLetter(sampleName.Last()))
        {
            ParseReplicateLetter(sampleName.Last());
            sampleName = sampleName[..^1];
        }

        ParseLabSampleNr(sampleName);
        IsImage = true;
    }

    // {ManifestSampleNr}{ReplicateLetter}-{ControlType}
    private void ParseType2(string sampleName)
    {
        var terms = sampleName.Split(ControlTypeDelimiter).ToList();
        if (terms.Count != 2) throw new ArgumentException($"Malformed sample name {sampleName}", sampleName);
        ParseType1(terms[0]);
        ParseControlType(terms[1]);
    }

    // {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    private void ParseType3(string sampleName)
    {
        var terms = sampleName.Split(ControlTypeDelimiter, StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length != 2)
            throw new ArgumentException($"Invalid PrepBatch Control Sample Name {sampleName}", nameof(sampleName));

        ValidateLabBatchNr(terms[0]);

        PrepBatchNr = terms[0];
        ParseControlType(terms[1]);
    }

    // {AnalyticalBatchNr}-{ControlType}{ControlTypeIndex*}
    private void ParseType4(string sampleName)
    {
        var terms = sampleName.Split(ControlTypeDelimiter, StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length != 2)
            throw new ArgumentException($"Invalid Analytical Control Sample Name {sampleName}", nameof(sampleName));

        ValidateLabBatchNr(terms[0]);

        ParseControlType(terms[1]);

        AnalyticalBatchNr = terms[0];
    }

    private void ParseLabSampleNr(string labSampleNr)
    {
        if (labSampleNr.Length < 5)
            throw new ArgumentException($"Malformed SampleName {labSampleNr}", nameof(labSampleNr));
        if (!labSampleNr.All(IsDigit))
            throw new ArgumentException($"Malformed SampleName {labSampleNr}", nameof(labSampleNr));
        LabSampleNr = labSampleNr;
    }

    private void ParseReplicateLetter(char replicateLetter)
    {
        ReplicateIndex = replicateLetter.ToString().ToLower()[0] - 'a' + 1;
    }

    private void ParseControlType(string controlType)
    {
        var reversedControlTerm = controlType.Reverse();
        var index = reversedControlTerm.TakeWhile(IsDigit)
            .Aggregate(Empty, (current, ch) => current + ch);

        if (index.Length > 0)
        {
            ControlTypeIndex = int.Parse(index);
            controlType = controlType.Replace(index, "");
        }

        ControlSampleType = FindControlSampleType(controlType);
    }

    private void ValidateLabBatchNr(string labBatchNr)
    {
        var batchDigits = labBatchNr
            .Replace(AnalyticalBatchSignal, "")
            .Replace(PrepBatchSignal, "");
        if (!int.TryParse(batchDigits, out var dummy))
            throw new ArgumentException($"Invalid Batch in Control Sample Name {labBatchNr}", nameof(labBatchNr));
    }

    #endregion

    #region Compose Sample Name

    private void ComposeSampleName()
    {
        ValidateClass();
        if (LabSampleNr is not null)
            FullSampleName = LabSampleNumberSampleName();

        else if (PrepBatchNr is not null)
            FullSampleName = PrepBatchSampleName();

        else if (AnalyticalBatchNr is not null)
            FullSampleName = AnalyticalBatchSampleName();
    }

    private string AnalyticalBatchSampleName()
    {
        var builder = new StringBuilder();
        builder.Append(AnalyticalBatchNr);
        ComposeControlType(builder);
        return builder.ToString();
    }

    private string PrepBatchSampleName()
    {
        var builder = new StringBuilder();
        builder.Append(PrepBatchNr);
        ComposeControlType(builder);
        return builder.ToString();
    }

    private string LabSampleNumberSampleName()
    {
        var builder = new StringBuilder();
        builder.Append(LabSampleNr);
        if (ReplicateIndex > 1)
        {
            var replicateLetter = Convert.ToChar('a' + (ReplicateIndex - 1));
            builder.Append(replicateLetter);
        }

        if (ControlType is not null)
            ComposeControlType(builder);

        return builder.ToString();
    }

    private void ComposeControlType(StringBuilder builder)
    {
        builder.Append(ControlTypeDelimiter);
        builder.Append(ControlType);

        if (ControlTypeIndex > 1)
            builder.Append(ControlTypeIndex);
    }

    #endregion

    #region validation

    private void ValidateClass()
    {
        var idTerms = new[] { LabSampleNr, PrepBatchNr, AnalyticalBatchNr };
        const string separator = ", ";

        var nonNullIds = idTerms.Where(t => t is not null).ToArray();
        if (nonNullIds.Length != 1)
            throw new InvalidOperationException(
                $"Too many idTerms, {string.Join(separator, idTerms)}");

        var batchIds = new[] { PrepBatchNr, AnalyticalBatchNr };
        var nonNullBatchIds = batchIds.Where(b => b is not null).ToArray();

        if (nonNullBatchIds.Any() && ControlType is null)
            throw new InvalidOperationException($"Missing control type.");
    }

    #endregion
}