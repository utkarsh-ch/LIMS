using CsvHelper.Configuration.Attributes;

namespace NCLims.ConfidentCannabisApi;

public class CcSampleImport
{
    //Note: most items are not referenced.  Needed for importing CSV file
    [Name("Sample ID")] public string SampleId { get; set; }
    [Name("Sample Name")] public string SampleName { get; set; }
    [Name("Client Name")] public string ClientName { get; set; }
    [Name("Date Received")] public string DateReceived { get; set; }
    [Name("Date Completed")] public string DateCompleted { get; set; }
    [Name("Strain")] public string Strain { get; set; }
    [Name("Category")] public string Category { get; set; }
    [Name("Type")] public string Type { get; set; }
    [Name("Classification")] public string Classification { get; set; }
    [Name("Production Method")] public string ProductionMethod { get; set; }
    [Name("Regulator ID")] public string RegulatorId { get; set; }
    [Name("Regulator Batch ID")] public string RegulatorBatchId { get; set; }
    [Name("Regulator Batch ID 2")] public string RegulatorBatchId2 { get; set; }
    [Name("Regulator Lot ID")] public string RegulatorLotId { get; set; }
    [Name("Regulator Pre-Transfer ID")] public string RegulatorPreTransferId { get; set; }
    [Name("Batch ID")] public string BatchId { get; set; }
    [Name("Batch Size")] public string BatchSize { get; set; }
    [Name("Batch Size Unit")] public string BatchSizeUnit { get; set; }
    [Name("Lot ID")] public string LotId { get; set; }
    [Name("Lot Size")] public string LotSize { get; set; }
    [Name("Lot Size Unit")] public string LotSizeUnit { get; set; }
    [Name("Harvest ID")] public string HarvestId { get; set; }
    [Name("Production Date")] public string ProductionDate { get; set; }
    [Name("Manifest ID")] public string ManifestId { get; set; }
    [Name("Production Run ID")] public string ProductionRunId { get; set; }
}