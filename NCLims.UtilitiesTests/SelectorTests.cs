using NCLims.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCLims.Data.Utilities;
using Xunit;
using NCLims.Business;

namespace NCLims.Utilities.Tests;

public class SelectorTests
{
    private readonly NCLimsContextFactory _ctxFactory;

    public SelectorTests()
    {
        var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
        //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
        _ctxFactory = new NCLimsContextFactory(null, ctxString);
    }

    [Fact]
    public async Task LabAssetSelectorTest()
    {
        try
        {
            await using var ctx = _ctxFactory.Create;

            var sut = new SelectorService(_ctxFactory);
            var ret = await sut.LabAssetTypeSelector(1001, false, false);
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}