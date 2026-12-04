using Framwork.Bus.Command;
using Modules.Faq.Application.Contract.DTOs.Faq;

namespace Modules.Faq.Application.Contract.UseCase.Faq.Commands;

public sealed record UpdateFaqCommand(long Id, FaqRequestDto Faq) : ICommand<bool>;
