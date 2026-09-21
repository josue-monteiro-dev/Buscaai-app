using BuscaAi.Application.Offers.Commands.CreateDriverOffer;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Application.Offers;

public class CreateDriverOfferCommandValidatorTests
{
    private readonly CreateDriverOfferCommandValidator _sut = new();

    [Fact]
    public void Validate_WithZeroProposedPrice_Fails()
    {
        var command = new CreateDriverOfferCommand(Guid.NewGuid(), Guid.NewGuid(), ProposedPrice: 0);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithValidData_Succeeds()
    {
        var command = new CreateDriverOfferCommand(Guid.NewGuid(), Guid.NewGuid(), ProposedPrice: 25m);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
