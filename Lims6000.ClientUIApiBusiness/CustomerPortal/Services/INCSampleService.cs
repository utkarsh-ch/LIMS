using System.Collections.Generic;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public interface INCSampleService
    {
        Task<NCSamplesPagedResult> GetClientSamplesAsync(int clientId, int page, int pageSize, string search = null);
        Task<NCSampleRs> GetClientSampleByIdAsync(int clientId, int sampleId);
        Task<NCSamplesPagedResult> GetSamplesGridAsync(int clientId, GridFilterRequest request);
        Task<List<ItemCategoryRs>> GetSampleCategoriesAsync(int clientId);
    }
}