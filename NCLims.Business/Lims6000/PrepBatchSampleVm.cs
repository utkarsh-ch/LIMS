using System;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Models.Enums;

namespace NCLims.Business.Lims6000;

public class PrepBatchSampleVm
{
    public static PrepBatchSampleVm CreateInstance(PrepBatchSampleVm vmIn, int? repNumber = null)
    {
        var ret = new PrepBatchSampleVm()
        {
            AssayRequestComments = vmIn.AssayRequestComments,
            AssayRequestId = vmIn.AssayRequestId, 
            BatchPosition = vmIn.BatchPosition, 
            BatchSampleNr = vmIn.BatchSampleNr,
            //ClientLicense = vmIn.ClientLicense,
            ClientName = vmIn.ClientName,
            Comments = vmIn.Comments,
            Description = vmIn.Description,
            Dilution = vmIn.Dilution,
            ExtractionVolumeMl = vmIn.ExtractionVolumeMl,
            ItemCategoryName = vmIn.ItemCategoryName,
            ItemTypeName = vmIn.ItemTypeName,
            LabSampleNr = vmIn.LabSampleNr,
            MetrcPackageNr = vmIn.MetrcPackageNr,
            NumberOfReplicates = vmIn.NumberOfReplicates,
            PanelNeededBy = vmIn.PanelNeededBy,
            PrepBatchSampleType = vmIn.PrepBatchSampleType,
            RepNumber = repNumber ?? vmIn.RepNumber,
            Retest = vmIn.Retest,
            Rush = vmIn.Rush,
            SampleId = vmIn.SampleId,
            SampleNeededBy = vmIn.SampleNeededBy,
            SampleTypeName = vmIn.SampleTypeName,
            SampleWeightG = vmIn.SampleWeightG,
            PanTareG = vmIn.PanTareG,
            GrossWetWeightG = vmIn.GrossWetWeightG,
            MoistureContentService = vmIn.MoistureContentService,
        };

        return ret;
    }

    public string AssayRequestComments { get; set; }
    public int AssayRequestId { get; set; }
    public int BatchId { get; set; }
    public int BatchPosition { get; set; }
    public string BatchSampleNr { get; set; }
    //public string ClientLicense { get; set; }
    public string ClientName { get; set; }
    public string Comments { get; set; }
    public string Description { get; set; }
    public double? Dilution { get; set; }
    public double? ExtractionVolumeMl { get; set; }
    public string ItemCategoryName { get; set; }
    public string ItemTypeName { get; set; }
    public string LabSampleNr { get; set; }
    public DateTime EarliestNeededBy
    {
        get
        {
            var value = DateTime.Compare(PanelNeededBy, SampleNeededBy); // Returns -1, 0, 1
            var ret = value == 1 ? SampleNeededBy : PanelNeededBy;
            return ret;
        }
    }
    public string MetrcPackageNr { get; set; }
    public string MetrcPackageNrLastFour => MetrcPackageNr is null ? "" : $"...{MetrcPackageNr[^4..]}";

    public int NumberOfReplicates { get; set; }
    public DateTime PanelNeededBy { get; set; }
    public PrepBatchSampleType PrepBatchSampleType { get; set; }
    public bool Retest { get; set; }
    public int RepNumber { get; set; }
    public bool Rush { get; set; }
    public int SampleId { get; set; }
    public DateTime SampleNeededBy { get; set; }
    public string SampleTypeName { get; set; }
    public int SignificantFigures { get; set; }
    public DecimalFormatType DecimalFormatType { get; set; }
    public double? SampleWeightG { get; set; }
    public double? PanTareG { get; set; }
    public double? GrossWetWeightG { get; set; }

    public double? WetWeightG
    {
        get { return MoistureContentService?.WetWeightG(PanTareG, GrossWetWeightG); }
    }

    public IMoistureContentService MoistureContentService { get; set; }
}

public enum PrepBatchSampleType
{
    Available = 0,
    Assigned = 1
}

