using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NCLims.Models;
using NCLims.Models.DTOs;
using NCLims.Utilities;
using Serilog;

namespace NCLims.DataAcquisitionService;

public class SampleImageUploader
{
    private readonly string _folderName;
    private readonly MyAppSettings _appSettings;
    //private readonly NCLimsContext _ctx;
    private string _problemFolder = "ProblemFiles";
    private RestApiClient _restApiClient;

    public SampleImageUploader(
        string folderName,
        MyAppSettings appSettings,
        RestApiClient restApiClient)
    {
        _folderName = folderName;
        _appSettings = appSettings;
        _restApiClient = restApiClient;
        //_ctx = ctx;
    }

    public async Task ProcessImages()
    {
        var fileNames = Directory.GetFiles(_folderName);

        Log.Information("Polling for Image files");

        foreach (var fileName in fileNames)
        {
            //try
            //{
            var fileExtension = Path.GetExtension(fileName);
            if (!_appSettings.SampleImagesAllowedExt.Any(s => s.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
                throw new RawDataFileException($"{fileName} is not a 'jpg' file.");

            Console.WriteLine($"    Uploading file: {fileName}");
            if (!File.Exists(fileName))
                throw new RawDataFileException("File does not exist.");

            var fileContent = await File.ReadAllBytesAsync(fileName);
            if (fileContent.Length == 0)
                throw new RawDataFileException($"Sample image of filename {fileName} has no content.");

            var sampleFileStorage = new SampleFileStorageDto() { FileName = fileName, FileContent = fileContent };
            var apiResponse = await _restApiClient.Post<SampleFileStorageDto, bool>("SaveSampleImage", sampleFileStorage);
            if (apiResponse.Success && File.Exists(fileName))
            {
                File.Delete(fileName);
            }
            else
            {
                MoveFileToProblemFolderWithMessage(_folderName, fileName, apiResponse.Message);
            }
            //if (File.Exists(fileName)) File.Delete(fileName);
            //}
            //catch (Exception rex)
            //{
            //    MoveFileToProblemFolderWithMessage(_folderName, fileName, rex.Message);
            //}
        }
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
        File.AppendAllText(errorFilePath, errorMessage);
    }

}