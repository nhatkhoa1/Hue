using HueResolve.Api.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace HueResolve.Api.Infrastructure.Files;

public sealed class LocalFileStorageService(
    IWebHostEnvironment environment,
    IOptions<StorageOptions> storageOptions) : IFileStorageService
{
    private static readonly HashSet<string> AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    private readonly StorageOptions _storageOptions = storageOptions.Value;

    public async Task<StoredFileResult> SaveReportAttachmentAsync(
        Guid reportId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            throw new InvalidOperationException("Chỉ hỗ trợ tệp JPG, PNG hoặc WEBP.");
        }

        var reportDirectory = Path.Combine(environment.ContentRootPath, _storageOptions.RootPath, "reports", reportId.ToString("N"));
        Directory.CreateDirectory(reportDirectory);

        var extension = Path.GetExtension(file.FileName);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(reportDirectory, storedFileName);

        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream, cancellationToken);

        var relativePath = Path.Combine("reports", reportId.ToString("N"), storedFileName).Replace("\\", "/", StringComparison.Ordinal);
        return new StoredFileResult(storedFileName, relativePath, file.ContentType, file.Length);
    }
}
