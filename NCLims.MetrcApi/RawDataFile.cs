using System.IO;
using System.IO.Compression;
using System.Text;

namespace NCLims.MetrcApi
{
    public static class RawDataFile
    {
        /// <summary>
        /// Decompresses GZip compressed byte array to string
        /// </summary>
        /// <param name="compressedData">Compressed byte array</param>
        /// <returns>Decompressed string</returns>
        public static string Decompress(byte[] compressedData)
        {
            if (compressedData == null || compressedData.Length == 0)
                return string.Empty;

            // Try to decompress as GZip first
            try
            {
                using (var compressedStream = new MemoryStream(compressedData))
                using (var decompressedStream = new MemoryStream())
                using (var gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
                {
                    gzipStream.CopyTo(decompressedStream);
                    return Encoding.UTF8.GetString(decompressedStream.ToArray());
                }
            }
            catch
            {
                // If decompression fails, assume it's already plain text
                return Encoding.UTF8.GetString(compressedData);
            }
        }
    }
}
