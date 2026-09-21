// Base URL da API BuscaAí. Em dev físico/emulador, sobrescreva via EXPO_PUBLIC_API_URL
// (ex.: http://10.0.2.2:8080 no emulador Android, ou o IP da máquina na rede local).
export const API_BASE_URL = process.env.EXPO_PUBLIC_API_URL ?? 'http://localhost:8080';
