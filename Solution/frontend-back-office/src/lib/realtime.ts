import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr'

import { SIGNALR_HUB_URL } from './config'

export type DeliveryStatus =
  | 'Draft'
  | 'SearchingProvider'
  | 'ReceivingOffers'
  | 'ProviderSelected'
  | 'FlightPlanApproved'
  | 'GoingToPickup'
  | 'ArrivedAtPickup'
  | 'ItemPickedUp'
  | 'InTransit'
  | 'ArrivedAtDestination'
  | 'Delivered'
  | 'Cancelled'
  | 'Disputed'

export type DroneStatus = 'Available' | 'InFlight' | 'Charging' | 'Maintenance'

export type DeliveryStatusUpdatedMessage = {
  deliveryRequestId: string
  status: DeliveryStatus
  occurredAt: string
}

export type DriverLocationUpdatedMessage = {
  driverId: string
  latitude: number
  longitude: number
  occurredAt: string
}

export type DroneTelemetryUpdatedMessage = {
  droneId: string
  latitude: number
  longitude: number
  batteryPercentage: number
  status: DroneStatus
  occurredAt: string
}

export type OperationsRealtimeHandlers = {
  onDeliveryStatusUpdated?: (event: DeliveryStatusUpdatedMessage) => void
  onDriverLocationUpdated?: (event: DriverLocationUpdatedMessage) => void
  onDroneTelemetryUpdated?: (event: DroneTelemetryUpdatedMessage) => void
  onConnectionStateChanged?: (state: HubConnectionState) => void
}

export function createOperationsHubConnection(
  accessToken: string,
  handlers: OperationsRealtimeHandlers,
): HubConnection {
  const connection = new HubConnectionBuilder()
    .withUrl(SIGNALR_HUB_URL, { accessTokenFactory: () => accessToken })
    .withAutomaticReconnect([0, 1000, 3000, 7000])
    .configureLogging(LogLevel.Warning)
    .build()

  connection.on('DeliveryStatusUpdated', (event: DeliveryStatusUpdatedMessage) => {
    handlers.onDeliveryStatusUpdated?.(event)
  })

  connection.on('DriverLocationUpdated', (event: DriverLocationUpdatedMessage) => {
    handlers.onDriverLocationUpdated?.(event)
  })

  connection.on('DroneTelemetryUpdated', (event: DroneTelemetryUpdatedMessage) => {
    handlers.onDroneTelemetryUpdated?.(event)
  })

  connection.onreconnecting(() => {
    handlers.onConnectionStateChanged?.(connection.state)
  })

  connection.onreconnected(() => {
    handlers.onConnectionStateChanged?.(connection.state)
  })

  connection.onclose(() => {
    handlers.onConnectionStateChanged?.(connection.state)
  })

  handlers.onConnectionStateChanged?.(connection.state)
  return connection
}

export async function subscribeOperations(connection: HubConnection): Promise<void> {
  await connection.invoke('SubscribeOperations')
}

export async function unsubscribeOperations(connection: HubConnection): Promise<void> {
  if (connection.state !== HubConnectionState.Disconnected) {
    await connection.invoke('UnsubscribeOperations')
  }
}