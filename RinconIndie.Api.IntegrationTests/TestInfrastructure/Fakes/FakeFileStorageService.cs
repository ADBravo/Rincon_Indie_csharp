using ErrorOr;
using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>No escribe archivos reales a disco.</summary>
public sealed class FakeFileStorageService : IFileStorageService
{
    public Task<ErrorOr<string?>> SaveImageAsync(ImageUpload? image, CancellationToken cancellationToken) =>
        Task.FromResult<ErrorOr<string?>>(image is null ? null : "/uploads/fake-image.jpg");
}