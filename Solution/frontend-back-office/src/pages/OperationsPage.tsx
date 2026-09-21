import { HubConnectionState } from '@microsoft/signalr'
import { type Dispatch, type SetStateAction, useEffect, useMemo, useState } from 'react'

import { useAuth } from '../auth/auth-context'
import { get } from '../lib/api'
import {
  createOperationsHubConnection,
  type DeliveryStatus,
  type DroneStatus,
  type DriverLocationUpdatedMessage,
  type DroneTelemetryUpdatedMessage,
  subscribeOperations,
  unsubscribeOperations,
} from '../lib/realtime'

type OperationStatusTone = 'warning' | 'info' | 'success' | 'neutral'

type LiveRequestRow = {
  id: string
  item: string
  route: string
  mode: 'Drone' | 'Entregador'
  status: string
  tone: OperationStatusTone
  createdAt: string
}

type OperationRequest = {
  id: string
  itemDescription: string
  pickupCity: string
  deliveryCity: string
  deliveryMode: 'Driver' | 'Drone'
  status: DeliveryStatus
  createdAt: string
}

type EventKind = 'status' | 'driver' | 'drone'

type OperationsEvent = {
  id: string
  kind: EventKind
  title: string
  detail: string
  occurredAt: string
}

const statusLabel: Record<DeliveryStatus, string> = {
  Draft: 'Rascunho',
  SearchingProvider: 'Buscando provedor',
  ReceivingOffers: 'Recebendo propostas',
  ProviderSelected: 'Provedor selecionado',
  FlightPlanApproved: 'Plano de voo aprovado',
  GoingToPickup: 'Indo para retirada',
  ArrivedAtPickup: 'Chegou na retirada',
  ItemPickedUp: 'Item retirado',
  InTransit: 'Em transito',
  ArrivedAtDestination: 'Chegou ao destino',
  Delivered: 'Entregue',
  Cancelled: 'Cancelada',
  Disputed: 'Em disputa',
}

const statusTone: Record<DeliveryStatus, OperationStatusTone> = {
  Draft: 'neutral',
  SearchingProvider: 'warning',
  ReceivingOffers: 'warning',
  ProviderSelected: 'info',
  FlightPlanApproved: 'info',
  GoingToPickup: 'info',
  ArrivedAtPickup: 'warning',
  ItemPickedUp: 'info',
  InTransit: 'info',
  ArrivedAtDestination: 'warning',
  Delivered: 'success',
  Cancelled: 'neutral',
  Disputed: 'warning',
}

const droneStatusLabel: Record<DroneStatus, string> = {
  Available: 'Disponivel',
  InFlight: 'Em voo',
  Charging: 'Carregando',
  Maintenance: 'Manutencao',
}

export function OperationsPage() {
  const { session } = useAuth()
  const [connectionState, setConnectionState] = useState<HubConnectionState>(HubConnectionState.Disconnected)
  const [rows, setRows] = useState<LiveRequestRow[]>([])
  const [loading, setLoading] = useState(true)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)
  const [events, setEvents] = useState<OperationsEvent[]>([])

  useEffect(() => {
    if (!session?.token) {
      return undefined
    }

    let cancelled = false
    let requestController: AbortController | undefined
    const refreshRequests = async () => {
      if (cancelled) return
      requestController?.abort()
      const controller = new AbortController()
      requestController = controller
      try {
        const requests = await get<OperationRequest[]>('/api/operations/requests', session.token, controller.signal)
        if (cancelled || controller.signal.aborted) return
        setRows(requests.map((request) => ({
          id: request.id,
          item: request.itemDescription,
          route: `${request.pickupCity} → ${request.deliveryCity}`,
          mode: request.deliveryMode === 'Drone' ? 'Drone' : 'Entregador',
          status: statusLabel[request.status],
          tone: statusTone[request.status],
          createdAt: request.createdAt,
        })))
        setLoadError(null)
      } catch {
        if (cancelled || controller.signal.aborted) return
        setLoadError('Nao foi possivel atualizar as solicitacoes. Os dados exibidos podem estar desatualizados.')
      } finally {
        if (!cancelled && !controller.signal.aborted) setLoading(false)
      }
    }
    void refreshRequests()
    // Also reconcile creations/offers, which do not yet publish hub events.
    const refreshInterval = window.setInterval(() => void refreshRequests(), 30_000)

    const connection = createOperationsHubConnection(session.token, {
      onConnectionStateChanged: (state) => { if (!cancelled) setConnectionState(state) },
      onDeliveryStatusUpdated: (event) => {
        if (cancelled) return
        const rowId = toDisplayId(event.deliveryRequestId)
        setRows((current) => current.map((row) => row.id === event.deliveryRequestId
          ? { ...row, status: statusLabel[event.status], tone: statusTone[event.status] }
          : row))
        void refreshRequests()

        pushEvent(setEvents, {
          id: `${event.deliveryRequestId}-${event.occurredAt}`,
          kind: 'status',
          title: `Solicitacao ${rowId}`,
          detail: `Status alterado para ${statusLabel[event.status]}`,
          occurredAt: event.occurredAt,
        })
      },
      onDriverLocationUpdated: (event) => {
        if (cancelled) return
        pushEvent(setEvents, toDriverEvent(event))
      },
      onDroneTelemetryUpdated: (event) => {
        if (cancelled) return
        pushEvent(setEvents, toDroneEvent(event))
      },
    })

    connection
      .start()
      .then(() => {
        if (!cancelled) {
          setConnectionState(connection.state)
          return subscribeOperations(connection).then(() => {
            if (!cancelled) void refreshRequests()
          })
        }
      })
      .catch(() => {
        if (!cancelled) {
          setConnectionState(HubConnectionState.Disconnected)
        }
      })

    connection.onreconnected(() => {
      void subscribeOperations(connection)
        .then(() => { if (!cancelled) void refreshRequests() })
        .catch(() => { if (!cancelled) setConnectionState(HubConnectionState.Disconnected) })
    })

    return () => {
      cancelled = true
      requestController?.abort()
      window.clearInterval(refreshInterval)
      void unsubscribeOperations(connection)
        .catch(() => undefined)
        .then(() => connection.stop())
    }
  }, [session?.token, refreshKey])

  const connectionText = useMemo(() => {
    if (connectionState === HubConnectionState.Connected) return 'Conectado ao hub'
    if (connectionState === HubConnectionState.Connecting) return 'Conectando ao hub'
    if (connectionState === HubConnectionState.Reconnecting) return 'Reconectando'
    if (connectionState === HubConnectionState.Disconnecting) return 'Desconectando'
    return 'Sem conexao com hub'
  }, [connectionState])

  const connectionTone: OperationStatusTone =
    connectionState === HubConnectionState.Connected
      ? 'success'
      : connectionState === HubConnectionState.Connecting || connectionState === HubConnectionState.Reconnecting
        ? 'warning'
        : 'neutral'

  return (
    <div className="operations-live-grid">
      <section className="card requests-card" id="requests">
        <div className="card-header">
          <div>
            <h2>Solicitacoes recentes</h2>
            <p>Ultimas 50 solicitacoes, com atualizacao automatica</p>
          </div>
          <span className={`status ${connectionTone}`}>{connectionText}</span>
        </div>
        {loadError && <p className="events-empty" role="alert">{loadError}</p>}
        <button type="button" onClick={() => setRefreshKey((value) => value + 1)}>Atualizar solicitacoes</button>
        <div className="table-wrap">
          <table>
            <thead>
              <tr><th>ID</th><th>ITEM</th><th>ROTA</th><th>MODALIDADE</th><th>STATUS</th><th>CRIADA EM</th></tr>
            </thead>
            <tbody>
              {rows.length === 0 && <tr><td colSpan={6}>{loading ? 'Carregando solicitacoes...' : loadError ? 'Solicitacoes indisponiveis.' : 'Nenhuma solicitacao encontrada.'}</td></tr>}
              {rows.map((request) => <Row key={request.id} {...request} />)}
            </tbody>
          </table>
        </div>
      </section>

      <aside className="card events-card" aria-live="polite">
        <div className="card-header">
          <div>
            <h2>Feed ao vivo</h2>
            <p>Status, localizacao e telemetria em tempo real</p>
          </div>
        </div>
        {events.length === 0 ? (
          <p className="events-empty">Aguardando eventos do hub...</p>
        ) : (
          <ul className="events-list">
            {events.map((event) => (
              <li key={event.id} className={`event-item ${event.kind}`}>
                <strong>{event.title}</strong>
                <span>{event.detail}</span>
                <time>{formatTime(event.occurredAt)}</time>
              </li>
            ))}
          </ul>
        )}
      </aside>
    </div>
  )
}

function Row({ id, item, route, mode, status, tone, createdAt }: LiveRequestRow) {
  return (
    <tr>
      <td><span className="request-id" title={id}>{toDisplayId(id)}</span></td>
      <td><strong>{item}</strong></td>
      <td><span className="route-dot" />{route}</td>
      <td><span className="mode-icon">{mode === 'Drone' ? '◈' : '♧'}</span>{mode}</td>
      <td><span className={`status ${tone}`}>{status}</span></td>
      <td>{new Date(createdAt).toLocaleString('pt-BR')}</td>
    </tr>
  )
}

function toDisplayId(id: string): string {
  const short = id.replaceAll('-', '').slice(0, 6).toUpperCase()
  return `BA-${short}`
}

function toDriverEvent(event: DriverLocationUpdatedMessage): OperationsEvent {
  const id = toDisplayId(event.driverId)
  return {
    id: `${event.driverId}-${event.occurredAt}`,
    kind: 'driver',
    title: `Entregador ${id}`,
    detail: `Posicao atual ${event.latitude.toFixed(5)}, ${event.longitude.toFixed(5)}`,
    occurredAt: event.occurredAt,
  }
}

function toDroneEvent(event: DroneTelemetryUpdatedMessage): OperationsEvent {
  const id = toDisplayId(event.droneId)
  return {
    id: `${event.droneId}-${event.occurredAt}`,
    kind: 'drone',
    title: `Drone ${id}`,
    detail: `Bateria ${event.batteryPercentage}% • ${droneStatusLabel[event.status]} • ${event.latitude.toFixed(5)}, ${event.longitude.toFixed(5)}`,
    occurredAt: event.occurredAt,
  }
}

function pushEvent(
  setEvents: Dispatch<SetStateAction<OperationsEvent[]>>,
  nextEvent: OperationsEvent,
): void {
  setEvents((current) => [nextEvent, ...current].slice(0, 24))
}

function formatTime(value: string): string {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '--:--:--' : date.toLocaleTimeString('pt-BR')
}
