using Ardalis.Result;
using Framwork.Bus.Command;
using Modules.Contact.Application.Contract.UseCase.Contact.Commands;
using Modules.Contact.Domain.Entities;
using Modules.Contact.Domain.Interface;

namespace Modules.Contact.Application.UseCase.Contact.Commands;

public sealed class CreateContactCommandHandler(IContactCommandRepository commandRepository)
    : ICommandHandler<CreateContactCommand, long>
{
    public async Task<Result<long>> Handle(
        CreateContactCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Contact;
        var contact = new ContactMessageEntity
        {
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Message = request.Message.Trim(),
            Subject = request.Subject,
            CreatedAt = DateTime.UtcNow,
            Status = true
        };

        await commandRepository.AddAsync(contact, cancellationToken);

        return Result.Success(contact.Id);
    }
}
