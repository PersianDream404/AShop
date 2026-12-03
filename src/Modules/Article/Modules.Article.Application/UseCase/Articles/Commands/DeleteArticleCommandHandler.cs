using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Article.Application.Contract.UseCase.Articles.Commands;
using Modules.Article.Domain.Interface;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class DeleteArticleCommandHandler(IArticleCommandRepository commandRepository)
    : ICommandHandler<DeleteArticleCommand, bool>
{
    public async Task<Result<bool>> Handle(
        DeleteArticleCommand command,
        CancellationToken cancellationToken)
    {
        var article = await commandRepository.GetTrackedByIdAsync(command.Id, cancellationToken);
        if (article is null)
            return Result<bool>.NotFound("مقاله موردنظر پیدا نشد.");

        article.SoftDelete();
        await commandRepository.UpdateAsync(article, cancellationToken);

        return Result.Success(true);
    }
}
