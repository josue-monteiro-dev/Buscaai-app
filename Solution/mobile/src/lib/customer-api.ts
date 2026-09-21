import { api, ApiError } from './api';
import { secureStorage } from './secure-storage';

export type SavedAddress = {
  id: string; street: string; number: string; complement: string | null;
  city: string; state: string; zipCode: string; latitude: number; longitude: number;
};
export type Delivery = {
  id: string; itemDescription: string; deliveryMode: 'Driver' | 'Drone'; status: string;
  suggestedPrice: number; minSuggestedPrice: number; maxSuggestedPrice: number;
  selectedOfferId: string | null; acceptedPrice: number | null; createdAt: string;
  pickupAddress: SavedAddress | null; deliveryAddress: SavedAddress | null; pickupInstructions: string | null;
};
export type DeliveryPage = { items: Delivery[]; page: number; hasMore: boolean };
export type Offer = { id: string; providerId: string; proposedPrice: number; status: number; expiresAt: string };
export type DeliveryPins = { pickupPin: string; deliveryPin: string };
export type CreatedDelivery = DeliveryPins & { id: string };
export type DriverProfile = { id: string; vehicleType: string; isOnline: boolean; latitude: number | null; longitude: number | null };
export type ProviderOpportunity = {
  deliveryRequestId: string; itemDescription: string; itemCategory: string; itemWeightGrams: number | null;
  pickupCity: string; deliveryCity: string; distanceToPickupKm: number; suggestedPrice: number;
  minSuggestedPrice: number; maxSuggestedPrice: number; currentOfferId: string | null;
  currentOfferPrice: number | null; currentOfferExpiresAt: string | null;
};
export type ProviderDelivery = {
  deliveryRequestId: string; itemDescription: string; status: string; pickupAddress: string;
  deliveryAddress: string; pickupInstructions: string | null; acceptedPrice: number;
};
export type ProviderDashboard = { driver: DriverProfile | null; opportunities: ProviderOpportunity[]; activeDeliveries: ProviderDelivery[] };

export const customerApi = {
  addresses: (token: string, signal?: AbortSignal) => api.get<SavedAddress[]>('/api/addresses', { token, signal }),
  saveAddress: (token: string, address: Omit<SavedAddress, 'id'>) => api.post<{ id: string }>('/api/addresses', address, { token }),
  history: (token: string, page: number, signal?: AbortSignal) => api.get<DeliveryPage>(`/api/delivery-requests/mine?page=${page}`, { token, signal }),
  detail: (token: string, id: string, signal?: AbortSignal) => api.get<Delivery>(`/api/delivery-requests/${id}`, { token, signal }),
  offers: (token: string, id: string, signal?: AbortSignal) => api.get<Offer[]>(`/api/delivery-requests/${id}/offers`, { token, signal }),
  accept: (token: string, id: string, offerId: string) => api.post<void>(`/api/delivery-requests/${id}/offers/${offerId}/accept`, undefined, { token }),
  create: (token: string, body: {
    customerId: string; pickupAddressId: string; deliveryAddressId: string; itemDescription: string;
    itemCategory: number; deliveryMode: number; itemWeightGrams: number | null; pickupInstructions: string;
  }) => api.post<CreatedDelivery>('/api/delivery-requests', body, { token }),
};
export const providerApi = {
  dashboard: (token: string, signal?: AbortSignal) => api.get<ProviderDashboard>('/api/providers/me', { token, signal }),
  registerDriver: (token: string, userId: string, documentNumber: string, vehicleType: string) =>
    api.post<{ id: string }>('/api/drivers', { userId, documentNumber, vehicleType }, { token }),
  location: (token: string, driverId: string, latitude: number, longitude: number) =>
    api.put<void>(`/api/drivers/${driverId}/location`, { latitude, longitude }, { token }),
  availability: (token: string, driverId: string, isOnline: boolean) =>
    api.put<void>(`/api/drivers/${driverId}/availability`, { isOnline }, { token }),
  offer: (token: string, deliveryRequestId: string, driverId: string, proposedPrice: number) =>
    api.post<{ id: string }>(`/api/delivery-requests/${deliveryRequestId}/driver-offers`, { driverId, proposedPrice }, { token }),
  advance: (token: string, deliveryRequestId: string, status: number, pin?: string) =>
    api.post<void>(`/api/delivery-requests/${deliveryRequestId}/status`, { status, pin: pin || null }, { token }),
};
const pinKey = (userId: string, id: string) => `buscaai.pins.${userId}.${id}`;
export const deliveryPins = {
  save: (userId: string, id: string, pins: DeliveryPins) => secureStorage.setItem(pinKey(userId, id), JSON.stringify(pins)),
  read: async (userId: string, id: string): Promise<DeliveryPins | null> => {
    const stored = await secureStorage.getItem(pinKey(userId, id));
    return stored ? JSON.parse(stored) as DeliveryPins : null;
  },
};
export const addressLabel = (address: SavedAddress | null) => address
  ? `${address.street}, ${address.number}${address.complement ? ` · ${address.complement}` : ''} — ${address.city}/${address.state}` : 'Endereço indisponível';
export const money = (value: number) => value.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
export const statusLabel: Record<string, string> = {
  Draft: 'Rascunho', SearchingProvider: 'Buscando prestador', ReceivingOffers: 'Recebendo propostas',
  ProviderSelected: 'Prestador selecionado', FlightPlanApproved: 'Plano de voo aprovado', GoingToPickup: 'Indo para retirada',
  ArrivedAtPickup: 'Chegou à retirada', ItemPickedUp: 'Item retirado', InTransit: 'Em trânsito',
  ArrivedAtDestination: 'Chegou ao destino', Delivered: 'Entregue', Cancelled: 'Cancelada', Disputed: 'Em disputa',
};
export function errorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 401) return 'Sua sessão expirou. Entre novamente pela tela inicial.';
    return Array.isArray(error.errors) ? error.errors[0] ?? error.message : error.message;
  }
  return error instanceof Error ? error.message : 'Não foi possível concluir. Tente novamente.';
}
