using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Serilog;
using Telerik.DataSource;

namespace NCLims.Data.Utilities;

public static class TdataParser
{
    public static async Task<T> QueryFilter<T>(string memberName, IList<IFilterDescriptor> filters)
    {
        try
        {
            object filterAsObj = filters.Cast<FilterDescriptor>()
                .SingleOrDefault(f => f.Member == memberName)?.Value;

            if (filterAsObj == null) return default;

            var returnValue = (T) filterAsObj;

            return returnValue;
        }
        catch (System.Exception ex )
        {
            Log.Error(ex, "TdataParser.QueryFilter()");
            throw;
        }
    }
}