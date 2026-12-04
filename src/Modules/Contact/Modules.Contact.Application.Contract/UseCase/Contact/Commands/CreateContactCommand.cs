using Framwork.Bus.Command;
using Modules.Contact.Application.Contract.DTOs.Contact;

namespace Modules.Contact.Application.Contract.UseCase.Contact.Commands;

public sealed record CreateContactCommand(ContactRequestDto Contact) : ICommand<long>;
