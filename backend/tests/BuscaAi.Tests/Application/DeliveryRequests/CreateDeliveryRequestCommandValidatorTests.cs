using BuscaAi.Application.DeliveryRequests.Commands.CreateDeliveryRequest;
using BuscaAi.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BuscaAi.Tests.Application.DeliveryRequests;

public class CreateDeliveryRequestCommandValidatorTests
{
    private readonly CreateDeliveryRequestCommandValidator _sut = new();

    [Fact]
    public void Validate_DroneMode_WithoutWeight_Fails()
    {
        var command = new CreateDeliveryRequestCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Notebook", ItemCategory.Electronics, DeliveryMode.Drone,
            ItemWeightGrams: null);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateDeliveryRequestCommand.ItemWeightGrams));
    }

    [Fact]
    public void Validate_DroneMode_AboveWeightLimit_Fails()
    {
        var command = new CreateDeliveryRequestCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Caixa pesada", ItemCategory.Other, DeliveryMode.Drone,
            ItemWeightGrams: 2500);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_DriverMode_WithoutWeight_Succeeds()
    {
        var command = new CreateDeliveryRequestCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Documentos", ItemCategory.Documents, DeliveryMode.Driver,
            ItemWeightGrams: null);

        var result = _sut.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
