using RinconIndie.Domain.Comments;

namespace RinconIndie.Application.Common.Interfaces;

public interface ICommentRepository
{
    Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken);
    Task<Comment?> GetByIdWithUserAsync(string id, CancellationToken cancellationToken);
    Task<List<Comment>> GetAllWithUserAsync(CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
}