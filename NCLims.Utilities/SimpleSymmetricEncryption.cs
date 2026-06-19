using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Ardalis.GuardClauses;

namespace NCLims.Utilities;

public static class SimpleSymmetricEncryption
{
    private static readonly byte[] _key = { 201, 80, 17, 85, 200, 186, 229, 15, 23, 46, 16, 77, 178, 197, 194, 164 };
    private static readonly byte[] _iv = { 49, 83, 3, 20, 215, 242, 254, 228, 8, 224, 88, 161, 190, 248, 186, 167 };
        
    public static async Task<string> Decrypt(string encryptedMessage)
    {
        Guard.Against.NullOrWhiteSpace(encryptedMessage, nameof(encryptedMessage));

        try
        {
            var array = Convert.FromBase64String(encryptedMessage);

            var messageAsBytes = await Process(array, true);

            var message = Encoding.ASCII.GetString(messageAsBytes);

            return message;
        }
        catch (Exception ex)
        {
            throw;
        }
    } 
        
    public static async Task<string> Encrypt(string message)
    {
        Guard.Against.NullOrWhiteSpace(message, nameof(message));

        try
        {
            var array = Encoding.ASCII.GetBytes(message);

            var encryptedMessageAsBytes = await Process(array);

            var encryptedMessage = Convert.ToBase64String(encryptedMessageAsBytes);

            return encryptedMessage;
        }
        catch (Exception)
        {
            throw;
        }
    }

    private static Task<byte[]> Process(byte[] input, bool decrypt = false)
    {
        byte[] output = null;

        using var aes = Aes.Create();
        if (aes is null) throw new NullReferenceException($"{nameof(aes)}");

        aes.BlockSize = 128;
        aes.IV = _key;
        aes.KeySize = 256;
        aes.Key = _iv; 
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        if (decrypt)
        {
            using var transformer = aes.CreateDecryptor();
            output = transformer.TransformFinalBlock(input, 0, input.Length);
        }
        else
        {
            using var transformer = aes.CreateEncryptor();
            output = transformer.TransformFinalBlock(input, 0, input.Length);
        }

        return Task.FromResult(output);
    }
}