using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ConfidentCannabisApi
{
    public class CcLabOrder
    {
        public CcLabOrder()
        {
            this.samples = new List<CcLabOrderSample>();
        }

        public string id { get; set; }
        public int address_id { get; set; }
        public int client_id { get; set; }
        public int client_license_id { get; set; }
        public int? lab_license_id { get; set; }

        public bool? send_client_email = true;
        public string? lims_id { get; set; }
        public bool pickup { get; set; }
        public int? status_id { get; set; }
        public List<CcLabOrderSample> samples { get; set; }
    }
}
