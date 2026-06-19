using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class RequiredLabTestBatch
    {
        public int PackageId { get; set; }
        public int LabTestBatchId { get; set; }
        public string LabTestBatchName { get; set; }
    }
}
