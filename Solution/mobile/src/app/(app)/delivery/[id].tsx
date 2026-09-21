import { useLocalSearchParams } from 'expo-router';
import { useCallback, useEffect, useRef, useState } from 'react';
import { Text, View } from 'react-native';
import { Action, CustomerScreen, ErrorNotice, ui } from '@/components/customer-ui';
import { useCustomerQuery } from '@/hooks/use-customer-query';
import { useAuth } from '@/lib/auth-context';
import { addressLabel, customerApi, deliveryPins, errorMessage, money, statusLabel, type DeliveryPins, type Offer } from '@/lib/customer-api';

export default function DeliveryScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const { session } = useAuth();
  const load = useCallback(async (signal: AbortSignal) => {
    const [delivery, offers] = await Promise.all([customerApi.detail(session!.token, id, signal), customerApi.offers(session!.token, id, signal)]);
    return { delivery, offers };
  }, [session?.token, id]);
  const { data, error, loading, refresh } = useCustomerQuery(load, 10000);
  const [pins, setPins] = useState<DeliveryPins | null>(null);
  const [selected, setSelected] = useState<Offer | null>(null);
  const [accepting, setAccepting] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const busy = useRef(false);
  useEffect(() => {
    let active = true;
    setPins(null); setSelected(null); setActionError(null);
    if (session) void deliveryPins.read(session.userId, id).then(value => { if (active) setPins(value); }).catch(() => undefined);
    return () => { active = false; };
  }, [session?.userId, id]);
  const accept = async () => {
    if (!session || !selected || busy.current) return;
    busy.current = true; setAccepting(true); setActionError(null);
    try { await customerApi.accept(session.token, id, selected.id); setSelected(null); refresh(); }
    catch (err) { setActionError(errorMessage(err)); setSelected(null); refresh(); }
    finally { busy.current = false; setAccepting(false); }
  };
  const delivery = data?.delivery;
  const canAccept = !!delivery && ['SearchingProvider', 'ReceivingOffers'].includes(delivery.status);
  const pending = data?.offers.filter(offer => offer.status === 0 && Date.parse(offer.expiresAt) > Date.now()) ?? [];
  const selectedValid = selected && pending.some(offer => offer.id === selected.id);
  return <CustomerScreen title="Acompanhar busca">
    <ErrorNotice message={error} /><ErrorNotice message={actionError} />
    {loading && !data && <Text style={ui.muted}>Carregando busca...</Text>}
    {delivery && <>
      <View style={ui.card}>
        <Text style={ui.heading}>{delivery.itemDescription}</Text>
        <Text style={ui.text}>{statusLabel[delivery.status] ?? delivery.status}</Text>
        <Text style={ui.muted}>{delivery.deliveryMode === 'Drone' ? 'Drone' : 'Entregador'} · {new Date(delivery.createdAt).toLocaleString('pt-BR')}</Text>
        <Text style={ui.text}>Retirada: {addressLabel(delivery.pickupAddress)}</Text>
        <Text style={ui.text}>Entrega: {addressLabel(delivery.deliveryAddress)}</Text>
        {!!delivery.pickupInstructions && <Text style={ui.muted}>{delivery.pickupInstructions}</Text>}
        <Text style={ui.heading}>{delivery.acceptedPrice !== null ? 'Valor aceito' : 'Preço sugerido'}: {money(delivery.acceptedPrice ?? delivery.suggestedPrice)}</Text>
        {delivery.acceptedPrice === null && <Text style={ui.muted}>Faixa sugerida: {money(delivery.minSuggestedPrice)} a {money(delivery.maxSuggestedPrice)}</Text>}
      </View>
      {!['Delivered', 'Cancelled'].includes(delivery.status) && <View style={ui.card}>
        <Text style={ui.heading}>Códigos de confirmação</Text>
        {pins ? <><Text style={ui.text}>Retirada: {pins.pickupPin}</Text><Text style={ui.text}>Entrega: {pins.deliveryPin}</Text>
          <Text style={ui.muted}>Compartilhe cada código somente no momento correspondente.</Text></>
          : <Text style={ui.muted}>Os PINs não estão salvos neste aparelho. Consulte os códigos apresentados quando a busca foi criada.</Text>}
      </View>}
      {canAccept && <>
        <Text style={ui.heading}>Propostas disponíveis</Text>
        {pending.length === 0 && <Text style={ui.muted}>Nenhuma proposta disponível. Aguardando prestadores.</Text>}
        {pending.map(offer => <View key={offer.id} style={ui.card}>
          <Text style={ui.heading}>{money(offer.proposedPrice)}</Text>
          <Text style={ui.muted}>Prestador {offer.providerId.slice(0, 8)} · válida até {new Date(offer.expiresAt).toLocaleTimeString('pt-BR')}</Text>
          <Action label="Escolher proposta" disabled={accepting || !!error} onPress={() => setSelected(offer)} secondary />
        </View>)}
        {selected && <View style={[ui.card, ui.selected]}>
          <Text style={ui.text}>Aceitar a proposta de {money(selected.proposedPrice)}? As demais propostas pendentes serão rejeitadas.</Text>
          <Action label={accepting ? 'Aceitando...' : 'Confirmar aceite'} disabled={accepting || !selectedValid || !!error} onPress={() => void accept()} />
          <Action label="Voltar às propostas" disabled={accepting} onPress={() => setSelected(null)} secondary />
          {!selectedValid && <Text style={ui.error}>Esta proposta não está mais disponível.</Text>}
        </View>}
      </>}
    </>}
    <Text style={ui.muted}>Status e propostas são consultados a cada 10 segundos enquanto esta tela estiver aberta.</Text>
    <Action label="Atualizar agora" secondary onPress={refresh} disabled={loading || accepting} />
  </CustomerScreen>;
}
