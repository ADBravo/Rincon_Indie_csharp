using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Commands.CreateComment;

public sealed record CreateCommentCommand(
    string Text,
    string UserId,
    ImageUpload? Image) : IRequest<ErrorOr<CommentResult>>;