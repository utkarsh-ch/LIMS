using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class GenerateCcOrderRequest
    {
        public int? SampleId { get; set; }
        public List<int> SelectedAssayIds { get; set; }
    }
}