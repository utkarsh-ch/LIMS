using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class MetrcTransferSamplesRs
    {
        public int TransferId { get; set; }
        public string ManifestNumber { get; set; }
        public string ClientName { get; set; }
        public string ShipperFacilityLicenseNumber { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public List<MetrcTransferSampleRs> Samples { get; set; } = new List<MetrcTransferSampleRs>();
    }

    public class MetrcTransferSampleRs
    {
        public int PackageId { get; set; }
        public int PackageNumber { get; set; }
        public string PackageLabel { get; set; }
        public string DisplayName { get; set; } // "#1 Sample - BULK001: Blue Dream Flower"
        public string ProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string ItemStrainName { get; set; }
        public string ValidationError { get; set; }
        public bool HasError { get; set; }
        public bool IsSelected { get; set; }
    }
}