using FluentAssertions;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.UseCase.Faq.Commands;

namespace Ashop.UnitTest.Modules.Faq;

public sealed class FaqRequestDtoValidatorTests
{
    [Fact]
    public void Validate_EmptyQuestionAndAnswer_ReturnsValidationErrors()
    {
        var validator = new FaqRequestDtoValidator();
        var result = validator.Validate(new FaqRequestDto());

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(FaqRequestDto.Question));
        result.Errors.Should().Contain(error => error.PropertyName == nameof(FaqRequestDto.Answer));
    }
}
