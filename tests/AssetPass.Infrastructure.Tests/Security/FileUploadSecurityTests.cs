using AssetPass.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AssetPass.Infrastructure.Tests.Security;

public class FileUploadSecurityTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"assetpass_sec_{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public async Task StoreFileAsync_DisallowedContentType_ThrowsInvalidOperationException()
    {
        var service = new LocalFileStorageService(_tempDir, NullLogger<LocalFileStorageService>.Instance);
        await using var stream = new MemoryStream(new byte[] { 0x4D, 0x5A });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StoreFileAsync(stream, "payload.exe", "application/x-msdownload", "equipment"));
    }

    [Fact]
    public async Task GetFileAsync_PathTraversalAttempt_ReturnsNull()
    {
        var service = new LocalFileStorageService(_tempDir, NullLogger<LocalFileStorageService>.Instance);
        var secretPath = Path.Combine(Path.GetTempPath(), "outside_secret.txt");
        await File.WriteAllTextAsync(secretPath, "secret");

        try
        {
            var result = await service.GetFileAsync("../outside_secret.txt");
            Assert.Null(result);
        }
        finally
        {
            if (File.Exists(secretPath)) File.Delete(secretPath);
        }
    }
}
