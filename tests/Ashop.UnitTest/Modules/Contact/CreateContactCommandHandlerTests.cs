using FluentAssertions;
using Moq;
using Modules.Contact.Application.Contract.DTOs.Contact;
using Modules.Contact.Application.Contract.UseCase.Contact.Commands;
using Modules.Contact.Application.UseCase.Contact.Commands;
using Modules.Contact.Domain.Entities;
using Modules.Contact.Domain.Enums;
using Modules.Contact.Domain.Interface;

namespace Ashop.UnitTest.Modules.Contact;

public sealed class CreateContactCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidContact_PersistsTrimmedMessageAndReturnsId()
    {
        ContactMessageEntity? savedContact = null;
        var repository = new Mock<IContactCommandRepository>();
        repository
            .Setup(repo => repo.AddAsync(
                It.IsAny<ContactMessageEntity>(),
                It.IsAny<CancellationToken>()))
            .Callback<ContactMessageEntity, CancellationToken>((contact, _) =>
            {
                contact.Id = 42;
                savedContact = contact;
            })
            .Returns(Task.CompletedTask);

        var handler = new CreateContactCommandHandler(repository.Object);
        var command = new CreateContactCommand(new ContactRequestDto
        {
            FullName = "  Ali Rezaei ",
            PhoneNumber = " 09120000000 ",
            Message = "  پیگیری سفارش ",
            Subject = ContactSubject.OrderTracking
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        savedContact.Should().NotBeNull();
        savedContact!.FullName.Should().Be("Ali Rezaei");
        savedContact.PhoneNumber.Should().Be("09120000000");
        savedContact.Message.Should().Be("پیگیری سفارش");
        savedContact.Subject.Should().Be(ContactSubject.OrderTracking);
        savedContact.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        repository.Verify(repo => repo.AddAsync(
            It.IsAny<ContactMessageEntity>(),
            CancellationToken.None), Times.Once);
    }
}
