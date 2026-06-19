//using System;
//using System.Diagnostics;
//using System.IO;
//using System.Threading;
//using System.Threading.Tasks;
//using NCLims.Models;
//using NCLims.Models.DTOs;
//using NCLims.Utilities;
//using Serilog;
//using static System.Net.Mime.MediaTypeNames;

//namespace NCLims.DataAcquisitionService;

//public class ReportFileDownloader
//{
//    private readonly MyAppSettings _appSettings;
//    private RestApiClient _restApiClient;

//    public ReportFileDownloader(MyAppSettings appSettings, RestApiClient restApiClient)
//    {
//        _appSettings = appSettings;
//        _restApiClient = restApiClient;
//    }

//    public async Task ExecuteAsyc(CancellationToken cancelToken)
//    {
//        try
//        {
//            Console.WriteLine($"-------------------- Report File Download Scan at {DateTime.Now}-------");
//            Log.Logger.Information("Report Download Starting.");
//            cancelToken.ThrowIfCancellationRequested();

//            var downloadFolderBase = _appSettings.ReportFileBaseFolder;

//            while (true)
//            {
//                var response = await _restApiClient.Get<ReportFileDto>("GetReportFile");

//                if (!response.Success)
//                {
//                    Log.Logger.Error(response.Message);
//                    Console.WriteLine(response.Message);
//                }

//                if (response.Result is null)
//                {
//                    Log.Logger.Information("No Result.");
//                    break;
//                }

//                var reportFile = response.Result;
//                var resultMessage = $"{reportFile.NewFileName}, size: {reportFile.FileContents?.Length ?? 0}";
//                Debug.WriteLine(resultMessage);
//                Log.Logger.Information(resultMessage);

//                var folder = Path.Combine(downloadFolderBase, reportFile.DestinationFolder);
//                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
//                var filePath = Path.Combine(folder, reportFile.FileName);

//                if (reportFile.FileContents == null || reportFile.FileContents.Length == 0)
//                {
//                    var notFoundMessage = $"Report File: {reportFile.FileName} not found.";
//                    filePath += ".ERROR.txt";
//                    await File.WriteAllTextAsync(filePath, notFoundMessage, cancelToken);
//                }
//                else
//                {
//                    switch (reportFile.FileContentType)
//                    {
//                        case FileContentType.CompressedText:
//                        {
//                            var text = RawDataFile.Decompress(reportFile.FileContents);
//                            await File.WriteAllTextAsync(filePath, text, cancelToken);
//                            break;
//                        }
//                        case FileContentType.Binary:
//                            await File.WriteAllBytesAsync(filePath, reportFile.FileContents, cancelToken);
//                            break;

//                        default:
//                            throw new ArgumentException("Unknown FileContentType");
//                    }
//                }

//                var writtenMessage =
//                    $"File written {reportFile.NewFileName} - {reportFile.FileName}, bytes: {reportFile.FileContents?.Length ?? 0}";
//                Debug.WriteLine(writtenMessage);
//                Log.Logger.Information(writtenMessage);

//                var res = await _restApiClient.Post<int, bool>("FileDownloaded", reportFile.Id);
//                if (!res.Success)
//                {
//                    Console.WriteLine(res.Message);
//                    break;
//                }

//                Console.WriteLine($"  Downloaded Report File: {filePath}");
//            }
//        }
//        catch (Exception e)
//        {
//            Log.Logger.Error(e, "");
//            Console.WriteLine(e);
//            throw;
//        }
//        finally
//        {
//            Console.WriteLine("-------------------- Report File Scan Complete -----------------------");

//        }

//    }

//}