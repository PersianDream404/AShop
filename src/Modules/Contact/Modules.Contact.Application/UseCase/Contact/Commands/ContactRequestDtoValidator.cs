using FluentValidation;
using Modules.Contact.Application.Contract.DTOs.Contact;

namespace Modules.Contact.Application.UseCase.Contact.Commands;

public sealed class ContactRequestDtoValidator : AbstractValidator<ContactRequestDto>
{
    public ContactRequestDtoValidator()
    {
        RuleFor(contact => contact.FullName)
            .NotEmpty()
            .WithMessage("نام الزامی است.")
            .MaximumLength(150)
            .WithMessage("نام نباید بیشتر از ۱۵۰ نویسه باشد.");

        RuleFor(contact => contact.PhoneNumber)
            .NotEmpty()
            .WithMessage("شماره تماس الزامی است.")
            .MaximumLength(30)
            .WithMessage("شماره تماس نباید بیشتر از ۳۰ نویسه باشد.");

        RuleFor(contact => contact.Message)
            .NotEmpty()
            .WithMessage("متن پیام الزامی است.")
            .MaximumLength(4000)
            .WithMessage("متن پیام نباید بیشتر از ۴۰۰۰ نویسه باشد.");

        RuleFor(contact => contact.Subject)
            .IsInEnum()
            .WithMessage("موضوع پیام معتبر نیست.");
    }
}
