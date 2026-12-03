using Framwork.Bus.Command;

namespace Modules.Article.Application.Contract.UseCase.Articles.Commands;

public sealed record DeleteArticleCommand(long Id) : ICommand<bool>;
