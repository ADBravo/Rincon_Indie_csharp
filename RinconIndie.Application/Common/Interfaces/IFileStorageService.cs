using ErrorOr;

namespace RinconIndie.Application.Common.Interfaces;

public sealed record ImageUpload(Stream Content, string FileName, string ContentType, long Length);

public interface IFileStorageService
{
    /// <summary>
    /// Devuelve la URL relativa guardada (ej: "/uploads/123-foto.jpg"), o null si image es null.
    /// Devuelve Error.Validation si el tipo/tamaño de archivo no es válido.
    /// </summary>
    Task<ErrorOr<string?>> SaveImageAsync(ImageUpload? image, CancellationToken cancellationToken);
}