using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Comments.Commands.CreateComment;

public sealed class CreateCommentCommandHandler(
    ICommentRepository commentRepository,
    IFileStorageService fileStorageService)
    : IRequestHandler<CreateCommentCommand, ErrorOr<CommentResult>>
{
    public async Task<ErrorOr<CommentResult>> Handle(
        CreateCommentCommand request,
        CancellationToken cancellationToken)
    {
        ErrorOr<string?> imageResult = await fileStorageService.SaveImageAsync(request.Image, cancellationToken);
        if (imageResult.IsError)
        {
            return imageResult.Errors;
        }

        var comment = Comment.Create(request.Text, imageResult.Value, request.UserId);

        await commentRepository.AddAsync(comment, cancellationToken);

        var commentWithUser = await commentRepository.GetByIdWithUserAsync(comment.Id, cancellationToken);

        return new CommentResult(
            commentWithUser!.Id,
            commentWithUser.Text,
            commentWithUser.ImageUrl,
            commentWithUser.CreatedAt,
            commentWithUser.UserId,
            new CommentUserSummary(
                commentWithUser.User!.Id,
                commentWithUser.User.Email,
                commentWithUser.User.Username));
    }
}