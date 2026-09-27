using System.Collections.Concurrent;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Users;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>
/// Reemplaza a Firestore en los tests: guarda todo en un diccionario en
/// memoria. Vive mientras dure la instancia de CustomWebApplicationFactory
/// (una por test, así cada test empieza con datos limpios).
/// </summary>
public sealed class FakeUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new();
    private int _nextId;

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(_users.Values.FirstOrDefault(u => u.Email == email));

    public Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken) =>
        Task.FromResult(_users.GetValueOrDefault(id));

    public Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        var id = $"fake-user-{Interlocked.Increment(ref _nextId)}";
        user.AssignId(id);
        _users[id] = user;
        return Task.FromResult(user);
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_users.Count);
}