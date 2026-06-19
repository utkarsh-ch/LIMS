using System;
using System.IO;
using Ardalis.GuardClauses;

namespace NCLims.Business.FileStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly FileStorageConfiguration _fileStorageConfiguration;

    public LocalFileStorageService(FileStorageConfiguration fileStorageConfiguration)
    {
        _fileStorageConfiguration = fileStorageConfiguration;
    }

 protected void CreateDirectoryIfNotExists(string dir)
    {
        var folders = dir.Split(Path.DirectorySeparatorChar);
        var path = _fileStorageConfiguration.LocalFolderPath;
        if (!Directory.Exists(path))
            throw new DirectoryNotFoundException(path);

        foreach (var t in folders)
        {
            path = Path.Combine(path, t);
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }
    }
        
    public Models.FileStorage SaveFile(string subDirectory, string fileName, byte[] fileToUpload, bool storeWithGivenFilename = false)
    {
        ValidateFileStorageConfiguration();
        Guard.Against.NullOrWhiteSpace(subDirectory, nameof(subDirectory));
        Guard.Against.Null(fileToUpload, nameof(fileToUpload));

        var newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
        CreateDirectoryIfNotExists(subDirectory);

        var storageFileName = storeWithGivenFilename ? fileName : newFileName;

        var filePath = Path.Combine(_fileStorageConfiguration.LocalFolderPath, subDirectory, storageFileName);
        File.WriteAllBytes(filePath, fileToUpload);
        return new Models.FileStorage() { FileName = fileName, NewFileName = storageFileName, FolderPath = subDirectory, FileCreatedOn = DateTime.UtcNow };
    }

    protected void ValidateFileStorageConfiguration()
    {
        Guard.Against.Null(_fileStorageConfiguration, nameof(_fileStorageConfiguration));
        Guard.Against.NullOrWhiteSpace(_fileStorageConfiguration.LocalFolderPath,
            nameof(_fileStorageConfiguration.LocalFolderPath));
        Guard.Against.Empty(_fileStorageConfiguration.LocalFolderPath,
            nameof(_fileStorageConfiguration.LocalFolderPath));
    }

    public byte[] GetFile(Models.FileStorage fileStorage)
    {
        ValidateFileStorageConfiguration();
        if (fileStorage is null) return null;
        var filePath = Path.Combine(_fileStorageConfiguration.LocalFolderPath, fileStorage.FolderPath, fileStorage.NewFileName);
        if (!File.Exists(filePath)) return null;
            
        var fileContents = File.ReadAllBytes(filePath);
        return fileContents;
    }

    public string GetFileUri(Models.FileStorage fileStorage)
    {
        return string.Empty; // Called only from development; prevents error when calling Client Edit Modal
        //var filePath = Path.Combine(_fileStorageConfiguration.LocalFolderPath, fileStorage.FolderPath, fileStorage.NewFileName);
        //return File.Exists(filePath) ? filePath : "";
    }

    public void DeleteFile(Models.FileStorage fileStorage)
    {
        var filePath = Path.Combine(_fileStorageConfiguration.LocalFolderPath, fileStorage.FolderPath, fileStorage.NewFileName);
        if (!File.Exists(filePath)) return;
        File.Delete(filePath);
    }
}