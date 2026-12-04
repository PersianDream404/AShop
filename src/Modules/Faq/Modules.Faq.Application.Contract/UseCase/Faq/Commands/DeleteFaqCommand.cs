using Framwork.Bus.Command;

namespace Modules.Faq.Application.Contract.UseCase.Faq.Commands;

public sealed record DeleteFaqCommand(long Id) : ICommand<bool>;
