using NCLims.App.Shared;

namespace NCLims.App.Pages
{
    public interface ILayoutService
    {
        MainLayoutNCLims3 MainLayout { get; set; }
    }

    public class LayoutService : ILayoutService
    {
        public MainLayoutNCLims3 MainLayout { get; set; }
    }
}
