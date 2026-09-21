using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Application.DeliveryRequests.Commands.AdvanceDeliveryStatus;
using BuscaAi.Domain.Entities;
using BuscaAi.Domain.Enums;
using FluentAssertions;

namespace BuscaAi.Tests.Application.DeliveryRequests;

public class AdvanceDeliveryStatusCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenStatusAdvances_UpdatesRepositoryAndPublishesRealtimeEvent()
    {
        var deliveryRequest = new DeliveryRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Documentos",
            ItemCategory.Documents,
            DeliveryMode.Driver,
            suggestedPrice: 20m,
            minSuggestedPrice: 18m,
            maxSuggestedPrice: 22m);

        deliveryRequest.MarkSearchingProvider();
        deliveryRequest.SelectOffer(Guid.NewGuid());

        var repository = new InMemoryDeliveryRequestRepository(deliveryRequest);
        var notifier = new SpyRealtimeNotifier();
        var sut = new AdvanceDeliveryStatusCommandHandler(repository, notifier);

        await sut.Handle(new AdvanceDeliveryStatusCommand(deliveryRequest.Id, DeliveryRequestStatus.GoingToPickup), CancellationToken.None);

        repository.UpdateCalled.Should().BeTrue();
        deliveryRequest.Status.Should().Be(DeliveryRequestStatus.GoingToPickup);
        notifier.DeliveryStatusEvents.Should().ContainSingle();
        notifier.DeliveryStatusEvents[0].deliveryRequestId.Should().Be(deliveryRequest.Id);
        notifier.DeliveryStatusEvents[0].status.Should().Be(DeliveryRequestStatus.GoingToPickup);
    }

    private sealed class InMemoryDeliveryRequestRepository(DeliveryRequest deliveryRequest) : IDeliveryRequestRepository
    {
        public bool UpdateCalled { get; private set; }

        public Task AddAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<DeliveryRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult<DeliveryRequest?>(deliveryRequest);

        public Task UpdateAsync(DeliveryRequest deliveryRequest, CancellationToken cancellationToken)
        {
            UpdateCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class SpyRealtimeNotifier : IOperationsRealtimeNotifier
    {
        public List<(Guid deliveryRequestId, DeliveryRequestStatus status)> DeliveryStatusEvents { get; } = [];

        public Task PublishDeliveryStatusUpdatedAsync(Guid deliveryRequestId, DeliveryRequestStatus status, CancellationToken cancellationToken)
        {
            DeliveryStatusEvents.Add((deliveryRequestId, status));
            return Task.CompletedTask;
        }

        public Task PublishDriverLocationUpdatedAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task PublishDroneTelemetryUpdatedAsync(Guid droneId, double latitude, double longitude, int batteryPercentage, DroneStatus status, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }
}