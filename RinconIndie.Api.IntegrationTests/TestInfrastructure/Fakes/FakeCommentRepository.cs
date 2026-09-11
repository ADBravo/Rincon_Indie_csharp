using System.Collections.Concurrent;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

/// <summary>
/// Depende de IUserRepository (inyectado) para simular el "join manual"
/// que hace el CommentRepository real contra Firestore.
/// </summary>
public sealed class FakeCommentRepository(IUserRepository userRepository) : ICommentRepository
{
    private readonly ConcurrentDictionary<string, Comment> _comments = new();
    private int _nextId;

    public Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken)
    {
        var id = $"fake-comment-{Interlocked.Increment(ref _nextId)}";
        comment.AssignId(id);
        _comments[id] = comment;
        return Task.FromResult(comment);
    }

    public async Task<Comment?> GetByIdWithUserAsync(string id, CancellationToken cancellationToken)
    {
        if (!_comments.TryGetValue(id, out var comment))
        {
            return null;
        }

        var user = await userRepository.GetByIdAsync(comment.UserId, cancellationToken);
        return Comment.Restore(comment.Id, comment.Text, comment.ImageUrl, comment.CreatedAt, comment.UserId, user);
    }

    public async Task<List<Comment>> GetAllWithUserAsync(CancellationToken cancellationToken)
    {
        var result = new List<Comment>();

        foreach (var comment in _comments.Values.OrderByDescending(c => c.CreatedAt))
        {
            var user = await userRepository.GetByIdAsync(comment.UserId, cancellationToken);
            result.Add(Comment.Restore(comment.Id, comment.Text, comment.ImageUrl, comment.CreatedAt, comment.UserId, user));
        }

        return result;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_comments.Count);
}