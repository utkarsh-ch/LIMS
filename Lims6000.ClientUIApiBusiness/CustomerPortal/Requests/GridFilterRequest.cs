using System.Collections.Generic;
using System.Text.Json;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Requests
{
    /// <summary>
    /// Request model for AG-Grid server-side filtering and sorting
    /// </summary>
    public class GridFilterRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public Dictionary<string, JsonElement> FilterModel { get; set; } = new Dictionary<string, JsonElement>();
        public List<SortModel> SortModel { get; set; } = new List<SortModel>();
    }

    /// <summary>
    /// Represents a column filter from AG-Grid
    /// </summary>
    public class ColumnFilter
    {
        public string FilterType { get; set; }
        public string Type { get; set; } // equals, notEqual, contains, notContains, startsWith, endsWith
        public string Filter { get; set; } // for simple filters
        public List<string> Values { get; set; } // for set filters
        public string DateFrom { get; set; } // for date filters
        public string DateTo { get; set; } // for date filters
        public ColumnFilter Condition1 { get; set; } // for complex filters
        public ColumnFilter Condition2 { get; set; } // for complex filters
        public string Operator { get; set; } // AND/OR for complex filters
    }

    /// <summary>
    /// Represents sorting information from AG-Grid
    /// </summary>
    public class SortModel
    {
        public string ColId { get; set; }
        public string Sort { get; set; } // asc or desc
    }
}