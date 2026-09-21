import { useRouter } from 'expo-router';
import { useCallback, useState } from 'react';
import { Pressable, Text, View } from 'react-native';
import { Action, CustomerScreen, ErrorNotice, ui } from '@/components/customer-ui';
import { useCustomerQuery } from '@/hooks/use-customer-query';
import { useAuth } from '@/lib/auth-context';
import { customerApi, money, statusLabel } from '@/lib/customer-api';

export default function HistoryScreen() {
  const { session } = useAuth();
  const router = useRouter();
  const [page, setPage] = useState(1);
  const load = useCallback((signal: AbortSignal) => customerApi.history(session!.token, page, signal), [session?.token, page]);
  const { data, error, loading, refresh } = useCustomerQuery(load);
  return <CustomerScreen title="Minhas buscas">
    <Action label="Nova busca" onPress={() => router.push('/(app)/request' as never)} />
    <ErrorNotice message={error} />
    {loading && <Text style={ui.muted}>Carregando buscas...</Text>}
    {data?.items.length === 0 && <Text style={ui.text}>{page === 1 ? 'Você ainda não criou uma busca.' : 'Não há buscas nesta página.'}</Text>}
    {data?.items.map(request => <Pressable key={request.id} accessibilityRole="button" style={ui.card}
      onPress={() => router.push({ pathname: '/(app)/delivery/[id]', params: { id: request.id } } as never)}>
      <Text style={ui.heading}>{request.itemDescription}</Text>
      <Text style={ui.text}>{statusLabel[request.status] ?? request.status}</Text>
      <Text style={ui.muted}>{request.deliveryMode === 'Drone' ? 'Drone' : 'Entregador'} · {new Date(request.createdAt).toLocaleString('pt-BR')}</Text>
      <Text style={ui.text}>{request.acceptedPrice !== null ? 'Valor aceito' : 'Preço sugerido'}: {money(request.acceptedPrice ?? request.suggestedPrice)}</Text>
      <Text style={ui.link}>Ver detalhes e propostas →</Text>
    </Pressable>)}
    <View style={ui.row}>
      <Action label="Anterior" secondary disabled={page === 1 || loading} onPress={() => setPage(value => value - 1)} />
      <Action label="Próxima" secondary disabled={!data?.hasMore || loading} onPress={() => setPage(value => value + 1)} />
    </View>
    <Text style={ui.muted}>Página {page}</Text>
    <Action label="Atualizar" secondary onPress={refresh} disabled={loading} />
  </CustomerScreen>;
}
