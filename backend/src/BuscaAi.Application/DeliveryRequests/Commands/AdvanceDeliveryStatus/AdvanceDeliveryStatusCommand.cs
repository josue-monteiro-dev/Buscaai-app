using BuscaAi.Domain.Enums;
using MediatR;

namespace BuscaAi.Application.DeliveryRequests.Commands.AdvanceDeliveryStatus;

public record AdvanceDeliveryStatusCommand(Guid DeliveryRequestId, DeliveryRequestStatus Status, string? Pin = null) : IRequest;