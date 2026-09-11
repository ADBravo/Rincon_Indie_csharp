using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Queries.GetAllComments;

public sealed record GetAllCommentsQuery : IRequest<ErrorOr<List<CommentResult>>>;