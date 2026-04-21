using Microsoft.AspNetCore.Http;

namespace HueResolve.Api.Infrastructure.Files;

public interface IFileStorageService
{
    Task<StoredFileResult> SaveReportAttachmentAsync(Guid reportId, IFormFile file, CancellationToken cancellationToken);
}

public sealed record StoredFileResult(
    string StoredFileName,
    string RelativePath,
    string ContentType,
    long SizeBytes);
