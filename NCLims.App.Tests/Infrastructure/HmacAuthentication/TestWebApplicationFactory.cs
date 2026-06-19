using System;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace NCLims.App.Infrastructure.HmacAuthentication.Tests
{
    //public class TestWebApplicationFactory : WebApplicationFactory<TestStartup>
    //{
    //    private readonly Action<HmacAuthenticationSchemeOptions> configureOptions;

    //    public TestWebApplicationFactory(Action<HmacAuthenticationSchemeOptions> configureOptions)
    //    {
    //        this.configureOptions = configureOptions;
    //    }

    //    protected override IWebHostBuilder CreateWebHostBuilder()
    //    {
    //        return new WebHostBuilder().UseStartup<TestStartup>();
    //    }

    //    protected override void ConfigureWebHost(IWebHostBuilder builder)
    //    {
    //        builder.ConfigureServices(services =>
    //        {
    //            services.AddAuthentication(o =>
    //            {
    //                o.DefaultScheme = HmacAuthenticationDefaults.AuthenticationScheme;
    //            })
    //            .AddHmacAuthentication(
    //                HmacAuthenticationDefaults.AuthenticationScheme,
    //                HmacAuthenticationDefaults.AuthenticationType,
    //                this.configureOptions);
    //        });
    //    }
    //}
}
