using System;
using System.IO;
using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using NCLims.Business.FileStorage;
using Xunit;

namespace NCLims.BusinessTests.FileStorage;

public class LocalFileStorageTests
{
    // Happy Path
    [Fact] 
    [Trait("Category", "Unit")] 
    public async Task SaveFile_CreatesSubFoldersAndStoresFile()
    {
        // Arrange
        var fixture = new Fixture();
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };
        var sut = new LocalFileStorageService(fileStorageConfiguration);

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var expectedFileContents = fixture.Create<byte[]>();

        // Act
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents);

        // Assert
        var fileFolder = Path.Combine(baseDirectory, subDirectory);
        var filePath = Path.Combine(fileFolder, fileStorage.NewFileName);
        var retrievedFile = File.ReadAllBytes(filePath);
        retrievedFile.Should().BeEquivalentTo(expectedFileContents, "we should have written the file and retrieved it.");

        // Cleanup
        Directory.Delete(fileFolder, true);
        Directory.Exists(fileFolder).Should().BeFalse("we should have cleaned up the folder.");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_CreatesSubFoldersAndStoresFileWithGivenFilename()
    {
        // Arrange
        var fixture = new Fixture();
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };
        var sut = new LocalFileStorageService(fileStorageConfiguration);

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var expectedFileContents = fixture.Create<byte[]>();

        // Act
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents, true);

        // Assert
        var fileFolder = Path.Combine(baseDirectory, subDirectory);
        var filePath = Path.Combine(fileFolder, fileStorage.NewFileName);
        var retrievedFile = File.ReadAllBytes(filePath);
        retrievedFile.Should().BeEquivalentTo(expectedFileContents, "we should have written the file and retrieved it.");

        // Cleanup
        Directory.Delete(fileFolder, true);
        Directory.Exists(fileFolder).Should().BeFalse("we should have cleaned up the folder.");
    }


    // Happy Path
    [Fact] 
    [Trait("Category", "Unit")] 
    public async Task GetFile_ReadsFiles()
    {
        // Arrange
        var fixture = new Fixture();
        var baseDirectory = Directory.GetCurrentDirectory();
        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };
        var sut = new LocalFileStorageService(fileStorageConfiguration);

        var expectedFileContents = fixture.Create<byte[]>();
        var fileStorage = sut.SaveFile(subDirectory, oldFileNameWithExtension, expectedFileContents);

        // Act
        var retrievedFile = sut.GetFile(fileStorage);

        // Assert
        retrievedFile.Should().BeEquivalentTo(expectedFileContents, "we should have written the file.");

        // Cleanup
        var fullPath = Path.Combine(baseDirectory, subDirectory);
        Directory.Delete(fullPath, true);
        Directory.Exists(fullPath).Should().BeFalse("we should have cleaned up the folder.");
    }

    #region Input Validation

    [Fact] 
    [Trait("Category", "Unit")] 
    public async Task SaveFile_ThrowsIfNullFileStorageConfiguration()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var sut = new LocalFileStorageService(fileStorageConfiguration: null);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentNullException>()
            .Where(e => 
                e.Message.Contains("null")
                && e.Message.Contains("_fileStorageConfiguration"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_DoesNotRequireAzureConfiguration()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };
        var sut = new LocalFileStorageService(fileStorageConfiguration);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().NotThrow<Exception>();
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfNullBaseFolder()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = null,
            Azure = null
        };

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentNullException>()
            .Where(e =>
                e.Message.Contains("null")
                && e.Message.Contains("LocalFolderPath"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfBaseFolderIsEmpty()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = string.Empty,
            Azure = null
        };

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentException>()
            .Where(e =>
                e.Message.Contains("empty")
                && e.Message.Contains("LocalFolderPath"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfBaseFolderIsWhiteSpace()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = " ",
            Azure = null
        };

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentException>()
            .Where(e =>
                e.Message.Contains("empty")
                && e.Message.Contains("LocalFolderPath"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfSunDirectoryIsNull()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };

        string nullSubDirectory = null;

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(nullSubDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentNullException>()
            .Where(e =>
                e.Message.Contains("null")
                && e.Message.Contains("subDirectory"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfSubDirectoryIsEmpty()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };

        var emptySubDirectory = string.Empty;

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(emptySubDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentException>()
            .Where(e =>
                e.Message.Contains("empty")
                && e.Message.Contains("subDirectory"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfSubDirectoryIsWhitespace()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };

        var whiteSpaceSubDirectory = "  ";

        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(whiteSpaceSubDirectory, oldFileNameWithExtension, fileContents);

        // Act and Assert
        act.Should().Throw<ArgumentException>()
            .Where(e =>
                e.Message.Contains("empty")
                && e.Message.Contains("subDirectory"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveFile_ThrowsIfFileIsNull()
    {
        // Arrange
        var fixture = new Fixture();

        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var fileContents = fixture.Create<byte[]>();
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";
        var baseDirectory = Directory.GetCurrentDirectory();
        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };

        byte[] nullFileContents = null;
        var sut = new LocalFileStorageService(fileStorageConfiguration: fileStorageConfiguration);
        Action act = () => sut.SaveFile(subDirectory, oldFileNameWithExtension, nullFileContents);

        // Act and Assert
        act.Should().Throw<ArgumentNullException>()
            .Where(e =>
                e.Message.Contains("null")
                && e.Message.Contains("fileToUpload"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFile_ThrowsIfFileStorageIsNull()
    {
        // Arrange
        var fixture = new Fixture();
        var baseDirectory = Directory.GetCurrentDirectory();
        var subDirectory = $"deleteMe-{fixture.Create<string>()}";
        var oldFileName = fixture.Create<string>();
        var oldExtension = fixture.Create<string>();
        var oldFileNameWithExtension = $"{oldFileName}.{oldExtension}";

        var fileStorageConfiguration = new FileStorageConfiguration
        {
            LocalFolderPath = baseDirectory,
            Azure = null
        };
        var sut = new LocalFileStorageService(fileStorageConfiguration);

        Models.FileStorage fileStorage = null;
        Action act = () => sut.GetFile(fileStorage);

        // Act and Assert

            
    }

    #endregion
}