import { useRouter } from 'expo-router';
import type { PropsWithChildren } from 'react';
import { Pressable, ScrollView, StyleSheet, Text, TextInput, type TextInputProps, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

export function CustomerScreen({ title, children }: PropsWithChildren<{ title: string }>) {
  const router = useRouter();
  return <SafeAreaView style={ui.screen}><ScrollView contentContainerStyle={ui.content} keyboardShouldPersistTaps="handled">
    <Pressable accessibilityRole="button" onPress={() => router.canGoBack() ? router.back() : router.replace('/(app)' as never)}><Text style={ui.link}>‹ Voltar</Text></Pressable>
    <Text style={ui.title}>{title}</Text>{children}
  </ScrollView></SafeAreaView>;
}
export function Action({ label, onPress, disabled = false, secondary = false }: {
  label: string; onPress: () => void; disabled?: boolean; secondary?: boolean;
}) {
  return <Pressable accessibilityRole="button" accessibilityState={{ disabled }} disabled={disabled} onPress={onPress}
    style={[ui.button, secondary && ui.secondary, disabled && { opacity: 0.5 }]}>
    <Text style={[ui.buttonText, secondary && { color: '#102D36' }]}>{label}</Text>
  </Pressable>;
}
export function Input({ label, ...props }: TextInputProps & { label: string }) {
  return <View style={{ gap: 6 }}><Text style={ui.label}>{label}</Text>
    <TextInput accessibilityLabel={label} placeholderTextColor="#75868B" style={ui.input} {...props} /></View>;
}
export function ErrorNotice({ message }: { message: string | null }) {
  return message ? <Text accessibilityRole="alert" style={ui.error}>{message}</Text> : null;
}
export const ui = StyleSheet.create({
  screen: { flex: 1, backgroundColor: '#F4F7F8' },
  content: { padding: 22, paddingBottom: 48, gap: 16, maxWidth: 720, width: '100%', alignSelf: 'center' },
  title: { color: '#102D36', fontSize: 30, fontWeight: '800' },
  heading: { color: '#102D36', fontSize: 19, fontWeight: '700' },
  text: { color: '#102D36', fontSize: 16, lineHeight: 23 },
  muted: { color: '#60727A', fontSize: 14, lineHeight: 21 },
  label: { color: '#102D36', fontWeight: '600', fontSize: 15 },
  link: { color: '#155D87', fontSize: 16, paddingVertical: 8 },
  card: { padding: 18, borderRadius: 14, backgroundColor: '#FFFFFF', gap: 10 },
  selected: { borderColor: '#155D87', borderWidth: 2, backgroundColor: '#E4F0F0' },
  input: { padding: 13, borderWidth: 1, borderColor: '#B8C9CD', borderRadius: 9, backgroundColor: '#FFFFFF', color: '#102D36', fontSize: 16 },
  button: { backgroundColor: '#102D36', borderRadius: 10, padding: 16, alignItems: 'center' },
  secondary: { backgroundColor: '#E2EBEE' },
  buttonText: { color: '#FFFFFF', fontSize: 16, fontWeight: '700' },
  error: { color: '#A51D2D', lineHeight: 21, fontSize: 14 },
  row: { flexDirection: 'row', gap: 10, flexWrap: 'wrap' },
});
