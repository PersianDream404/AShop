using FluentAssertions;
using Modules.Product.Domain.Entities.Products;

namespace Ashop.UnitTest.Modules.Product.Domain.Entities.Products;

public sealed class ProductFavoriteTests
{
    [Fact]
    public void CreateForSession_WithInvalidSessionId_ReturnsInvalid()
    {
        var result = ProductFavorite.CreateForSession(Guid.Empty, 42);

        result.Status.Should().Be(Ardalis.Result.ResultStatus.Invalid);
    }

    [Fact]
    public void CreateForSession_WithValidValues_CreatesSessionFavorite()
    {
        var sessionId = Guid.NewGuid();

        var result = ProductFavorite.CreateForSession(sessionId, 42);

        result.IsSuccess.Should().BeTrue();
        result.Value.SessionId.Should().Be(sessionId);
        result.Value.UserId.Should().BeNull();
        result.Value.ProductId.Should().Be(42);
    }
}
