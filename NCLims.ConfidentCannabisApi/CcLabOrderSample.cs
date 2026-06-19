using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ConfidentCannabisApi
{
    public class CcLabOrderSample
    {
        public string id { get; set; }
        public string name { get; set; }
        public string strain_name { get; set; }
        public int type_id { get; set; }
        public int production_method_id { get; set; }
        public int classification_id { get; set; }
        public List<int> test_package_ids { get; set; }
        public string notes { get; set; }
        public string lims_id { get; set; }
        public string batch_id { get; set; }
        public string manifest_id { get; set; }
        public string harvest_id { get; set; }
        public string regulator_sample_id { get; set; }
        public string regulator_batch_id { get; set; }
    }

    public class CCOrder
    {
        public CcLabOrder Order { get; set; }
    }
}
