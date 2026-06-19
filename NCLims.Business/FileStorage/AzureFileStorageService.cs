using System;
using System.IO;
using System.Linq;
using Azure.Storage;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azure.Storage.Sas;

namespace NCLims.Business.FileStorage;

public interface IFileStorageService
{
    Models.FileStorage SaveFile(string dirName, string fileName, byte[] fileToUpload, bool storeWithGivenFilename = false);
    string GetFileUri(Models.FileStorage fileStorage);
    void DeleteFile(Models.FileStorage fileStorage);
    byte[] GetFile(Models.FileStorage fileStorage);
}
public class FileStorageConfiguration
{
    public string LocalFolderPath { get; set; }
    public AzureConfiguration Azure { get; set; }
}
public class AzureConfiguration
{
    public string ConnectionString { get; set; }
    public string ShareName { get; set; }
}

public class AzureFileStorageFolder
{
    public string ClientLogoFolder { get; set; }
    public string SampleFolder { get; set; }
    public string SampleReportFolder { get; set; }
    public string RawDataFileFolder { get; set; }
    public string ManifestReportFolder { get; set; }
    public string LabDocumentsFolder { get; set; }
}

public class AzureFileStorageService : IFileStorageService
{
    private readonly ShareClient _shareClient;
    private readonly FileStorageConfiguration _fileStorageConfiguration;
    private readonly string _accountKey;

 
    public AzureFileStorageService(FileStorageConfiguration fileStorageConfiguration)
    {
        _fileStorageConfiguration = fileStorageConfiguration;
        _shareClient = new ShareClient(_fileStorageConfiguration.Azure.ConnectionString, _fileStorageConfiguration.Azure.ShareName);

        _accountKey = null;
        var connectionFields =
            _fileStorageConfiguration.Azure.ConnectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var keyField = connectionFields.SingleOrDefault(f => f.Contains("AccountKey"));
        var posOfSeparator = keyField.IndexOf('=');

        if (posOfSeparator < 2) return;

        var posAfterSeparator = posOfSeparator + 1;
        var lengthOfKey = keyField.Length - posAfterSeparator;
        _accountKey = keyField.Substring(posAfterSeparator, lengthOfKey);
        _accountKey = _accountKey.Trim();
    }

        
    protected ShareDirectoryClient GetDirectoryCreateIfNotExistsAsync(string dir)
    {
        if (!_shareClient.Exists())
            throw new InvalidOperationException($"File Share {_shareClient.Name} does not exist.");

        var folders = dir.Split(Path.DirectorySeparatorChar);
        var directory = _shareClient.GetDirectoryClient(folders[0]);
        directory.CreateIfNotExists();

        foreach (var folder in folders.Skip(1))
        {
            var subDirectory = directory.GetSubdirectoryClient(folder);
            if (!subDirectory.Exists())
                directory.CreateSubdirectory(folder);
            directory = subDirectory;
        }

        return directory;
    }

    protected ShareDirectoryClient GetDirectory(string dir)
    {
        if (!_shareClient.Exists())
            throw new InvalidOperationException($"File Share {_shareClient.Name} does not exist.");

        var folders = dir.Split(Path.DirectorySeparatorChar);
        var directory = _shareClient.GetDirectoryClient(folders[0]);
        if (!directory.Exists()) return null;

        foreach (var folder in folders.Skip(1))
        {
            var subDirectory = directory.GetSubdirectoryClient(folder);
            if (!subDirectory.Exists()) return null;
            directory = subDirectory;
        }

        return directory;
    }

    public Models.FileStorage SaveFile(string dirName, string fileName, byte[] fileToUpload, bool storeWithGivenFileName = false)
    {
        var extension = Path.GetExtension(fileName);
        var newFileName = Guid.NewGuid() + extension;
        // Get a reference to a directory and create it
        var directory = GetDirectoryCreateIfNotExistsAsync(dirName);

        var storedFileName = storeWithGivenFileName ? fileName : newFileName;
        // Get a reference to a file and upload it
        var file = directory.GetFileClient(storedFileName);

        using (Stream stream = new MemoryStream(fileToUpload))
        {
            file.Create(stream.Length);
            file.Upload(stream);
        }
        return new Models.FileStorage() { FileName = fileName, NewFileName = storedFileName, FolderPath = dirName, FileCreatedOn = DateTime.UtcNow };
    }

    public byte[] GetFile(Models.FileStorage fileStorage)
    {
        if (fileStorage == null) return null;
        var directory = GetDirectory(fileStorage.FolderPath);
        if (directory is null) return null;
        // Get a reference to a file named "sample-file" in directory "sample-dir"

        var file = directory.GetFileClient(fileStorage.NewFileName);
        if (!file.Exists()) return null;

        // Download the file
        using ShareFileDownloadInfo download = file.Download();
        using var ms = new MemoryStream();
        download.Content.CopyTo(ms);
        return ms.ToArray();
    }

    public string GetFileUri(Models.FileStorage fileStorage)
    {
        var directory = _shareClient.GetDirectoryClient(fileStorage.FolderPath);
        var file = directory.GetFileClient(fileStorage.NewFileName);
        if (!file.Exists())
        {
            return "";
        }
        var fileSAS = new ShareSasBuilder()
        {
            ShareName = _fileStorageConfiguration.Azure.ShareName,
            FilePath = fileStorage.FolderPath + "/" + fileStorage.NewFileName,

            // Specify an Azure file resource
            Resource = "f",

            // Expires in 24 hours
            ExpiresOn = DateTime.Now.AddHours(1)
        };

        // Set the permissions for the SAS
        fileSAS.SetPermissions(ShareAccountSasPermissions.Read);

        // Create a SharedKeyCredential that we can use to sign the SAS token
        var credential = new StorageSharedKeyCredential(_shareClient.AccountName, _accountKey);

        // Build a SAS URI
        var fileSasUri = new UriBuilder($"https://{_shareClient.AccountName}.file.core.windows.net/{fileSAS.ShareName}/{fileSAS.FilePath}");
        fileSasUri.Query = fileSAS.ToSasQueryParameters(credential).ToString();

        // Return the URI
        return fileSasUri.Uri.ToString();
    }

    public void DeleteFile(Models.FileStorage fileStorage)
    {
        // Get a reference to a directory named "sample-dir"
        var directory = _shareClient.GetDirectoryClient(fileStorage.FolderPath);

        if (!directory.Exists()) return;
        var file = directory.GetFileClient(fileStorage.NewFileName);

        file.DeleteIfExists();
    }
}