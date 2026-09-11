using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Queries.GetAllComments;

public sealed class GetAllCommentsQueryHandler(ICommentRepository commentRepository)
    : IRequestHandler<GetAllCommentsQuery, ErrorOr<List<CommentResult>>>
{
    public async Task<ErrorOr<List<CommentResult>>> Handle(
        GetAllCommentsQuery request,
        CancellationToken cancellationToken)
    {
        var comments = await commentRepository.GetAllWithUserAsync(cancellationToken);

        return comments
            .Select(c => new CommentResult(
                c.Id,
                c.Text,
                c.ImageUrl,
                c.CreatedAt,
                c.UserId,
                new CommentUserSummary(c.User!.Id, c.User.Email, c.User.Username)))
            .ToList();
    }
}