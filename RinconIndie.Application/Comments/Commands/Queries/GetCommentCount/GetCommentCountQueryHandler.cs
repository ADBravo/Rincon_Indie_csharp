using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Queries.GetCommentCount;

public sealed class GetCommentCountQueryHandler(ICommentRepository commentRepository)
    : IRequestHandler<GetCommentCountQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        GetCommentCountQuery request,
        CancellationToken cancellationToken)
    {
        return await commentRepository.CountAsync(cancellationToken);
    }
}