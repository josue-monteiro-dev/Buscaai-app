using BuscaAi.Application.Offers.Commands.AcceptOffer;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Application.Offers;

public class AcceptOfferCommandValidatorTests
{
    private readonly AcceptOfferCommandValidator _sut = new();

    [Fact]
    public void Validate_WithEmptyIds_Fails()
    {
        var command = new AcceptOfferCommand(Guid.Empty, Guid.Empty);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithValidIds_Succeeds()
    {
        var command = new AcceptOfferCommand(Guid.NewGuid(), Guid.NewGuid());

        var result = _sut.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
