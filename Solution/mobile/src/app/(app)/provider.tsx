import * as Location from 'expo-location';
import { useCallback, useRef, useState } from 'react';
import { Text, View } from 'react-native';
import { Action, CustomerScreen, ErrorNotice, Input, ui } from '@/components/customer-ui';
import { useCustomerQuery } from '@/hooks/use-customer-query';
import { useAuth } from '@/lib/auth-context';
import { errorMessage, money, providerApi, statusLabel, type ProviderOpportunity } from '@/lib/customer-api';

const nextStatus: Record<string, { value: number; label: string; pin?: 'retirada' | 'entrega' }> = {
  ProviderSelected: { value: 5, label: 'Iniciar deslocamento' },
  GoingToPickup: { value: 6, label: 'Confirmar chegada à retirada' },
  ArrivedAtPickup: { value: 7, label: 'Confirmar retirada', pin: 'retirada' },
  ItemPickedUp: { value: 8, label: 'Iniciar transporte' },
  InTransit: { value: 9, label: 'Confirmar chegada ao destino' },
  ArrivedAtDestination: { value: 10, label: 'Concluir entrega', pin: 'entrega' },
};

export default function ProviderScreen() {
  const { session } = useAuth();
  const load = useCallback((signal: AbortSignal) => providerApi.dashboard(session!.token, signal), [session?.token]);
  const { data, error, loading, refresh } = useCustomerQuery(load, 10000);
  const [document, setDocument] = useState('');
  const [vehicle, setVehicle] = useState('Bicicleta');
  const [offer, setOffer] = useState<ProviderOpportunity | null>(null);
  const [price, setPrice] = useState('');
  const [pin, setPin] = useState('');
  const [actionError, setActionError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const locked = useRef(false);

  const act = async (operation: () => Promise<unknown>) => {
    if (locked.current) return;
    locked.current = true; setBusy(true); setActionError(null);
    try { await operation(); setOffer(null); setPrice(''); setPin(''); refresh(); }
    catch (err) { setActionError(errorMessage(err)); refresh(); }
    finally { locked.current = false; setBusy(false); }
  };
  const updateLocation = async (goOnline?: boolean) => {
    if (!session || !data?.driver) return;
    await act(async () => {
      const permission = await Location.requestForegroundPermissionsAsync();
      if (!permission.granted) throw new Error('Permita a localização para receber oportunidades próximas.');
      const position = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.High });
      await providerApi.location(session.token, data.driver!.id, position.coords.latitude, position.coords.longitude);
      if (goOnline !== undefined) await providerApi.availability(session.token, data.driver!.id, goOnline);
    });
  };
  return <CustomerScreen title="Área do entregador">
    <ErrorNotice message={error} /><ErrorNotice message={actionError} />
    {loading && !data && <Text style={ui.muted}>Carregando perfil...</Text>}
    {data && !data.driver && <View style={ui.card}>
      <Text style={ui.heading}>Começar como entregador</Text>
      <Text style={ui.muted}>O cadastro básico habilita o ambiente de testes. A verificação documental ainda será adicionada.</Text>
      <Input label="Documento" value={document} onChangeText={setDocument} editable={!busy} maxLength={30} />
      <Input label="Veículo" value={vehicle} onChangeText={setVehicle} editable={!busy} maxLength={50} />
      <Action label={busy ? 'Cadastrando...' : 'Cadastrar como entregador'} disabled={busy || !document.trim() || !vehicle.trim()}
        onPress={() => void act(() => providerApi.registerDriver(session!.token, session!.userId, document.trim(), vehicle.trim()))} />
    </View>}
    {data?.driver && <>
      <View style={ui.card}>
        <Text style={ui.heading}>{data.driver.vehicleType}</Text>
        <Text style={ui.text}>{data.driver.isOnline ? 'Online e recebendo oportunidades' : 'Offline'}</Text>
        <Text style={ui.muted}>{data.driver.latitude !== null ? `Posição: ${data.driver.latitude.toFixed(5)}, ${data.driver.longitude!.toFixed(5)}` : 'Localização ainda não informada'}</Text>
        <Action label={busy ? 'Atualizando...' : data.driver.isOnline ? 'Ficar offline' : 'Atualizar localização e ficar online'} disabled={busy}
          onPress={() => data.driver!.isOnline
            ? void act(() => providerApi.availability(session!.token, data.driver!.id, false))
            : void updateLocation(true)} />
        {data.driver.isOnline && <Action label="Atualizar minha localização" disabled={busy} secondary onPress={() => void updateLocation()} />}
      </View>
      <Text style={ui.heading}>Entregas em andamento</Text>
      {data.activeDeliveries.length === 0 && <Text style={ui.muted}>Nenhuma entrega atribuída.</Text>}
      {data.activeDeliveries.map(delivery => {
        const next = nextStatus[delivery.status];
        return <View key={delivery.deliveryRequestId} style={ui.card}>
          <Text style={ui.heading}>{delivery.itemDescription}</Text>
          <Text style={ui.text}>{statusLabel[delivery.status] ?? delivery.status} · {money(delivery.acceptedPrice)}</Text>
          <Text style={ui.text}>Retirada: {delivery.pickupAddress}</Text>
          <Text style={ui.text}>Entrega: {delivery.deliveryAddress}</Text>
          {!!delivery.pickupInstructions && <Text style={ui.muted}>Instruções: {delivery.pickupInstructions}</Text>}
          {next?.pin && <Input label={`PIN de ${next.pin}`} value={pin} onChangeText={setPin} keyboardType="numeric" maxLength={4} editable={!busy} />}
          {next && <Action label={busy ? 'Atualizando...' : next.label} disabled={busy || (!!next.pin && !/^\d{4}$/.test(pin))}
            onPress={() => void act(() => providerApi.advance(session!.token, delivery.deliveryRequestId, next.value, next.pin ? pin : undefined))} />}
        </View>;
      })}
      <Text style={ui.heading}>Oportunidades próximas</Text>
      {!data.driver.isOnline && <Text style={ui.muted}>Fique online e compartilhe sua localização para ver oportunidades em até 3 km.</Text>}
      {data.driver.isOnline && data.opportunities.length === 0 && <Text style={ui.muted}>Nenhuma oportunidade compatível por perto.</Text>}
      {data.opportunities.map(item => <View key={item.deliveryRequestId} style={ui.card}>
        <Text style={ui.heading}>{item.itemDescription}</Text>
        <Text style={ui.text}>{item.pickupCity} → {item.deliveryCity}</Text>
        <Text style={ui.muted}>{item.distanceToPickupKm.toFixed(1)} km até a retirada · sugerido {money(item.suggestedPrice)}</Text>
        <Text style={ui.muted}>Faixa: {money(item.minSuggestedPrice)} a {money(item.maxSuggestedPrice)}</Text>
        {item.currentOfferId ? <Text style={ui.text}>Sua proposta: {money(item.currentOfferPrice!)} · expira às {new Date(item.currentOfferExpiresAt!).toLocaleTimeString('pt-BR')}</Text>
          : <Action label="Fazer proposta" disabled={busy || !!error} secondary onPress={() => { setOffer(item); setPrice(String(item.suggestedPrice)); }} />}
      </View>)}
      {offer && <View style={[ui.card, ui.selected]}>
        <Text style={ui.heading}>Proposta para {offer.itemDescription}</Text>
        <Input label="Valor em reais" value={price} onChangeText={setPrice} keyboardType="decimal-pad" editable={!busy} />
        <Text style={ui.muted}>A proposta expira em 2 minutos. O endereço completo só aparece após o cliente aceitar.</Text>
        <Action label={busy ? 'Enviando...' : 'Enviar proposta'} disabled={busy || !(Number(price.replace(',', '.')) > 0)}
          onPress={() => void act(() => providerApi.offer(session!.token, offer.deliveryRequestId, data.driver!.id, Number(price.replace(',', '.'))))} />
        <Action label="Cancelar" disabled={busy} secondary onPress={() => setOffer(null)} />
      </View>}
    </>}
    <Action label="Atualizar" onPress={refresh} secondary disabled={busy || loading} />
  </CustomerScreen>;
}
