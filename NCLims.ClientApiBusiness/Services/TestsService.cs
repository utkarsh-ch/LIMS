//using Microsoft.EntityFrameworkCore;
//using NCLims.ClientApiBusiness.Helper;
//using NCLims.ClientApiBusiness.ResponseModels;
//using NCLims.Data;
//using NCLims.Models;

//namespace NCLims.ClientApiBusiness.Services
//{
//    [Obsolete("Uses Legacy Schema", true)]

//    public interface ITestsService
//    {
//        Task<List<TestsResponse>> GetPanels(int clientId);
//        Task<List<string>> GetTestCategories();
//    }
//    [Obsolete("Uses Legacy Schema", true)]
//    public class TestsService : ITestsService
//    {
//        private readonly NCLimsContextFactory _ctxFactory;

//        public TestsService(NCLimsContextFactory ctxFactory)
//        {
//            _ctxFactory = ctxFactory;
//        }
//        public async Task<List<TestsResponse>> GetPanels(int clientId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var labId = ctx.Clients.Single(c => c.Id == clientId && c.Active && !c.Deleted).LabId;

//            IQueryable<Panel> query = ctx.Panels;
//            IQueryable<TestsResponse> result = query.ProjectToPanel(labId);

//            return await result.ToListAsync();
//        }

//        public async Task<List<string>> GetTestCategories()
//        {
//            using var ctx = _ctxFactory.Create;

//            var result = ctx.TestCategory.Where(tc => tc.Name != "<null>" && tc.Active && !tc.Deleted).Select(tc => tc.Name);

//            return await result.ToListAsync();
//        }
//    }
//}
