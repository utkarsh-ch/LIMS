using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace NCLims.Utilities.Tests;

public class SimpleSymmetricEncryptionTests
{
    private readonly string _knownMessage = "Fred";
    private readonly string _knownEncryptedMessage = "9OTnLY8SXLQmrZegOs9b8Q==";

    [Fact]
    public async Task Encrypt_To_Known_Message()
    {
        var resultEncrypt = await SimpleSymmetricEncryption.Encrypt(_knownMessage);

        resultEncrypt.Should().Be(_knownEncryptedMessage);
    }

    [Fact]
    public async Task Encrypt_Message_Does_Not_Match_KnownMessage()
    {
        var resultEncrypt = await SimpleSymmetricEncryption.Encrypt(Guid.NewGuid().ToString());

        resultEncrypt.Should().NotBe(_knownMessage);
    }

    [Fact]
    public async Task Encrypt_Guards_Against_Empty_Message()
    {
        Func<Task> action = async () => await SimpleSymmetricEncryption.Encrypt(string.Empty);

        await action.Should().ThrowExactlyAsync<ArgumentException>().WithMessage("Required input message was empty. (Parameter 'message')");
    }

    [Fact]
    public async Task Encrypt_Guards_Against_Null_Message()
    {
        Func<Task> action = async () => await SimpleSymmetricEncryption.Encrypt(null);

        await action.Should().ThrowExactlyAsync<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'message')");
    }

    [Fact]
    public async Task Decrypt_To_Known_Message()
    {
        var resultDecrypt = await SimpleSymmetricEncryption.Decrypt(_knownEncryptedMessage);

        resultDecrypt.Should().Be(_knownMessage);
    }

    [Fact]
    public async Task Decrypt_Message_Not_Base64_String()
    {
        Func<Task> action = async () => await SimpleSymmetricEncryption.Decrypt("AnotherMessage");

        await action.Should().ThrowExactlyAsync<FormatException>();
    }

    [Fact]
    public async Task Decrypt_Guards_Against_Empty_Message()
    {
        Func<Task> action = async () => await SimpleSymmetricEncryption.Encrypt(string.Empty);

        await action.Should().ThrowExactlyAsync<ArgumentException>().WithMessage("Required input message was empty. (Parameter 'message')");
    }

    [Fact]
    public async Task Decrypt_Guards_Against_Null_Message()
    {
        Func<Task> action = async () => await SimpleSymmetricEncryption.Encrypt(null);

        await action.Should().ThrowExactlyAsync<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'message')");
    }

    [Fact]
    public async Task Encrypt_Decrypt_Returns_Same_Original_Message()
    {
        var testMessage = @"5fvikoewj@456SdfRTgfoaprtweWERTafZXCVAERGQvpsdqDSFWz!$@^&*()@#!$%^&*()_-+=<>,.{}[]|\/?~`";

        var encryptedMessage = await SimpleSymmetricEncryption.Encrypt(testMessage);
        var decryptedMessage = await SimpleSymmetricEncryption.Decrypt(encryptedMessage);

        decryptedMessage.Should().Be(testMessage);
    }
}