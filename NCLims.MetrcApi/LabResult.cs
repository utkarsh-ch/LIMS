using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class LabResult
    {
        public int PackageId { get; set; }
        public int LabTestResultId { get; set; }
        public string LabFacilityLicenseNumber { get; set; }
        public string LabFacilityName { get; set; }
        public string SourcePackageLabel { get; set; }
        public string ProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string TestPerformedDate { get; set; }
        public bool OverallPassed { get; set; }
        public string RevokedDate { get; set; }
        public bool ResultReleased { get; set; }
        public DateTime ResultReleaseDateTime { get; set; }
        public string TestTypeName { get; set; }
        public bool TestPassed { get; set; }
        public int TestResultLevel { get; set; }
        public string TestComment { get; set; }
        public bool TestInformationalOnly { get; set; }
        public string LabTestDetailRevokedDate { get; set; }
    }
}
