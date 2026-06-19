using NCLims.ConfidentCannabisApi;
using NCLims.Models;
using NCLims.Models.Lims6000;
using System.Collections.Generic;
using System.Linq;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class CcOrderRq
    {
        public int ClientId { get; set; }
        public int ClientLicenseId { get; set; }
        public int LabLicenseId { get; set; }
        public int AddressId { get; set; }
        public bool SendClientEmail { get; set; } = true;
        public string LimsId { get; set; } = string.Empty;
        public bool Pickup { get; set; } = true;
        public List<CcOrderSampleRq> Samples { get; set; } = new();

        /// <summary>
        /// Creates CC order request from LIMS Manifest and License
        /// </summary>
        public static CcOrderRq FromManifest(Manifest manifest, ClientStateLicense license, List<Sample> samples, List<Assay> assays, List<ItemCategory> itemCategories, List<TestCategory> testCategories)
        {
            var ccOrderRequest = new CcOrderRq
            {
                ClientId = license.Client.CcClientId.Value,
                ClientLicenseId = license.CCLicenseId.Value,
                LabLicenseId = license.Client.Lab.LabLicenses
                    .First(ll => ll.ClientLicenseCategoryId == license.ClientLicenseType.ClientLicenseCategoryId).CCLabLicenseId ?? 0,
                AddressId = license.Client.CcPrimaryAddressId.Value,
                SendClientEmail = true,
                LimsId = manifest.Id.ToString(),
                Pickup = true,
                Samples = new List<CcOrderSampleRq>()
            };

            // Convert each sample
            foreach (var sample in samples)
            {
                var itemCategory = itemCategories.FirstOrDefault(c => c.Id == sample.ItemCategoryId);
                var selectedTestCategory = sample.SampleAssays.FirstOrDefault()?.TestCategory; // Get test category from sample assays

                // Determine test packages based on sample's active assays
                var testPackageIds = new List<int>();
                foreach (var sampleAssay in sample.SampleAssays.Where(sa => sa.Active))
                {
                    var assay = assays.FirstOrDefault(a => a.Id == sampleAssay.AssayId);
                    if (assay != null)
                    {
                        // Use TestCategory's CcTestPackageId for CC integration
                        var testCategory = testCategories.FirstOrDefault(tc => tc.Name == selectedTestCategory?.Name);
                        if (testCategory?.CcTestPackageId.HasValue == true)
                        {
                            testPackageIds.Add(testCategory.CcTestPackageId.Value);
                        }
                    }
                }

                testPackageIds = testPackageIds.Distinct().ToList();

                sample.Strain = string.IsNullOrEmpty(sample.Strain) ? "N/A" : sample.Strain;
                var strain = sample.Strain.Contains(":") ? sample.Strain.Split(':')[1].Trim() : "";

                var sampleRequest = new CcOrderSampleRq
                {
                    Name = sample.ItemBrand,
                    StrainName = sample.Strain,
                    TypeId = itemCategory.SampleType.CcId,
                    ProductionMethodId = itemCategory.SampleType.SampleCategory.DefaultCcSampleProductionMethodId,
                    ClassificationId = 1,
                    TestPackageIds = testPackageIds,
                    Notes = sample.Strain,
                    LimsId = sample.ItemBrand,
                    ManifestId = manifest.MetrcManifestId,
                    HarvestId = sample.SourceHarvestInfo,
                    RegulatorSampleId = sample.MetrcPackageNr,
                    RegulatorBatchId = sample.SourcePackageNr
                };
                ccOrderRequest.Samples.Add(sampleRequest);
            }

            return ccOrderRequest;
        }

        /// <summary>
        /// Creates CC order request from LIMS TransferMetrc and License
        /// </summary>
        public static CcOrderRq FromTransferMetrc(TransferMetrc transferMetrc, ClientStateLicense license, List<TransferPackageMetrc> packages, List<Assay> assays, List<ItemCategory> itemCategories, List<TestCategory> testCategories)
        {
            var ccOrderRequest = new CcOrderRq
            {
                ClientId = license.Client.CcClientId.Value,
                ClientLicenseId = license.CCLicenseId.Value,
                LabLicenseId = license.Client.Lab.LabLicenses
                    .First(ll => ll.ClientLicenseCategoryId == license.ClientLicenseType.ClientLicenseCategoryId).CCLabLicenseId ?? 0,
                AddressId = license.Client.CcPrimaryAddressId.Value,
                SendClientEmail = true,
                LimsId = transferMetrc.Id.ToString(),
                Pickup = true,
                Samples = new List<CcOrderSampleRq>()
            };

            // Convert each package
            foreach (var package in packages)
            {
                // Determine test packages based on RequiredLabTestBatches
                var testPackageIds = new List<int>();
                foreach (var labTestBatch in package.RequiredLabTestBatches)
                {
                    // For TransferMetrc, we need to map test names to test categories
                    // This would require additional logic to determine which TestCategory
                    // the labTestBatch belongs to based on the LabTestBatchName
                    // For now, skip individual test package mapping for TransferMetrc
                }

                testPackageIds = testPackageIds.Distinct().ToList();

                package.ItemStrainName = string.IsNullOrEmpty(package.ItemStrainName) ? "N/A" : package.ItemStrainName;
                var strain = package.ItemStrainName.Contains(":") ? package.ItemStrainName.Split(':')[1].Trim() : "";

                var itemCategory = itemCategories.FirstOrDefault(c => c.Name == package.ProductCategoryName);
                var sampleRequest = new CcOrderSampleRq
                {
                    Name = package.ProductName,
                    StrainName = package.ItemStrainName,
                    TypeId = itemCategory.SampleType.CcId,
                    ProductionMethodId = itemCategory.SampleType.SampleCategory.DefaultCcSampleProductionMethodId,
                    ClassificationId = 1,
                    TestPackageIds = testPackageIds,
                    Notes = package.ItemStrainName,
                    LimsId = package.ProductName,
                    ManifestId = transferMetrc.ManifestNumber,
                    HarvestId = package.SourceHarvestNames,
                    RegulatorSampleId = package.PackageLabel,
                    RegulatorBatchId = package.SourcePackageLabels
                };
                ccOrderRequest.Samples.Add(sampleRequest);
            }

            return ccOrderRequest;
        }

        public CcLabOrder ToCcLabOrder()
        {
            return new CcLabOrder
            {
                client_id = ClientId,
                client_license_id = ClientLicenseId,
                lab_license_id = LabLicenseId,
                address_id = AddressId,
                send_client_email = SendClientEmail,
                lims_id = LimsId,
                pickup = Pickup,
                samples = Samples.Select(s => s.ToCcLabOrderSample()).ToList()
            };
        }
    }

    public class CcOrderSampleRq
    {
        public string Name { get; set; } = string.Empty;
        public string StrainName { get; set; } = string.Empty;
        public int TypeId { get; set; }
        public int ProductionMethodId { get; set; }
        public int ClassificationId { get; set; } = 1;
        public List<int> TestPackageIds { get; set; } = new();
        public string Notes { get; set; } = string.Empty;
        public string LimsId { get; set; } = string.Empty;
        public string ManifestId { get; set; } = string.Empty;
        public string HarvestId { get; set; } = string.Empty;
        public string RegulatorSampleId { get; set; } = string.Empty;
        public string RegulatorBatchId { get; set; } = string.Empty;

        public CcLabOrderSample ToCcLabOrderSample()
        {
            return new CcLabOrderSample
            {
                name = Name,
                strain_name = StrainName,
                type_id = TypeId,
                production_method_id = ProductionMethodId,
                classification_id = ClassificationId,
                test_package_ids = TestPackageIds,
                notes = Notes,
                lims_id = LimsId,
                manifest_id = ManifestId,
                harvest_id = HarvestId,
                regulator_sample_id = RegulatorSampleId,
                regulator_batch_id = RegulatorBatchId
            };
        }
    }
}