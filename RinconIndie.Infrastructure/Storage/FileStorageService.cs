using Microsoft.AspNetCore.Hosting;
using RinconIndie.Application.Common.Interfaces;
using ErrorOr;

namespace RinconIndie.Infrastructure.Storage;

public sealed class FileStorageService : IFileStorageService
{
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/jpg", "image/png"];
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10MB

    private readonly string _uploadsPath;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _uploadsPath = Path.Combine(environment.ContentRootPath, "uploads");
        Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<ErrorOr<string?>> SaveImageAsync(ImageUpload? image, CancellationToken cancellationToken)
    {
        if (image is null)
        {
            return (string?)null;
        }

        if (!AllowedContentTypes.Contains(image.ContentType))
        {
            return Error.Validation(description: "Solo se permiten imágenes JPG, JPEG y PNG");
        }

        if (image.Length > MaxFileSizeBytes)
        {
            return Error.Validation(description: "La imagen no puede superar los 10MB");
        }

        var uniqueName = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{image.FileName}";
        var fullPath = Path.Combine(_uploadsPath, uniqueName);

        await using var fileStream = new FileStream(fullPath, FileMode.Create);
        await image.Content.CopyToAsync(fileStream, cancellationToken);

        return $"/uploads/{uniqueName}";
    }
}