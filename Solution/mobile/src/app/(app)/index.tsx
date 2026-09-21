import { Link } from 'expo-router';
import { Pressable, ScrollView, StyleSheet, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { useAuth } from '@/lib/auth-context';

export default function HomeScreen() {
  const { session, logout } = useAuth();

  return (
    <ThemedView style={styles.container}>
      <SafeAreaView style={styles.safeArea}>
        <ScrollView contentContainerStyle={styles.content} showsVerticalScrollIndicator={false}>
          <View style={styles.topbar}>
            <View>
              <ThemedText type="smallBold" style={styles.eyebrow}>BUSCAAÍ / PAINEL</ThemedText>
              <ThemedText style={styles.greeting}>Olá, {session?.name?.split(' ')[0] ?? 'por aí'}.</ThemedText>
            </View>
            <Pressable style={styles.avatar} onPress={() => logout()} accessibilityLabel="Sair da conta">
              <ThemedText style={styles.avatarText}>{session?.name?.charAt(0).toUpperCase() ?? 'B'}</ThemedText>
            </Pressable>
          </View>

          <View style={styles.hero}>
            <View style={styles.heroOrb} />
            <ThemedText style={styles.heroKicker}>LOGÍSTICA SOB DEMANDA</ThemedText>
            <ThemedText style={styles.title}>Seu item, no lugar certo.</ThemedText>
            <ThemedText style={styles.subtitle}>Conte com uma rede de pessoas e drones para resolver a retirada sem complicação.</ThemedText>
            <Link href={'/(app)/request' as never} asChild>
              <Pressable style={styles.primaryButton}>
                <ThemedText style={styles.primaryButtonText}>+  Nova busca</ThemedText>
              </Pressable>
            </Link>
          </View>

          <View style={styles.sectionHeading}>
            <ThemedText type="smallBold" style={styles.sectionTitle}>Suas buscas</ThemedText>
          </View>
          <Link href={'/(app)/history' as never} asChild>
            <Pressable style={shortcutStyles.card}>
              <ThemedText style={shortcutStyles.title}>Histórico e entregas em andamento →</ThemedText>
              <ThemedText type="small" style={shortcutStyles.detail}>Consulte preços, propostas e status de cada busca.</ThemedText>
            </Pressable>
          </Link>

          <View style={styles.sectionHeading}>
            <ThemedText type="smallBold" style={styles.sectionTitle}>Atalhos</ThemedText>
          </View>
          <View style={styles.shortcutRow}>
            <Link href={'/(app)/provider' as never} asChild>
              <Pressable style={shortcutStyles.card}>
                <ThemedText style={shortcutStyles.mark}>↗</ThemedText>
                <ThemedText style={shortcutStyles.title}>Entregar</ThemedText>
                <ThemedText type="small" style={shortcutStyles.detail}>Oportunidades e entregas</ThemedText>
              </Pressable>
            </Link>
            <Link href={'/(app)/addresses' as never} asChild>
              <Pressable style={shortcutStyles.card}>
                <ThemedText style={shortcutStyles.mark}>⌖</ThemedText>
                <ThemedText style={shortcutStyles.title}>Endereços</ThemedText>
                <ThemedText type="small" style={shortcutStyles.detail}>Locais salvos</ThemedText>
              </Pressable>
            </Link>
          </View>
          <ThemedText type="small" style={styles.accountLabel}>{session?.email}</ThemedText>
        </ScrollView>
      </SafeAreaView>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#F4F7F8' },
  safeArea: { flex: 1 },
  content: { padding: 22, paddingBottom: 40, gap: 18 },
  topbar: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  eyebrow: { color: '#60727A', letterSpacing: 1.5, fontSize: 11 },
  greeting: { color: '#102D36', fontSize: 22, fontWeight: '700', marginTop: 4 },
  avatar: { width: 42, height: 42, borderRadius: 21, backgroundColor: '#102D36', alignItems: 'center', justifyContent: 'center' },
  avatarText: { color: '#F7B89C', fontSize: 18, fontWeight: '800' },
  hero: { overflow: 'hidden', borderRadius: 18, padding: 22, backgroundColor: '#102D36', minHeight: 250, justifyContent: 'flex-end' },
  heroOrb: { position: 'absolute', width: 180, height: 180, borderRadius: 90, right: -55, top: -50, backgroundColor: '#1E4B55', opacity: 0.8 },
  heroKicker: { color: '#F7B89C', fontSize: 11, fontWeight: '800', letterSpacing: 1.2, marginBottom: 9 },
  title: { color: '#F7F5EF', fontSize: 34, lineHeight: 38, fontWeight: '800', maxWidth: 300 },
  subtitle: { color: '#BCD0D2', fontSize: 15, lineHeight: 21, marginTop: 10, marginBottom: 18, maxWidth: 310 },
  primaryButton: {
    backgroundColor: '#F7B89C', borderRadius: 8, paddingVertical: 13, paddingHorizontal: 18, alignSelf: 'flex-start',
  },
  primaryButtonText: { color: '#102D36', fontWeight: '800', fontSize: 15 },
  sectionHeading: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginTop: 4 },
  sectionTitle: { color: '#102D36', fontSize: 17 },
  sectionMeta: { color: '#87959A', fontSize: 10, letterSpacing: 1 },
  statsRow: { flexDirection: 'row', gap: 12 },
  statCard: { flex: 1, borderRadius: 14, padding: 17, minHeight: 105, justifyContent: 'space-between' },
  statCardLight: { backgroundColor: '#FFFFFF' },
  statCardCoral: { backgroundColor: '#F7B89C' },
  statNumber: { color: '#102D36', fontSize: 32, fontWeight: '800' },
  statLabel: { color: '#60727A', fontSize: 12 },
  shortcutRow: { flexDirection: 'row', gap: 12 },
  accountLabel: { color: '#87959A', marginTop: 6 },
});

const shortcutStyles = StyleSheet.create({
  card: { flex: 1, backgroundColor: '#FFFFFF', borderRadius: 14, padding: 16, minHeight: 112 },
  mark: { color: '#208AEF', fontSize: 25, marginBottom: 12 },
  title: { color: '#102D36', fontSize: 15, fontWeight: '800' },
  detail: { color: '#87959A', fontSize: 12, marginTop: 3 },
});
