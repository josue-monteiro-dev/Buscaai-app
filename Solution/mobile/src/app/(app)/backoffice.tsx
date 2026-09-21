import { Stack, useRouter } from 'expo-router';
import { Pressable, ScrollView, StyleSheet, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';

type RequestTone = 'warning' | 'info' | 'success';

const requests: Array<{
  id: string;
  item: string;
  route: string;
  mode: string;
  status: string;
  tone: RequestTone;
}> = [
  { id: 'BA-2048', item: 'Notebook preto', route: 'Centro → Vila Madalena', mode: 'Drone', status: 'Em análise', tone: 'warning' },
  { id: 'BA-2047', item: 'Chaves do escritório', route: 'Pinheiros → Moema', mode: 'Entregador', status: 'A caminho', tone: 'info' },
  { id: 'BA-2046', item: 'Documento', route: 'Aclimação → Saúde', mode: 'Entregador', status: 'Concluída', tone: 'success' },
];

export default function BackofficeScreen() {
  const router = useRouter();

  return (
    <ThemedView style={styles.page}>
      <Stack.Screen options={{ headerShown: false }} />
      <SafeAreaView style={styles.safeArea}>
        <ScrollView contentContainerStyle={styles.content} showsVerticalScrollIndicator={false}>
          <View style={styles.topbar}>
            <View style={styles.brandBlock}>
              <Pressable onPress={() => router.back()} accessibilityLabel="Voltar">
                <ThemedText style={styles.back}>‹</ThemedText>
              </Pressable>
              <View>
                <ThemedText style={styles.brand}>BUSCAAÍ</ThemedText>
                <ThemedText style={styles.brandCaption}>CONTROL ROOM</ThemedText>
              </View>
            </View>
            <View style={styles.operator}>
              <View style={styles.onlineDot} />
              <ThemedText style={styles.operatorText}>Operação online</ThemedText>
            </View>
          </View>
          <View style={styles.navbar}>
            <ThemedText style={styles.navActive}>Dashboard</ThemedText>
            <ThemedText style={styles.navItem}>Solicitações</ThemedText>
            <ThemedText style={styles.navItem}>Prestadores</ThemedText>
            <ThemedText style={styles.navItem}>Frota</ThemedText>
          </View>

          <View style={styles.headingRow}>
            <View>
              <ThemedText style={styles.kicker}>SEGUNDA, 14 SET 2026</ThemedText>
              <ThemedText style={styles.heading}>Visão geral</ThemedText>
              <ThemedText style={styles.subheading}>Acompanhe sua rede em tempo real.</ThemedText>
            </View>
            <View style={styles.liveBadge}><View style={styles.liveDot} /><ThemedText style={styles.liveText}>LIVE</ThemedText></View>
          </View>

          <View style={styles.kpiGrid}>
            <Kpi label="Solicitações hoje" value="128" delta="+12,8%" accent="#EF8F73" />
            <Kpi label="Em operação" value="24" delta="+4 agora" accent="#79C8B0" />
            <Kpi label="Tempo médio" value="38 min" delta="-6,4%" accent="#86A8E7" />
            <Kpi label="Satisfação" value="4,8" delta="de 5,0" accent="#D7B36A" />
          </View>

          <View style={styles.panel}>
            <View style={styles.panelHeader}>
              <View>
                <ThemedText style={styles.panelTitle}>Fluxo de solicitações</ThemedText>
                <ThemedText style={styles.panelCaption}>Volume operacional nas últimas 24 horas</ThemedText>
              </View>
              <ThemedText style={styles.filter}>24H ▾</ThemedText>
            </View>
            <View style={styles.chartArea}>
              <View style={styles.chartGrid}><View style={styles.gridLine} /><View style={styles.gridLine} /><View style={styles.gridLine} /><View style={styles.gridLine} /></View>
              <View style={styles.chartBars}>
                {[34, 48, 42, 68, 56, 74, 64, 88, 70, 94, 76, 100].map((height, index) => <View key={index} style={[styles.bar, { height: `${height}%` }, index === 9 && styles.barHighlight]} />)}
              </View>
            </View>
            <View style={styles.axis}><ThemedText style={styles.axisText}>00h</ThemedText><ThemedText style={styles.axisText}>06h</ThemedText><ThemedText style={styles.axisText}>12h</ThemedText><ThemedText style={styles.axisText}>18h</ThemedText><ThemedText style={styles.axisText}>agora</ThemedText></View>
          </View>

          <View style={styles.panel}>
            <View style={styles.panelHeader}>
              <View><ThemedText style={styles.panelTitle}>Solicitações recentes</ThemedText><ThemedText style={styles.panelCaption}>Demonstração visual do painel</ThemedText></View>
              <Pressable><ThemedText style={styles.link}>Ver todas →</ThemedText></Pressable>
            </View>
            {requests.map((request) => <RequestRow key={request.id} {...request} />)}
          </View>
        </ScrollView>
      </SafeAreaView>
    </ThemedView>
  );
}

function Kpi({ label, value, delta, accent }: { label: string; value: string; delta: string; accent: string }) {
  return <View style={styles.kpi}><View style={[styles.kpiAccent, { backgroundColor: accent }]} /><ThemedText style={styles.kpiLabel}>{label}</ThemedText><ThemedText style={styles.kpiValue}>{value}</ThemedText><ThemedText style={[styles.kpiDelta, { color: accent }]}>{delta}</ThemedText></View>;
}

function RequestRow({ id, item, route, mode, status, tone }: (typeof requests)[number]) {
  return (
    <View style={styles.requestRow}>
      <View style={styles.requestMain}>
        <ThemedText style={styles.requestId}>{id}</ThemedText>
        <ThemedText style={styles.requestItem}>{item}</ThemedText>
        <ThemedText style={styles.requestRoute}>{route}</ThemedText>
      </View>
      <View style={styles.requestMeta}>
        <ThemedText style={styles.mode}>{mode}</ThemedText>
        <ThemedText style={[styles.status, tone === 'warning' ? styles.warning : tone === 'info' ? styles.info : styles.success]}>{status}</ThemedText>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  page: { flex: 1, backgroundColor: '#F4F6FA' },
  safeArea: { flex: 1 },
  content: { padding: 20, paddingBottom: 42, gap: 18 },
  topbar: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingBottom: 10 },
  brandBlock: { flexDirection: 'row', alignItems: 'center', gap: 12 },
  back: { color: '#67748E', fontSize: 34, lineHeight: 30 },
  brand: { color: '#344767', fontSize: 16, fontWeight: '800', letterSpacing: 1.4 },
  brandCaption: { color: '#8392AB', fontSize: 9, fontWeight: '700', letterSpacing: 1.4, marginTop: 2 },
  operator: { flexDirection: 'row', alignItems: 'center', gap: 6, backgroundColor: '#FFFFFF', borderRadius: 20, paddingHorizontal: 10, paddingVertical: 7, shadowColor: '#172B4D', shadowOpacity: 0.08, shadowRadius: 8, elevation: 2 },
  onlineDot: { width: 7, height: 7, borderRadius: 4, backgroundColor: '#2DCE89' },
  operatorText: { color: '#67748E', fontSize: 10 },
  navbar: { flexDirection: 'row', gap: 20, borderBottomWidth: 1, borderBottomColor: '#E4E8F0', paddingBottom: 14, marginBottom: 6 },
  navActive: { color: '#5E72E4', fontSize: 12, fontWeight: '800' },
  navItem: { color: '#8392AB', fontSize: 12 },
  headingRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'flex-start', marginTop: 12 },
  kicker: { color: '#8392AB', fontSize: 10, letterSpacing: 1.1, fontWeight: '700' },
  heading: { color: '#344767', fontSize: 32, lineHeight: 38, fontWeight: '800', marginTop: 5 },
  subheading: { color: '#67748E', fontSize: 14, marginTop: 5 },
  liveBadge: { flexDirection: 'row', alignItems: 'center', gap: 5, borderWidth: 1, borderColor: '#B8E7D3', borderRadius: 5, paddingHorizontal: 8, paddingVertical: 5, backgroundColor: '#F0FBF6' },
  liveDot: { width: 6, height: 6, borderRadius: 3, backgroundColor: '#2DCE89' },
  liveText: { color: '#2DCE89', fontSize: 10, fontWeight: '800', letterSpacing: 1 },
  kpiGrid: { flexDirection: 'row', flexWrap: 'wrap', gap: 10 },
  kpi: { backgroundColor: '#FFFFFF', borderRadius: 8, padding: 14, width: '48%', minHeight: 120, overflow: 'hidden', shadowColor: '#172B4D', shadowOpacity: 0.08, shadowRadius: 12, elevation: 2 },
  kpiAccent: { width: 26, height: 3, borderRadius: 2, marginBottom: 15 },
  kpiLabel: { color: '#8392AB', fontSize: 12 },
  kpiValue: { color: '#344767', fontSize: 26, fontWeight: '800', marginTop: 8 },
  kpiDelta: { fontSize: 11, fontWeight: '700', marginTop: 5 },
  panel: { backgroundColor: '#FFFFFF', borderRadius: 8, padding: 16, shadowColor: '#172B4D', shadowOpacity: 0.08, shadowRadius: 12, elevation: 2 },
  panelHeader: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 18 },
  panelTitle: { color: '#344767', fontSize: 16, fontWeight: '700' },
  panelCaption: { color: '#8392AB', fontSize: 11, marginTop: 4 },
  filter: { color: '#67748E', borderWidth: 1, borderColor: '#E4E8F0', borderRadius: 4, paddingHorizontal: 8, paddingVertical: 5, fontSize: 10 },
  chartArea: { height: 150, position: 'relative' },
  chartGrid: { position: 'absolute', left: 0, right: 0, top: 0, bottom: 0, justifyContent: 'space-between' },
  gridLine: { height: 1, backgroundColor: '#EEF1F6' },
  chartBars: { position: 'absolute', left: 5, right: 5, top: 5, bottom: 0, flexDirection: 'row', alignItems: 'flex-end', justifyContent: 'space-around', gap: 5 },
  bar: { flex: 1, maxWidth: 16, backgroundColor: '#AEBBEA', borderRadius: 3 },
  barHighlight: { backgroundColor: '#5E72E4' },
  axis: { flexDirection: 'row', justifyContent: 'space-between', marginTop: 9 },
  axisText: { color: '#8392AB', fontSize: 9 },
  link: { color: '#5E72E4', fontSize: 11, fontWeight: '700' },
  requestRow: { flexDirection: 'row', justifyContent: 'space-between', borderTopWidth: 1, borderTopColor: '#EEF1F6', paddingVertical: 13 },
  requestMain: { flex: 1 },
  requestId: { color: '#8392AB', fontSize: 10, fontWeight: '700', letterSpacing: 0.7 },
  requestItem: { color: '#344767', fontSize: 14, fontWeight: '700', marginTop: 4 },
  requestRoute: { color: '#67748E', fontSize: 11, marginTop: 3 },
  requestMeta: { alignItems: 'flex-end', gap: 8 },
  mode: { color: '#67748E', fontSize: 11 },
  status: { borderRadius: 4, paddingHorizontal: 7, paddingVertical: 4, fontSize: 10, fontWeight: '700' },
  warning: { color: '#E5BE70', backgroundColor: '#3D3426' },
  info: { color: '#86A8E7', backgroundColor: '#29354C' },
  success: { color: '#79C8B0', backgroundColor: '#263C38' },
});