using NCLims.MetrcApi;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class TransferPackageInfoRs
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public string PackageLabel { get; set; }
        public string ProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string ItemStrainName { get; set; }
        public string SourceHarvestNames { get; set; }
        public string SourcePackageLabels { get; set; }
        public bool IsTestingSample { get; set; }
        public bool IsTradeSample { get; set; }
        public bool IsDonation { get; set; }
        public string ShippedQuantity { get; set; }
        public string ShippedUnitOfMeasureName { get; set; }
        public string ReceivedQuantity { get; set; }
        public string ReceivedUnitOfMeasureName { get; set; }
        public string ItemUnitWeight { get; set; }
        public string ItemServingSize { get; set; }
        public string ItemUnitQuantity { get; set; }
        public string ItemUnitQuantityUnitOfMeasureName { get; set; }
        public double? OriginalPackageQuantity { get; set; }
        public string ItemUnitThcPercent { get; set; }
        public string ItemUnitCbdPercent { get; set; }
        public List<RequiredLabTestBatch> LabTests { get; set; } = new List<RequiredLabTestBatch>();
    }

    public static class TransferPackageInfoRsExtensions
    {
        public static IQueryable<TransferPackageInfoRs> ProjectToTransferPackageInfoRs(this IQueryable<TransferPackageMetrc> query)
        {
            return query.Select(tp => new TransferPackageInfoRs
            {
                Id = tp.Id,
                PackageId = tp.PackageId,
                PackageLabel = tp.PackageLabel,
                ProductName = tp.ProductName,
                ProductCategoryName = tp.ProductCategoryName,
                ItemStrainName = tp.ItemStrainName,
                SourceHarvestNames = tp.SourceHarvestNames,
                SourcePackageLabels = tp.SourcePackageLabels,
                IsTestingSample = tp.IsTestingSample,
                IsTradeSample = tp.IsTradeSample,
                IsDonation = tp.IsDonation,
                ShippedQuantity = tp.ShippedQuantity,
                ShippedUnitOfMeasureName = tp.ShippedUnitOfMeasureName,
                ReceivedQuantity = tp.ReceivedQuantity,
                ReceivedUnitOfMeasureName = tp.ReceivedUnitOfMeasureName,
                ItemUnitWeight = tp.ItemUnitWeight,
                ItemServingSize = tp.ItemServingSize,
                ItemUnitQuantity = tp.ItemUnitQuantity,
                ItemUnitQuantityUnitOfMeasureName = tp.ItemUnitQuantityUnitOfMeasureName,
                OriginalPackageQuantity = tp.OriginalPackageQuantity,
                ItemUnitThcPercent = tp.ItemUnitThcPercent,
                ItemUnitCbdPercent = tp.ItemUnitCbdPercent,
                LabTests = tp.RequiredLabTestBatches
                    .Select(lt => new RequiredLabTestBatch
                    {
                        LabTestBatchId = lt.LabTestBatchId,
                        LabTestBatchName = lt.LabTestBatchName
                    }).ToList()
            });
        }
    }
}