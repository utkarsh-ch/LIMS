using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NCLims.Utilities;
using Serilog;
using Serilog.Events;

namespace NCLims.DataAcquisitionService;

public class HeartBeatService : IHostedService
{
    private MyAppSettings _myAppSettings;
    private RestApiClient _restApiClient;

    public HeartBeatService(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _myAppSettings = new MyAppSettings(config);
        _restApiClient = new RestApiClient(httpClientFactory);

        var logFolder = Path.Combine(_myAppSettings.ReportFileBaseFolder, "EventLog");
        var logFile = Path.Combine(logFolder, "EventLog_.txt");

        if (!Directory.Exists(logFolder)) Directory.CreateDirectory(logFolder);
        var retainFor = new TimeSpan(3, 0, 0, 0);
        //var logger = new LoggerConfiguration()
        //    .WriteTo.File(
        //        path: logFile, 
        //        restrictedToMinimumLevel: LogEventLevel.Information, 
        //        rollingInterval: RollingInterval.Day,
        //        retainedFileTimeLimit: retainFor)
        //    .CreateLogger();
        //Log.Logger = logger;

        Log.Information("-------------------------------------------- Filer Started -------------------------- ");
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            try
            {
                await PollForInstrumentData(new CancellationToken());
                var sleepTime = new TimeSpan(0, 0, 0, 15);
                Thread.Sleep(sleepTime);

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                Log.Error(ex, "Filer Error");
            }
        }
    }

    private async Task PollForInstrumentData(object cancelToken)
    {
        var cancel = (CancellationToken) cancelToken;
 
        var dataPoller = new RawDataFilesScanner(_myAppSettings, _restApiClient);
        await dataPoller.ExecuteAsync(cancel);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
         return Task.CompletedTask;
    }
}