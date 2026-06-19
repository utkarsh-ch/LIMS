using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using NCLims.Business.FileStorage;
using Xunit;

namespace NCLims.BusinessTests.FileStorage;

public class AzureFileStorageTests
{
 
    // Happy Path
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFile_WritesReadsAndFiles()
    {
        // Arrange
        var fixture = new Fixture();
        var subDirectory = @$"deleteMe\{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            Azure = new AzureConfiguration
            {
                ConnectionString = "DefaultEndpointsProtocol=https;AccountName=nclimsqafiles;AccountKey=7EP874Jfbar3UYRx6B6t8cwUMAV0zFTzqyI4hOU3lyxPCP0ji9sZOig48BLcDrDnv3e07AZ+nNzszcqnP+3kuA==;EndpointSuffix=core.windows.net",
                ShareName = "allnonproduction"
            }
        };
        
        var sut = new AzureFileStorageService(fileStorageConfiguration);

        var expectedFileContents = fixture.Create<byte[]>();
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents);

//            fileStorage.FolderPath = "bogusssss";

        // Act
        var retrievedFile = sut.GetFile(fileStorage);

        // Assert
        retrievedFile.Should().BeEquivalentTo(expectedFileContents, "we should have written the file.");

        // Cleanup
        sut.DeleteFile(fileStorage);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFile_WritesReadsFilesWithGivenFilename()
    {
        // Arrange
        var fixture = new Fixture();
        var subDirectory = @$"deleteMe\{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            Azure = new AzureConfiguration
            {
                ConnectionString = "DefaultEndpointsProtocol=https;AccountName=nclimsqafiles;AccountKey=7EP874Jfbar3UYRx6B6t8cwUMAV0zFTzqyI4hOU3lyxPCP0ji9sZOig48BLcDrDnv3e07AZ+nNzszcqnP+3kuA==;EndpointSuffix=core.windows.net",
                ShareName = "allnonproduction"
            }
        };

        var sut = new AzureFileStorageService(fileStorageConfiguration);

        var expectedFileContents = fixture.Create<byte[]>();
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents, true);

        //            fileStorage.FolderPath = "bogusssss";

        // Act
        var retrievedFile = sut.GetFile(fileStorage);

        // Assert
        retrievedFile.Should().BeEquivalentTo(expectedFileContents, "we should have written the file.");

        // Cleanup
        sut.DeleteFile(fileStorage);
    }


    // Happy Path
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFile_ReturnsNullIfFolderNotExists()
    {
        // Arrange
        var fixture = new Fixture();
        var subDirectory = @$"deleteMe\{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            Azure = new AzureConfiguration
            {
                ConnectionString = "DefaultEndpointsProtocol=https;AccountName=nclimsqafiles;AccountKey=7EP874Jfbar3UYRx6B6t8cwUMAV0zFTzqyI4hOU3lyxPCP0ji9sZOig48BLcDrDnv3e07AZ+nNzszcqnP+3kuA==;EndpointSuffix=core.windows.net",
                ShareName = "allnonproduction"
            }
        };

        var sut = new AzureFileStorageService(fileStorageConfiguration);

        var expectedFileContents = fixture.Create<byte[]>();
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents); 
            
            
        fileStorage.FolderPath = fixture.Create<string>();  // bogus up the path

        // Act
        var retrievedFile = sut.GetFile(fileStorage);

        // Assert
        retrievedFile.Should().BeNull();

        // Cleanup
        fileStorage.FolderPath = subDirectory;
        sut.DeleteFile(fileStorage);
    }


    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFile_ReturnsNullForMissingFile()
    {
        // Arrange
        var fixture = new Fixture();
        var subDirectory = @$"deleteMe\{fixture.Create<string>()}";
        var fileName = fixture.Create<string>();
        var extension = fixture.Create<string>();
        var fileNameWithExtension = $"{fileName}.{extension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            Azure = new AzureConfiguration
            {
                ConnectionString =
                    "DefaultEndpointsProtocol=https;AccountName=nclimsqafiles;AccountKey=7EP874Jfbar3UYRx6B6t8cwUMAV0zFTzqyI4hOU3lyxPCP0ji9sZOig48BLcDrDnv3e07AZ+nNzszcqnP+3kuA==;EndpointSuffix=core.windows.net",
                ShareName = "allnonproduction"
            }
        };

        var sut = new AzureFileStorageService(fileStorageConfiguration);

        var fileStorage = new Models.FileStorage
        {
            FolderPath = subDirectory,
            FileName = fileNameWithExtension
        };

        // Act
        var retrievedFile = sut.GetFile(fileStorage);

        // Assert
        retrievedFile.Should().BeNull();
    }
}