using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace NCLims.NewBatchTests
{
    public class ResourceInstrumentTestFileService
    {
        public string[] ResourceDirectory()
        {
            var filenames = Assembly.GetExecutingAssembly().GetManifestResourceNames();
            return filenames;
        }

        public string ReadTextFileFromResource(string fileName)
        {
            var strippedFilename = fileName.Replace("NCLims.NewBatchTests.InstrumentFiles.", "");
            var resourcePath = $"InstrumentFiles.{strippedFilename}";

            using var stream = Assembly.GetExecutingAssembly().GetEmbeddedResourceStream(resourcePath);
            var textReader = new StreamReader(stream);
            var fileContents = textReader.ReadToEnd();
            return fileContents;
        }

        public byte[] ReadBytesFileFromResource(string fileName)
        {
            var strippedFilename = fileName.Replace("NCLims.NewBatchTests.InstrumentFiles.", "");
            var resourcePath = $"InstrumentFiles.{strippedFilename}";
            using var stream = Assembly.GetExecutingAssembly().GetEmbeddedResourceStream(resourcePath);
            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }

        public string EditInstrumentFileValue(string fileText, string key, char delimiter, string newValue)
        {
            var reader = new StringReader(fileText);
            var builder = new StringBuilder();
            while (true)
            {
                var line = reader.ReadLine();
                if (line is null) break;

                if (line.StartsWith(key))
                {
                    var fields = line.Split(delimiter, StringSplitOptions.RemoveEmptyEntries);
                    var value = fields[1];
                    line = line.Replace(value, newValue);
                }

                builder.AppendLine(line);
            }
            return builder.ToString();
        }
    }
}
