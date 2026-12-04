using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using Modules.Faq.Domain.Interface;

namespace Modules.Faq.Application.UseCase.Faq.Commands;

public sealed class DeleteFaqCommandHandler(IFaqCommandRepository commandRepository)
    : ICommandHandler<DeleteFaqCommand, bool>
{
    public async Task<Result<bool>> Handle(
        DeleteFaqCommand command,
        CancellationToken cancellationToken)
    {
        var faq = await commandRepository.GetTrackedByIdAsync(command.Id, cancellationToken);
        if (faq is null)
            return Result<bool>.NotFound("سؤال متداول موردنظر پیدا نشد.");

        faq.SoftDelete();
        await commandRepository.UpdateAsync(faq, cancellationToken);
        return Result.Success(true);
    }
}
