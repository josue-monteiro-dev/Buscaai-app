import { useCallback, useRef, useState } from 'react';
import { Text, View } from 'react-native';
import * as Location from 'expo-location';
import { Action, CustomerScreen, ErrorNotice, Input, ui } from '@/components/customer-ui';
import { useCustomerQuery } from '@/hooks/use-customer-query';
import { useAuth } from '@/lib/auth-context';
import { addressLabel, customerApi, errorMessage } from '@/lib/customer-api';

const blank = { street: '', number: '', complement: '', city: '', state: '', zipCode: '', latitude: '', longitude: '' };
export default function AddressesScreen() {
  const { session } = useAuth();
  const load = useCallback((signal: AbortSignal) => customerApi.addresses(session!.token, signal), [session?.token]);
  const { data, error, loading, refresh } = useCustomerQuery(load);
  const [form, setForm] = useState(blank);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [locating, setLocating] = useState(false);
  const [saved, setSaved] = useState(false);
  const busy = useRef(false);
  const update = (key: keyof typeof blank, value: string) => { setForm(current => ({ ...current, [key]: value })); setSaved(false); };
  const locate = async () => {
    setLocating(true); setFormError(null);
    try {
      const permission = await Location.requestForegroundPermissionsAsync();
      if (!permission.granted) throw new Error('Localização não autorizada. Informe as coordenadas do endereço.');
      const position = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.High });
      setForm(current => ({ ...current, latitude: String(position.coords.latitude), longitude: String(position.coords.longitude) }));
    } catch (err) { setFormError(errorMessage(err)); }
    finally { setLocating(false); }
  };
  const save = async () => {
    if (busy.current || !session) return;
    setFormError(null); setSaved(false);
    const latitude = Number(form.latitude.replace(',', '.'));
    const longitude = Number(form.longitude.replace(',', '.'));
    if (['street', 'number', 'city', 'state', 'zipCode', 'latitude', 'longitude'].some(key => !form[key as keyof typeof blank].trim())
      || !Number.isFinite(latitude) || !Number.isFinite(longitude) || Math.abs(latitude) > 90 || Math.abs(longitude) > 180) {
      setFormError('Preencha o endereço e informe uma latitude e longitude válidas.'); return;
    }
    busy.current = true; setSaving(true);
    try {
      await customerApi.saveAddress(session.token, { ...form, state: form.state.trim().toUpperCase(), latitude, longitude });
      setForm(blank); setSaved(true); refresh();
    } catch (err) { setFormError(errorMessage(err)); }
    finally { busy.current = false; setSaving(false); }
  };
  return <CustomerScreen title="Meus endereços">
    <ErrorNotice message={error} />
    {loading && <Text style={ui.muted}>Carregando endereços...</Text>}
    {data?.map(address => <View key={address.id} style={ui.card}><Text style={ui.text}>{addressLabel(address)}</Text><Text style={ui.muted}>CEP {address.zipCode}</Text></View>)}
    {data?.length === 0 && <Text style={ui.muted}>Salve os locais de retirada e entrega para criar sua primeira busca.</Text>}
    {error && <Action label="Tentar carregar novamente" onPress={refresh} secondary />}
    <Text style={ui.heading}>Salvar novo endereço</Text>
    {(['street', 'number', 'complement', 'city', 'state', 'zipCode'] as const).map(key => <Input key={key}
      label={{ street: 'Rua', number: 'Número', complement: 'Complemento (opcional)', city: 'Cidade', state: 'UF', zipCode: 'CEP' }[key]}
      value={form[key]} onChangeText={value => update(key, value)} editable={!saving}
      autoCapitalize={key === 'state' ? 'characters' : 'sentences'} />)}
    <Text style={ui.muted}>A localização é usada para calcular distância e encontrar prestadores. Use sua posição atual somente se estiver neste endereço.</Text>
    <Action label={locating ? 'Obtendo localização...' : 'Usar minha localização atual'} onPress={() => void locate()} disabled={locating || saving} secondary />
    <Input label="Latitude" value={form.latitude} onChangeText={value => update('latitude', value)} editable={!saving && !locating} placeholder="Ex.: -23.5505" />
    <Input label="Longitude" value={form.longitude} onChangeText={value => update('longitude', value)} editable={!saving && !locating} placeholder="Ex.: -46.6333" />
    <ErrorNotice message={formError} />
    {saved && <Text style={ui.text}>Endereço salvo. Ele já pode ser selecionado em uma nova busca.</Text>}
    <Action label={saving ? 'Salvando...' : 'Salvar endereço'} onPress={() => void save()} disabled={saving || locating} />
  </CustomerScreen>;
}
