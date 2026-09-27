using ErrorOr;

namespace RinconIndie.Application.Common.Interfaces;

public interface IIaService
{
    Task<ErrorOr<string>> AskAsync(string query, CancellationToken cancellationToken);
}