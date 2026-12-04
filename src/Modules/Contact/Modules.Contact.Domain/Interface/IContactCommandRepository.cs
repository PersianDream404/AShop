using Modules.Contact.Domain.Entities;
using SharedKernel.Interface.Repositories;

namespace Modules.Contact.Domain.Interface;

public interface IContactCommandRepository : ICommandRepository<ContactMessageEntity>
{
}
