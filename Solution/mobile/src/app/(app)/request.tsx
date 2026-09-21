import { useRouter } from 'expo-router';
import { useCallback, useRef, useState } from 'react';
import { Pressable, Text, View } from 'react-native';
import { Action, CustomerScreen, ErrorNotice, Input, ui } from '@/components/customer-ui';
import { useCustomerQuery } from '@/hooks/use-customer-query';
import { useAuth } from '@/lib/auth-context';
import { addressLabel, customerApi, deliveryPins, errorMessage, type CreatedDelivery } from '@/lib/customer-api';

export default function RequestScreen() {
  const router = useRouter();
  const { session } = useAuth();
  const load = useCallback((signal: AbortSignal) => customerApi.addresses(session!.token, signal), [session?.token]);
  const { data: addresses, error, loading, refresh } = useCustomerQuery(load);
  const [pickup, setPickup] = useState('');
  const [destination, setDestination] = useState('');
  const [item, setItem] = useState('');
  const [weight, setWeight] = useState('');
  const [instructions, setInstructions] = useState('');
  const [mode, setMode] = useState(0);
  const [reviewing, setReviewing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [created, setCreated] = useState<CreatedDelivery | null>(null);
  const [message, setMessage] = useState<string | null>(null);
  const busy = useRef(false);
  const review = () => {
    const grams = Number(weight.replace(',', '.'));
    if (!pickup || !destination || pickup === destination || !item.trim()) {
      setMessage('Escolha endereços diferentes para retirada e entrega e descreva o item.'); return;
    }
    if ((mode === 1 && !weight.trim()) || (weight.trim() && (!Number.isInteger(grams) || grams <= 0)) || (mode === 1 && grams > 2000)) {
      setMessage('Informe o peso em gramas inteiras e positivas. Drones aceitam até 2.000 g.'); return;
    }
    setMessage(null); setReviewing(true);
  };
  const submit = async () => {
    if (busy.current || created || !session) return;
    busy.current = true; setSaving(true); setMessage(null);
    try {
      const result = await customerApi.create(session.token, {
        customerId: session.userId, pickupAddressId: pickup, deliveryAddressId: destination,
        itemDescription: item.trim(), itemCategory: 6, deliveryMode: mode,
        itemWeightGrams: weight.trim() ? Number(weight.replace(',', '.')) : null, pickupInstructions: instructions.trim(),
      });
      setCreated(result);
      try { await deliveryPins.save(session.userId, result.id, result); }
      catch { setMessage('Busca criada, mas não foi possível salvar os PINs neste aparelho. Anote os códigos abaixo antes de sair.'); }
    } catch (err) { setMessage(`${errorMessage(err)} Se a conexão caiu, confira o histórico antes de tentar enviar novamente.`); }
    finally { busy.current = false; setSaving(false); }
  };
  if (created) return <CustomerScreen title="Busca criada">
    <Text style={ui.text}>Guarde seus códigos. Compartilhe cada PIN apenas no momento da retirada ou entrega.</Text>
    <View style={ui.card}><Text style={ui.heading}>Retirada: {created.pickupPin}</Text><Text style={ui.heading}>Entrega: {created.deliveryPin}</Text></View>
    <Text style={ui.muted}>Os códigos ficam disponíveis neste aparelho. Eles não podem ser recuperados em outro dispositivo.</Text>
    <ErrorNotice message={message} />
    <Action label="Ver preço e acompanhar propostas" onPress={() => router.replace({ pathname: '/(app)/delivery/[id]', params: { id: created.id } } as never)} />
  </CustomerScreen>;
  return <CustomerScreen title={reviewing ? 'Revise sua busca' : 'Nova busca'}>
    <ErrorNotice message={error ?? message} />
    {reviewing ? <View style={ui.card}>
      <Text style={ui.heading}>{item}</Text>
      <Text style={ui.text}>Retirada: {addressLabel(addresses?.find(x => x.id === pickup) ?? null)}</Text>
      <Text style={ui.text}>Entrega: {addressLabel(addresses?.find(x => x.id === destination) ?? null)}</Text>
      <Text style={ui.text}>{mode === 1 ? 'Drone' : 'Entregador'}{weight ? ` · ${weight} g` : ''}</Text>
      {!!instructions && <Text style={ui.muted}>{instructions}</Text>}
      <Text style={ui.muted}>O preço sugerido será exibido após o envio. Você poderá comparar propostas antes de aceitar uma.</Text>
    </View> : <>
      {loading && <Text style={ui.muted}>Carregando endereços...</Text>}
      {error && <Action label="Tentar novamente" onPress={refresh} secondary />}
      <Action label="Cadastrar endereço" onPress={() => router.push('/(app)/addresses' as never)} secondary />
      {addresses?.length === 0 && <Text style={ui.muted}>Cadastre os locais de retirada e entrega para continuar.</Text>}
      {(['Retirada', 'Entrega'] as const).map((label, index) => <View key={label} style={{ gap: 8 }}>
        <Text style={ui.heading}>{label}</Text>
        {addresses?.map(address => <Pressable key={address.id} accessibilityRole="radio"
          accessibilityState={{ checked: (index === 0 ? pickup : destination) === address.id }}
          onPress={() => index === 0 ? setPickup(address.id) : setDestination(address.id)}
          style={[ui.card, (index === 0 ? pickup : destination) === address.id && ui.selected]}>
          <Text style={ui.text}>{addressLabel(address)}</Text>
        </Pressable>)}
      </View>)}
      <Input label="O que vamos buscar?" value={item} onChangeText={setItem} maxLength={500} placeholder="Ex.: notebook preto" />
      <View style={ui.row}>{['Entregador', 'Drone'].map((label, index) => <Action key={label} label={`${mode === index ? '✓ ' : ''}${label}`} onPress={() => setMode(index)} secondary={mode !== index} />)}</View>
      <Input label={mode === 1 ? 'Peso em gramas (obrigatório)' : 'Peso em gramas (opcional)'} value={weight} onChangeText={setWeight} keyboardType="numeric" />
      <Input label="Instruções de retirada (opcional)" value={instructions} onChangeText={setInstructions} multiline maxLength={1000} />
    </>}
    {reviewing ? <>
      <Action label={saving ? 'Enviando...' : 'Enviar busca'} onPress={() => void submit()} disabled={saving} />
      <Action label="Editar" onPress={() => setReviewing(false)} disabled={saving} secondary />
      <Action label="Consultar histórico" onPress={() => router.push('/(app)/history' as never)} disabled={saving} secondary />
    </> : <Action label="Revisar busca" onPress={review} disabled={loading || !addresses?.length} />}
  </CustomerScreen>;
}
