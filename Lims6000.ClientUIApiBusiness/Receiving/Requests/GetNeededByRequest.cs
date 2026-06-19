using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class GetNeededByRequest
    {
        public int? TestCategoryId { get; set; }
        public List<int?> AssayIds { get; set; } = new List<int?>();
        public bool HasAdditionalTests { get; set; } = false;
    }
}