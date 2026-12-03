using Framwork.Bus.Command;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Application.Contract.UseCase.Articles.Commands;

public sealed record CreateArticleCommand(ArticleRequestDto Article, long AuthorId) : ICommand<long>;
