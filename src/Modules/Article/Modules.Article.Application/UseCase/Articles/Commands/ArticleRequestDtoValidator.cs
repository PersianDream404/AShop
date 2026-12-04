using FluentValidation;
using Modules.Article.Application.Contract.DTOs.Articles;

namespace Modules.Article.Application.UseCase.Articles.Commands;

public sealed class ArticleRequestDtoValidator : AbstractValidator<ArticleRequestDto>
{
    public ArticleRequestDtoValidator()
    {
        RuleFor(article => article.Title)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("عنوان مقاله الزامی است و نباید بیشتر از ۲۰۰ نویسه باشد.");

        RuleFor(article => article.Slug)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("اسلاگ مقاله الزامی است و نباید بیشتر از ۲۵۰ نویسه باشد.");

        RuleFor(article => article.ShortDescription)
            .NotEmpty()
            .MaximumLength(500)
            .WithMessage("توضیح کوتاه مقاله الزامی است و نباید بیشتر از ۵۰۰ نویسه باشد.");

        RuleFor(article => article.Content)
            .NotEmpty()
            .WithMessage("متن مقاله الزامی است.");

        RuleFor(article => article.Image)
            .ChildRules(image => image.RuleFor(file => file!.Url)
                .MaximumLength(1000)
                .WithMessage("آدرس تصویر مقاله نباید بیشتر از ۱۰۰۰ نویسه باشد."));

        RuleFor(article => article.CategoryIds)
            .NotNull()
            .NotEmpty()
            .Must(categoryIds => categoryIds is not null
                && categoryIds.All(categoryId => categoryId > 0)
                && categoryIds.Distinct().Count() == categoryIds.Count)
            .WithMessage("حداقل یک دسته‌بندی معتبر و بدون تکرار برای مقاله انتخاب کنید.");

        RuleFor(article => article.AuthorName)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("نام نویسنده الزامی است و نباید بیشتر از ۱۵۰ نویسه باشد.");
    }
}
