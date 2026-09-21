export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:8080'

function normalizeBaseUrl(value: string): string {
	return value.endsWith('/') ? value.slice(0, -1) : value
}

export const SIGNALR_HUB_URL =
	import.meta.env.VITE_SIGNALR_HUB_URL ?? `${normalizeBaseUrl(API_BASE_URL)}/hubs/operations`
