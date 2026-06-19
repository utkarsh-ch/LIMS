using System;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NCLims.Models;
using NCLims.Models.DTOs;
using NCLims.Models.Enums;
using NCLims.Utilities;
using Serilog;

namespace NCLims.DataAcquisitionService;

public class RawDataFilesScanner
{
    private readonly MyAppSettings _appSettings;
    private string _problemFolder = "ProblemFiles";
    private string _qcFileFolder = "QCFiles";
    private RestApiClient _restApiClient;
    static InstrumentTypeDto[] instrumentTypes;

    public RawDataFilesScanner(MyAppSettings appSettings, RestApiClient restApiClient)
    {
        _appSettings = appSettings;
        _restApiClient = restApiClient;

    }

    public async Task ExecuteAsync(CancellationToken cancelToken)
    {
        try
        {
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine($"---------------------- Instrument Data File Scanning at {DateTime.Now}");

            Log.Information("Polling for instrument Files");

            var anyFileInQueue = false;
            if (instrumentTypes == null || !instrumentTypes.Any())
            {
                var response = await _restApiClient.Get<InstrumentTypeDto[]>("GetInstrumentTypes");
                instrumentTypes = response.Result;
            }
 
            foreach (var instrumentType in instrumentTypes)
            {
                cancelToken.ThrowIfCancellationRequested();
                var instrumentFileBaseFolder = _appSettings.InstrumentFileBaseFolder;
                if (!Directory.Exists(instrumentFileBaseFolder))
                    throw new ArgumentException($"Instrument Base Folder does not exist: {instrumentFileBaseFolder}", nameof(instrumentFileBaseFolder));

                if (string.IsNullOrWhiteSpace(instrumentType.DataFolder))
                    continue;

                var folder = Path.Combine(instrumentFileBaseFolder, instrumentType.DataFolder);
                var theFile = folder;

                var sampleNumber = string.Empty;

                try
                {
                    Console.WriteLine($" Instrument folder {folder}");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    if (instrumentType.InstrumentFileParser == InstrumentFileParserType.ImageUploader)
                    {
                        var sampleImageUploader = new SampleImageUploader(folder, _appSettings, _restApiClient);
                        await sampleImageUploader.ProcessImages();
                        continue;
                    }

                    var files = Directory.GetFiles(folder);

                    if (files.Count() > 0) anyFileInQueue = true;

                    foreach (var file in files)
                    {
                        //try
                        //{
                        theFile = file;

                        cancelToken.ThrowIfCancellationRequested();
                        if (!File.Exists(file))
                            throw new RawDataFileException("File does not exist.");

                        var fileExtension = Path.GetExtension(file);
                        if (!_appSettings.RawDataFilesAllowedExt.Any(s => s.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
                            throw new RawDataFileException($"{file} is not a 'txt' file or 'xls' file.");

                        Console.WriteLine($"    Uploading file: {file}");

                        var fileContent = File.ReadAllText(file, Encoding.ASCII);
                        var fileInfo = new FileInfo(file);

                        var dictionaryList = new ListDictionary();
                        dictionaryList.Add("FilePath", file);
                        dictionaryList.Add("FileExtension", fileExtension);
                        dictionaryList.Add("InstrumentTypeId", instrumentType.Id);
                        dictionaryList.Add("FileText", fileContent);
                        dictionaryList.Add("InstrumentFileParser", instrumentType.InstrumentFileParser);
                        dictionaryList.Add("FileCreationTime", fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"));

                        var apiResponse = new GenericApiResponse<bool>();

                        if (instrumentType.InstrumentFileParser == InstrumentFileParserType.MoistureOven)
                        {
                            var fileBytes = File.ReadAllBytes(file);
                            apiResponse = await _restApiClient.PostFormData<bool>("ParseExcelDataFile", fileBytes, fileInfo.Name, dictionaryList);
                        }
                        else
                        {
                            apiResponse = await _restApiClient.PostFormData<bool>("ParseRawDataFile", Array.Empty<byte>(), fileInfo.Name, dictionaryList);
                        }

                        if (apiResponse.Success && apiResponse.Result)
                        {
                            MoveFileToQCFolder(folder, theFile);
                        }
                        else if (!apiResponse.Success)
                        {
                            MoveFileToProblemFolderWithMessage(folder, theFile, apiResponse.Message);
                        }

                        if (File.Exists(file)) File.Delete(file);
                    }
                }
                catch (Exception ex)
                {
                    WriteGeneralErrorMessage(_appSettings.InstrumentFileBaseFolder, ex);
                }
            }

            if (anyFileInQueue) instrumentTypes = (await _restApiClient.Get<InstrumentTypeDto[]>("GetInstrumentTypes")).Result;

            Console.WriteLine($"------------------- Instrument File Scan Complete ----------------------");
        }

        catch (Exception ex)
        {
            WriteGeneralErrorMessage(_appSettings.InstrumentFileBaseFolder, ex);
            throw;
        }
    }

    private void WriteGeneralErrorMessage(string baseInstrumentFileFolder, Exception exception)
    {
        var fileFolder = Path.GetDirectoryName(baseInstrumentFileFolder);
        if (!Directory.Exists(fileFolder)) return;

        var problemFolder = Path.Combine(baseInstrumentFileFolder, "FileParsingProblem");
        if (!Directory.Exists(problemFolder))
            Directory.CreateDirectory(problemFolder);

        var filePath = Path.Combine(problemFolder, $"ParsingError {DateTime.Now.ToString("yyyy_MM_dd HH.mm.ss.ffff").Replace(":", "_")}.txt");

        File.WriteAllText(filePath, exception.ToString());
    }


    private void MoveFileToProblemFolderWithMessage(string dataUnc, string theFile, string errorMessage)
    {
        var fileFolder = Path.GetDirectoryName(dataUnc);
        if (!Directory.Exists(fileFolder)) return;

        var problemFolder = Path.Combine(dataUnc, _problemFolder);
        var fileName = Path.GetFileName(theFile);
        var destinationFileName = Path.Combine(problemFolder, fileName);
        if (!Directory.Exists(problemFolder))
            Directory.CreateDirectory(problemFolder);

        File.Move(theFile, destinationFileName, true);

        var errorFileName = fileName + ".error";
        var errorFilePath = Path.Combine(problemFolder, errorFileName);
        var timeStampedErrormessage = $" {Environment.NewLine} {DateTime.Now} {errorMessage}";
        File.AppendAllText(errorFilePath, timeStampedErrormessage);
    }

    private void MoveFileToQCFolder(string dataUnc, string theFile)
    {
        var fileFolder = Path.GetDirectoryName(dataUnc);
        if (!Directory.Exists(fileFolder)) return;

        var problemFolder = Path.Combine(dataUnc, _qcFileFolder);
        var fileName = Path.GetFileName(theFile);
        var destinationFileName = Path.Combine(problemFolder, fileName);
        if (!Directory.Exists(problemFolder))
            Directory.CreateDirectory(problemFolder);

        File.Move(theFile, destinationFileName, true);
    }
}