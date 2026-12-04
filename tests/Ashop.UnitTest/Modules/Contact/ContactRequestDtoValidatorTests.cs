using FluentAssertions;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.UseCase.Contact.Commands;
using Modules.Contact.Domain.Enums;

namespace Ashop.UnitTest.Modules.Contact;

public sealed class ContactRequestDtoValidatorTests
{
    [Fact]
    public void Validate_MissingFieldsAndUnknownSubject_ReturnsValidationErrors()
    {
        var validator = new ContactRequestDtoValidator();
        var request = new ContactRequestDto
        {
            Subject = (ContactSubject)999
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(request.FullName));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(request.PhoneNumber));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(request.Message));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(request.Subject));
    }
}
