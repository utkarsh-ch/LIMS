using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000;

public class PrepBatchVm
{
    public int? PrepBatchId { get; set; }
    public int PrepBatchSopId { get; set; }

    public int AvailableSlots =>
        (int)(MaxSamplesPerBatch is null ? int.MaxValue : (MaxSamplesPerBatch - Samples.Count));

    public bool HasPendingChanges { get; set; }

    public bool IsPrepBatchReady
    {
        get => PrepBatchState == PrepBatchState.ReadyForAnalysis;
        set => PrepBatchState = value ? PrepBatchState.ReadyForAnalysis : PrepBatchState.InProcess;
    }

    public string LabBatchId { get; set; }
    public string LabBatchIdDisplay
    {
        get
        {
            var ret = string.Empty;
            var warningClass = string.Empty;

            if (HasPendingChanges)
            {
                warningClass = "k-button-solid-warning";
                ret = "<span class=pending-changes>*</span>";
            }
            ret += $"<span class='{warningClass}'>{LabBatchId}</span>";

            return ret;
        }
    }

    public int? MaxSamplesPerBatch { get; set; }
    public string AssayName { get; set; }
    public PrepBatchState PrepBatchState { get; set; }
    public IList<PrepBatchSampleVm> Samples { get; set; }
    public string SopName { get; set; }
    public DateTime CreatedOn { get; set; }
    public string StartedBy { get; set; }
    public int UsedSlots => Samples?.Count ?? 0;

    public static PrepBatchVm CreateInstance(
        string labBatchId,
        int? maxSamplesPerBatch,
        string assayName,
        PrepBatchState prepBatchState,
        int prepBatchSopId,
        IList<PrepBatchSampleVm> samples,
        string sopName)

    {
        var ret = new PrepBatchVm
        {
            LabBatchId = labBatchId,
            MaxSamplesPerBatch = maxSamplesPerBatch,
            AssayName = assayName,
            PrepBatchState = prepBatchState,
            PrepBatchSopId = prepBatchSopId,
            Samples = samples,
            SopName = sopName,
        };

        return ret;
    }
}

public static class PrepBatchVmExtenstions
{
    public static ICollection<PrepBatchVm> ProjectToInProcessPrepBatchVms(
        this IQueryable<PrepBatch> prepBatch, int prepBatchSopId)
    {

        var ret = GetPrepBatchVmQueryable(prepBatch, prepBatchSopId)
            .Where(x => x.PrepBatchState == PrepBatchState.InProcess)
            .ToList();

        return ret;
    }
    public static ICollection<PrepBatchVm> ProjectToInProcessOrReadyForAnalysisPrepBatchVms(
        this IQueryable<PrepBatch> prepBatch, int prepBatchSopId)
    {

        var ret = GetPrepBatchVmQueryable(prepBatch, prepBatchSopId)
            .Where(x =>
                x.PrepBatchState == PrepBatchState.InProcess ||
                x.PrepBatchState == PrepBatchState.ReadyForAnalysis)
            .ToList();

        return ret;
    }

    public static ICollection<PrepBatchVm> ProjectToReadyPrepBatchVms(
        this IQueryable<PrepBatch> prepBatch, int prepBatchSopId)
    {

        var ret = GetPrepBatchVmQueryable(prepBatch, prepBatchSopId)
            .Where(x => x.PrepBatchState == PrepBatchState.ReadyForAnalysis)
            .ToList();

        return ret;
    }

    private static IQueryable<PrepBatchVm> GetPrepBatchVmQueryable(
        IQueryable<PrepBatch> prepBatch, int prepBatchSopId)
    {
        var ret =
            prepBatch
                .Where(pb => pb.PrepBatchSop.Id == prepBatchSopId)
                .Select(pb => new PrepBatchVm
                {
                    LabBatchId = pb.LabBatchId,
                    MaxSamplesPerBatch = (int)pb.PrepBatchSop.MaxSamplesPerBatch,
                    AssayName = pb.PrepBatchSop.ManifestSampleTypePrepBatchSop
                        .Select(mstbs => mstbs.Assay.Slug)
                        .Select(pg => pg).Distinct().FirstOrDefault(),
                    PrepBatchId = pb.Id,
                    PrepBatchSopId = pb.PrepBatchSopId,
                    PrepBatchState = pb.PrepBatchState.Value,
                    CreatedOn = pb.CreatedOn,
                    StartedBy = pb.StartedBy.FirstName + ' ' + pb.StartedBy.LastName,
                    Samples = pb.PrepBatchSamples.OfType<PrepBatchManifestSample>().Select(pbs => new PrepBatchSampleVm()
                    {
                        AssayRequestId = pbs.AssayRequestId,
                        BatchId = pbs.PrepBatchId,
                        BatchPosition = pbs.BatchPosition,
                        BatchSampleNr = pbs.BatchSampleNr,
                        //ClientLicense = pbs.Sample.Manifest.ClientStateLicense.LicenseNumber,
                        ClientName = pbs.AssayRequest.SampleAssay.Sample.Manifest.ClientStateLicense.Client.Name,
                        Comments = pbs.Comments,
                        Description = pbs.AssayRequest.ManifestSampleType.Name,
                        SignificantFigures = pbs.PrepBatch.PrepBatchSop.SignificantDigits,
                        DecimalFormatType = pbs.PrepBatch.PrepBatchSop.DecimalFormatType,
                        Dilution = pbs.Dilution,
                        ExtractionVolumeMl = pbs.ExtractionVolumeMl,
                        ItemCategoryName = pbs.AssayRequest.SampleAssay.Sample.ItemCategory.Name,
                        ItemTypeName = pbs.AssayRequest.SampleAssay.Sample.ItemCategory.ItemType.Name,
                        LabSampleNr = pbs.AssayRequest.SampleAssay.Sample.LabSampleNr.ToString(),
                        MetrcPackageNr = pbs.AssayRequest.SampleAssay.Sample.MetrcPackageNr,
                        NumberOfReplicates = pbs.AssayRequest.NumberOfReplicates,
                        PanelNeededBy = pbs.AssayRequest.NeededBy, //TODO: Find correct value
                        RepNumber = pbs.RepNumber,
                        Retest = pbs.AssayRequest.SampleAssay.Sample.Retest,
                        Rush = pbs.AssayRequest.Rush, //TODO: Find correct value
                        SampleId = pbs.AssayRequest.SampleAssay.SampleId,
                        SampleNeededBy = pbs.AssayRequest.SampleAssay.Sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? pbs.AssayRequest.SampleAssay.Sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
                        SampleTypeName = pbs.AssayRequest.ManifestSampleType.Name,
                        SampleWeightG = pbs.SampleWeightG,
                        PanTareG = pbs.PanTareG,
                        GrossWetWeightG = pbs.GrossWetWeightG
                    }).OrderBy(s => s.BatchPosition).ToList(),
                    SopName = pb.PrepBatchSop.FullName
                });

        return ret;
    }
}
