using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Queries.GetCommentCount;

public sealed record GetCommentCountQuery : IRequest<ErrorOr<int>>;