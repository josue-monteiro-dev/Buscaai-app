using BuscaAi.Application.Offers.Commands.CreateDroneOffer;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Application.Offers;

public class CreateDroneOfferCommandValidatorTests
{
    private readonly CreateDroneOfferCommandValidator _sut = new();

    [Fact]
    public void Validate_WithZeroProposedPrice_Fails()
    {
        var command = new CreateDroneOfferCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), ProposedPrice: 0);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithValidData_Succeeds()
    {
        var command = new CreateDroneOfferCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), ProposedPrice: 15m);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
