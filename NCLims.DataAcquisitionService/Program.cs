using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NCLims.Utilities.HmacAuthentication;
using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Serilog;

namespace NCLims.DataAcquisitionService;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                var appSetting = new MyAppSettings(hostContext.Configuration);

                services.AddHttpClient("hmac-handler", c =>
                    {
                        c.BaseAddress = new Uri(appSetting.BaseUri);
                    })
                    .AddHttpMessageHandler(() =>
                    {
                        return new ApiKeyDelegatingHandler(appSetting.LabToken.ToString().ToLower(), appSetting.ApiKey);
                    });

                services.AddHostedService<HeartBeatService>();
            }).ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                //logging.AddSerilog();
            });

}