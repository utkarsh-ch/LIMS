using System;

namespace NCLims.Models;

public class RawDataFileException : Exception
{
    public int RawDataFileId { get; set; }
    public string FileName { get; set; }
    public RawDataFileException(string message, int rawDataFileId = 0, string fileName = null)
        : base(message)
    {
        RawDataFileId = rawDataFileId;
        FileName = fileName;
    }
}