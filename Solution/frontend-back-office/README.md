# BuscaAi Back Office

Painel administrativo em React + TypeScript + Vite para operacao do BuscaAi.

## Scripts

- `npm run dev`: inicia o ambiente de desenvolvimento
- `npm run build`: gera build de producao
- `npm run preview`: publica a build localmente

## Variaveis de ambiente

Crie um arquivo `.env` (ou `.env.local`) com:

```bash
VITE_API_BASE_URL=http://localhost:8080
# Opcional. Se omitido, usa `${VITE_API_BASE_URL}/hubs/operations`.
VITE_SIGNALR_HUB_URL=http://localhost:8080/hubs/operations
```

## Realtime de operacoes

A pagina carrega as ultimas 50 solicitacoes de `GET /api/operations/requests`, com o JWT da sessao. Recarrega o snapshot ao conectar/reconectar, receber um evento de status e a cada 30 segundos. O botao de atualizacao permite tentar novamente apos falhas. A rota mostra as cidades de origem/destino e a coluna de data representa a criacao da solicitacao. Dados de exemplo foram removidos desta pagina.

A pagina de operacoes conecta no hub SignalR autenticado em `/hubs/operations` usando o JWT da sessao. O acesso e permitido para usuarios `Admin`, `Ops` e `Support`. Ela recebe eventos em tempo real de:

- status de solicitacoes
- localizacao de entregadores
- telemetria de drones
