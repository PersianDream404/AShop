using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Faq.Application.Contract.UseCase.Faq.Commands;
using Modules.Faq.Domain.Entities;
using Modules.Faq.Domain.Interface;

namespace Modules.Faq.Application.UseCase.Faq.Commands;

public sealed class CreateFaqCommandHandler(IFaqCommandRepository commandRepository)
    : ICommandHandler<CreateFaqCommand, long>
{
    public async Task<Result<long>> Handle(
        CreateFaqCommand command,
        CancellationToken cancellationToken)
    {
        var faq = new FaqEntity
        {
            Question = command.Faq.Question.Trim(),
            Answer = command.Faq.Answer.Trim(),
            Status = true
        };

        await commandRepository.AddAsync(faq, cancellationToken);
        return Result.Success(faq.Id);
    }
}
