using Ardalis.Result;
using FluentAssertions;
using Moq;
using Modules.Faq.Application.Contract.DTOs.Faq;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using Modules.Faq.Application.UseCase.Faq.Commands;
using Modules.Faq.Domain.Entities;
using Modules.Faq.Domain.Interface;

namespace Ashop.UnitTest.Modules.Faq;

public sealed class FaqCommandHandlerTests
{
    [Fact]
    public async Task Create_ValidFaq_PersistsTrimmedQuestionAndAnswer()
    {
        FaqEntity? savedFaq = null;
        var repository = new Mock<IFaqCommandRepository>();
        repository
            .Setup(repo => repo.AddAsync(
                It.IsAny<FaqEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<FaqEntity, CancellationToken>((faq, _) =>
            {
                faq.Id = 12;
                savedFaq = faq;
            })
            .Returns(Task.CompletedTask);

        var handler = new CreateFaqCommandHandler(repository.Object);
        var result = await handler.Handle(
            new CreateFaqCommand(new FaqRequestDto
            {
                Question = "  سوال نمونه؟ ",
                Answer = "  پاسخ نمونه. "
            }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(12);
        savedFaq.Should().NotBeNull();
        savedFaq!.Question.Should().Be("سوال نمونه؟");
        savedFaq.Answer.Should().Be("پاسخ نمونه.");
        repository.Verify(repo => repo.AddAsync(
            It.IsAny<FaqEntity>(),
            CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Update_MissingFaq_ReturnsNotFoundWithoutSaving()
    {
        var repository = new Mock<IFaqCommandRepository>();
        repository
            .Setup(repo => repo.GetTrackedByIdAsync(9, CancellationToken.None))
            .ReturnsAsync((FaqEntity?)null);

        var handler = new UpdateFaqCommandHandler(repository.Object);
        var result = await handler.Handle(
            new UpdateFaqCommand(9, new FaqRequestDto
            {
                Question = "سؤال",
                Answer = "پاسخ"
            }),
            CancellationToken.None);

        result.Status.Should().Be(ResultStatus.NotFound);
        repository.Verify(repo => repo.UpdateAsync(
            It.IsAny<FaqEntity>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ExistingFaq_UpdatesQuestionAndAnswer()
    {
        var faq = new FaqEntity { Id = 5, Question = "سؤال قبلی", Answer = "پاسخ قبلی" };
        var repository = new Mock<IFaqCommandRepository>();
        repository
            .Setup(repo => repo.GetTrackedByIdAsync(5, CancellationToken.None))
            .ReturnsAsync(faq);
        repository
            .Setup(repo => repo.UpdateAsync(faq, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var handler = new UpdateFaqCommandHandler(repository.Object);
        var result = await handler.Handle(
            new UpdateFaqCommand(5, new FaqRequestDto
            {
                Question = "  سؤال جدید ",
                Answer = "  پاسخ جدید "
            }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        faq.Question.Should().Be("سؤال جدید");
        faq.Answer.Should().Be("پاسخ جدید");
        repository.Verify(repo => repo.UpdateAsync(faq, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Delete_ExistingFaq_SoftDeletesAndSaves()
    {
        var faq = new FaqEntity { Id = 7, Question = "سؤال", Answer = "پاسخ" };
        var repository = new Mock<IFaqCommandRepository>();
        repository
            .Setup(repo => repo.GetTrackedByIdAsync(7, CancellationToken.None))
            .ReturnsAsync(faq);
        repository
            .Setup(repo => repo.UpdateAsync(faq, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var handler = new DeleteFaqCommandHandler(repository.Object);
        var result = await handler.Handle(new DeleteFaqCommand(7), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        faq.Deleted.Should().BeTrue();
        repository.Verify(repo => repo.UpdateAsync(faq, CancellationToken.None), Times.Once);
    }
}
