using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Interface for sample data needed for report generation
/// Provides all the data needed to render a CoA report without additional database queries
/// Adapted from LIMS5000 ISampleGraph to work with LIMS6000 models
/// </summary>
public interface ISampleReportGraph
{
    /// <summary>The sample being reported on</summary>
    Sample Sample { get; }

    /// <summary>Lab name</summary>
    string LabName { get; }

    /// <summary>Lab state abbreviation (e.g., "OH", "MI")</summary>
    string StateAbbreviation { get; }

    /// <summary>State regulation name for limit column headers</summary>
    string StateLimitName { get; }

    // ============ Client Information ============

    /// <summary>Client name for display</summary>
    string ClientName { get; }

    /// <summary>Client address line 1</summary>
    string? ClientAddress1 { get; }

    /// <summary>Client city</summary>
    string? ClientCity { get; }

    /// <summary>Client state abbreviation</summary>
    string? ClientStateAbbreviation { get; }

    /// <summary>Client postal code</summary>
    string? ClientPostalCode { get; }

    /// <summary>Client email</summary>
    string? ClientEmail { get; }

    /// <summary>Client phone</summary>
    string? ClientPhone { get; }

    /// <summary>Client license number</summary>
    string? ClientLicenseNumber { get; }

    // ============ Sample Information ============

    /// <summary>Sample ID display format (LIMS ID)</summary>
    string SampleIdDisplay { get; }

    /// <summary>Product name/description (Item Brand)</summary>
    string ProductName { get; }

    /// <summary>Item type (Plant/Non-Plant)</summary>
    string ItemTypeName { get; }

    /// <summary>Item category name</summary>
    string? ItemCategoryName { get; }

    /// <summary>Metrc package tag</summary>
    string? MetrcTag { get; }

    /// <summary>Metrc batch/source package number</summary>
    string? MetrcBatch { get; }

    /// <summary>Strain name</summary>
    string? Strain { get; }

    /// <summary>Confident Cannabis sample ID</summary>
    string? ConfidentCannabisId { get; }

    /// <summary>Received date</summary>
    DateTime? ReceivedDate { get; }

    /// <summary>Sample assays with results to report</summary>
    IEnumerable<SampleAssay> SampleAssays { get; }

    /// <summary>Whether the sample is a plant type (affects units display)</summary>
    bool IsPlant { get; }

    /// <summary>Gets sample image bytes (if available)</summary>
    byte[]? GetSampleImage();

    /// <summary>Gets client logo bytes (if available)</summary>
    byte[]? GetClientLogo();
}

/// <summary>
/// Default implementation of ISampleReportGraph
/// Adapted from LIMS5000 SampleGraph to work with LIMS6000 models
/// </summary>
public class SampleReportGraph : ISampleReportGraph
{
    private readonly Sample _sample;
    private readonly Func<byte[]?>? _getSampleImage;
    private readonly Func<byte[]?>? _getClientLogo;

    public SampleReportGraph(
        Sample sample,
        string labName,
        string stateAbbreviation,
        string stateLimitName,
        Func<byte[]?>? getSampleImage = null,
        Func<byte[]?>? getClientLogo = null)
    {
        _sample = sample ?? throw new ArgumentNullException(nameof(sample));
        LabName = labName ?? "Lab";
        StateAbbreviation = stateAbbreviation ?? "OH";
        StateLimitName = stateLimitName ?? "Action Limit";
        _getSampleImage = getSampleImage;
        _getClientLogo = getClientLogo;
    }

    public Sample Sample => _sample;
    public string LabName { get; }
    public string StateAbbreviation { get; }
    public string StateLimitName { get; }

    // Client Information - from Manifest -> ClientStateLicense -> Client
    private Client? Client => _sample.Manifest?.ClientStateLicense?.Client;

    public string ClientName => Client?.PreferredName ?? Client?.Name ?? "Unknown";
    public string? ClientAddress1 => Client?.Address1;
    public string? ClientCity => Client?.City;
    public string? ClientStateAbbreviation => StateAbbreviation; // Client doesn't have State nav property, use lab state
    public string? ClientPostalCode => Client?.PostalCode;
    public string? ClientEmail => Client?.Email;
    public string? ClientPhone => Client?.Phone;
    public string? ClientLicenseNumber => _sample.Manifest?.ClientStateLicense?.LicenseNumber;

    // Sample Information
    public string SampleIdDisplay => _sample.LabSampleNr > 0 ? _sample.LabSampleNr.ToString() : _sample.Id.ToString();
    public string ProductName => _sample.ItemBrand ?? _sample.Strain ?? "N/A";
    public string ItemTypeName => _sample.ItemCategory?.ItemType?.Name ?? "Unknown";
    public string? ItemCategoryName => _sample.ItemCategory?.Name;
    public string? MetrcTag => _sample.MetrcPackageNr;
    public string? MetrcBatch => _sample.SourcePackageNr;
    public string? Strain => _sample.Strain;
    public string? ConfidentCannabisId => _sample.ConfidentCannabisId;
    public DateTime? ReceivedDate => _sample.Manifest?.ReceivedOn ?? _sample.ReceivedOn;

    public bool IsPlant => ItemTypeName?.Equals("Plant", StringComparison.OrdinalIgnoreCase) == true;

    public IEnumerable<SampleAssay> SampleAssays => _sample.SampleAssays?
        .Where(sa => sa.Active && !sa.Deleted)
        .OrderBy(sa => sa.Assay?.Name) ?? Enumerable.Empty<SampleAssay>();

    public byte[]? GetSampleImage() => _getSampleImage?.Invoke();
    public byte[]? GetClientLogo() => _getClientLogo?.Invoke();
}
