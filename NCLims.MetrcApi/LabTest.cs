using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class LabTest
    {
        public LabTest()
        {
            this.Results = new List<LabTestResult>();
        }
        public string Label { get; set; }
        public string ResultDate { get; set; }
        public string DocumentFileName { get; set; }
        public string DocumentFileBase64 { get; set; }
        public List<LabTestResult> Results { get; set; }
    }
    public class LabTestResult
    {
        public string LabTestTypeName { get; set; }
        public float Quantity { get; set; }
        public bool Passed { get; set; }
        public string Notes { get; set; }
    }
}
