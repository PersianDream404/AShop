using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using Modules.Faq.Domain.Entities;
using Modules.Faq.Domain.Interface;

namespace Modules.Faq.Application.UseCase.Faq.Commands;

public sealed class UpdateFaqCommandHandler(IFaqCommandRepository commandRepository)
    : ICommandHandler<UpdateFaqCommand, bool>
{
    public async Task<Result<bool>> Handle(
        UpdateFaqCommand command,
        CancellationToken cancellationToken)
    {
        var faq = await commandRepository.GetTrackedByIdAsync(command.Id, cancellationToken);
        if (faq is null)
            return Result<bool>.NotFound("سؤال متداول موردنظر پیدا نشد.");

        var updatedFaq = new FaqEntity
        {
            Question = command.Faq.Question.Trim(),
            Answer = command.Faq.Answer.Trim()
        };
        faq.UpdateFrom(updatedFaq);

        await commandRepository.UpdateAsync(faq, cancellationToken);
        return Result.Success(true);
    }
}
