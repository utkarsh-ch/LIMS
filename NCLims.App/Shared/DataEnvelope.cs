using System.Collections.Generic;
using Telerik.DataSource;

namespace NCLims.App.Shared;

public class DataEnvelope<T>
{
    public List<AggregateFunctionsGroup> GroupedData { get; set; }
    public List<T> CurrentPageData { get; set; }
    public int TotalItemCount { get; set; }
}