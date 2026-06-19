using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Utilities
{
    public static class HashKeyGenerator
    {
        public static string GenerateUniqueKey(int randomLength = 24)
        {
            // Generate cryptographically secure random bytes using RandomNumberGenerator
            byte[] randomBytes = new byte[randomLength];
            RandomNumberGenerator.Fill(randomBytes);

            // Convert to Base64 and make it URL-safe
            string randomPart = Convert.ToBase64String(randomBytes)
                .Replace('+', 'A')  // Replace '+' for URL safety
                .Replace('/', 'B')  // Replace '/' for URL safety
                .Replace("=", "");  // Remove padding '='

            // Get the current UTC timestamp in ticks
            string timestampPart = DateTime.UtcNow.Ticks.ToString();

            // Interleave random part and timestamp part
            string interleavedKey = InterleaveStrings(randomPart, timestampPart);

            return interleavedKey;
        }

        private static string InterleaveStrings(string str1, string str2)
        {
            var result = new StringBuilder();
            int maxLength = Math.Max(str1.Length, str2.Length);

            // Interleave characters from both strings
            for (int i = 0; i < maxLength; i++)
            {
                if (i < str1.Length)
                    result.Append(str1[i]);

                if (i < str2.Length)
                    result.Append(str2[i]);
            }

            return result.ToString();
        }
    }

}
