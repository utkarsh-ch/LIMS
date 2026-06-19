using NCLims.Models.Lims6000.LabAssets;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

/// <summary>
/// Response model for lab documents
/// Represents document folders and their associated documents
/// </summary>
public class LabDocumentRs
{
    /// <summary>
    /// Unique identifier for the document
    /// </summary>
    public int LabDocumentId { get; set; }

    /// <summary>
    /// Name of the document
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Folder name for organization
    /// </summary>
    public string Folder { get; set; }

    /// <summary>
    /// Document type category
    /// </summary>
    public string DocumentType { get; set; }

    /// <summary>
    /// Document format type
    /// </summary>
    public string DocFormatType { get; set; }

    /// <summary>
    /// Type of entity this document belongs to
    /// </summary>
    public string EntityType { get; set; }

    /// <summary>
    /// ID of the entity this document belongs to
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Name of the bound entity
    /// </summary>
    public string EntityName { get; set; }

    /// <summary>
    /// Whether the document is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Lab ID for context
    /// </summary>
    public int LabId { get; set; }

    /// <summary>
    /// Document versions with file information
    /// </summary>
    public List<LabDocumentVersionRs> Versions { get; set; } = new();

    /// <summary>
    /// Creates document response from LabAssetLabDocument
    /// </summary>
    public static LabDocumentRs FromLabAssetDocument(LabAssetLabDocument document)
    {
        return new LabDocumentRs
        {
            LabDocumentId = document.Id,
            Name = document.Name,
            Folder = document.Folder,
            DocumentType = document.DocumentType,
            DocFormatType = document.DocFormatType.ToString(),
            EntityType = "LabAsset",
            EntityId = document.LabAssetId,
            EntityName = document.LabAsset?.NCTLId,
            Active = document.Active,
            LabId = document.LabId,
            Versions = document.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        };
    }

    /// <summary>
    /// Creates document response from LabAssetTypeLabDocument
    /// </summary>
    public static LabDocumentRs FromLabAssetTypeDocument(LabAssetTypeLabDocument document)
    {
        return new LabDocumentRs
        {
            LabDocumentId = document.Id,
            Name = document.Name,
            Folder = document.Folder,
            DocumentType = document.DocumentType,
            DocFormatType = document.DocFormatType.ToString(),
            EntityType = "LabAssetType",
            EntityId = document.LabAssetTypeId,
            EntityName = document.LabAssetType?.Category,
            Active = document.Active,
            LabId = document.LabId,
            Versions = document.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        };
    }

    /// <summary>
    /// Creates document response from InstrumentTypeLabDocument
    /// </summary>
    public static LabDocumentRs FromInstrumentTypeDocument(InstrumentTypeLabDocument document)
    {
        return new LabDocumentRs
        {
            LabDocumentId = document.Id,
            Name = document.Name,
            Folder = document.Folder,
            DocumentType = document.DocumentType,
            DocFormatType = document.DocFormatType.ToString(),
            EntityType = "InstrumentType",
            EntityId = document.InstrumentTypeId,
            EntityName = document.InstrumentType?.Name,
            Active = document.Active,
            LabId = document.LabId,
            Versions = document.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        };
    }

    /// <summary>
    /// Creates document response from InstrumentLabDocument
    /// </summary>
    public static LabDocumentRs FromInstrumentDocument(InstrumentLabDocument document)
    {
        return new LabDocumentRs
        {
            LabDocumentId = document.Id,
            Name = document.Name,
            Folder = document.Folder,
            DocumentType = document.DocumentType,
            DocFormatType = document.DocFormatType.ToString(),
            EntityType = "Instrument",
            EntityId = document.InstrumentId,
            EntityName = document.Instrument?.Name,
            Active = document.Active,
            LabId = document.LabId,
            Versions = document.Versions?.Select(LabDocumentVersionRs.FromLabDocumentVersion).ToList() ?? new()
        };
    }
}

/// <summary>
/// Response model for document versions with file information
/// </summary>
public class LabDocumentVersionRs
{
    /// <summary>
    /// Version identifier
    /// </summary>
    public int LabDocumentVersionId { get; set; }

    /// <summary>
    /// Parent document ID
    /// </summary>
    public int LabDocumentId { get; set; }

    /// <summary>
    /// Version string
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Effective date of this version
    /// </summary>
    public DateTime EffectiveOn { get; set; }

    /// <summary>
    /// File storage ID for download
    /// </summary>
    public int FileStorageId { get; set; }

    /// <summary>
    /// Whether this version is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Original filename
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Creates version response from LabDocumentVersion
    /// </summary>
    public static LabDocumentVersionRs FromLabDocumentVersion(LabDocumentVersion version)
    {
        return new LabDocumentVersionRs
        {
            LabDocumentVersionId = version.Id,
            LabDocumentId = version.LabDocumentId,
            Version = version.Version,
            EffectiveOn = DateTime.Parse(version.EffectiveOn.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")),
            FileStorageId = version.FileStorage?.Id ?? 0,
            Active = version.Active,
            FileName = version.FileStorage?.FileName ?? "",
            FileSize = 0 // FileStorage doesn't have size property
        };
    }
}

/// <summary>
/// Request model for uploading documents
/// </summary>
public class DocumentUploadRequest
{
    /// <summary>
    /// Type of entity (LabAsset, LabAssetType, etc.)
    /// </summary>
    public string EntityType { get; set; }

    /// <summary>
    /// ID of the entity
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Folder name for organization
    /// </summary>
    public string Folder { get; set; }

    /// <summary>
    /// Document type category
    /// </summary>
    public string DocumentType { get; set; }

    /// <summary>
    /// Document name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Version string
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Effective date
    /// </summary>
    public string EffectiveOn { get; set; }

    /// <summary>
    /// File content as base64
    /// </summary>
    public string FileContent { get; set; }

    /// <summary>
    /// Original filename
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// Lab ID for context
    /// </summary>
    public int LabId { get; set; }
}

/// <summary>
/// Request model for creating document folders
/// </summary>
public class CreateFolderRequest
{
    /// <summary>
    /// Type of entity (LabAsset, LabAssetType, etc.)
    /// </summary>
    public string EntityType { get; set; }

    /// <summary>
    /// ID of the entity
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Folder name
    /// </summary>
    public string FolderName { get; set; }

    /// <summary>
    /// Document type category
    /// </summary>
    public string DocumentType { get; set; }
}

/// <summary>
/// Request model for updating document effective dates
/// </summary>
public class UpdateEffectiveDateRequest
{
    /// <summary>
    /// Document version ID
    /// </summary>
    public int LabDocumentVersionId { get; set; }

    /// <summary>
    /// New effective date
    /// </summary>
    public string EffectiveOn { get; set; }
}

/// <summary>
/// Response model for file downloads
/// </summary>
public class FileDownloadResponse
{
    /// <summary>
    /// File content as byte array
    /// </summary>
    public byte[] Content { get; set; }

    /// <summary>
    /// Content type for HTTP response
    /// </summary>
    public string ContentType { get; set; }

    /// <summary>
    /// Original filename
    /// </summary>
    public string FileName { get; set; }
}