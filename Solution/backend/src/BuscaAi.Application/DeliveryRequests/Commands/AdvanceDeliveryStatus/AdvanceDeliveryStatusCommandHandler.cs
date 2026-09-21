using BuscaAi.Application.Common.Interfaces;
using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.DeliveryRequests.Commands.AdvanceDeliveryStatus;

public class AdvanceDeliveryStatusCommandHandler : IRequestHandler<AdvanceDeliveryStatusCommand>
{
    private readonly IDeliveryRequestRepository _deliveryRequestRepository;
    private readonly IOperationsRealtimeNotifier _operationsRealtimeNotifier;

    public AdvanceDeliveryStatusCommandHandler(
        IDeliveryRequestRepository deliveryRequestRepository,
        IOperationsRealtimeNotifier operationsRealtimeNotifier)
    {
        _deliveryRequestRepository = deliveryRequestRepository;
        _operationsRealtimeNotifier = operationsRealtimeNotifier;
    }

    public async Task Handle(AdvanceDeliveryStatusCommand request, CancellationToken cancellationToken)
    {
        var deliveryRequest = await _deliveryRequestRepository.GetByIdAsync(request.DeliveryRequestId, cancellationToken)
            ?? throw new KeyNotFoundException($"Solicitação '{request.DeliveryRequestId}' não encontrada.");

        switch (request.Status)
        {
            case DeliveryRequestStatus.GoingToPickup:
                deliveryRequest.StartPickup();
                break;
            case DeliveryRequestStatus.ArrivedAtPickup:
                deliveryRequest.MarkArrivedAtPickup();
                break;
            case DeliveryRequestStatus.ItemPickedUp:
                deliveryRequest.ConfirmPickup(request.Pin ?? string.Empty);
                break;
            case DeliveryRequestStatus.InTransit:
                deliveryRequest.StartTransit();
                break;
            case DeliveryRequestStatus.ArrivedAtDestination:
                deliveryRequest.MarkArrivedAtDestination();
                break;
            case DeliveryRequestStatus.Delivered:
                deliveryRequest.ConfirmDelivery(request.Pin ?? string.Empty);
                break;
            default:
                throw new InvalidOperationException("O status informado não é um avanço operacional válido.");
        }

        await _deliveryRequestRepository.UpdateAsync(deliveryRequest, cancellationToken);
        await _operationsRealtimeNotifier.PublishDeliveryStatusUpdatedAsync(deliveryRequest.Id, deliveryRequest.Status, cancellationToken);
    }
}