using ErrorOr;
using RinconIndie.Application.Common.Interfaces;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>No llama a Gemini — devuelve siempre una respuesta fija.</summary>
public sealed class FakeIaService : IIaService
{
    public Task<ErrorOr<string>> AskAsync(string query, CancellationToken cancellationToken) =>
        Task.FromResult<ErrorOr<string>>("Te recomiendo Hades, es un roguelike excelente.");
}