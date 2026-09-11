# BuscaAí

MVP de marketplace para retirada e entrega sob demanda. O cliente informa os endereços, descreve o item e escolhe entre entrega por entregador humano ou drone autônomo.

O backend é uma API ASP.NET Core organizada em Clean Architecture, com PostgreSQL para persistência, Redis GEO para matching geográfico e suporte inicial a propostas, telemetria, plano de voo e confirmação da entrega por PIN.

> Repositório privado de desenvolvimento. As integrações reais de pagamento, autenticação, clima, UTM/ANAC e telemetria de drones ainda são pontos de extensão do MVP.

## Stack

- .NET 8 e ASP.NET Core Web API
- C# com nullable reference types e implicit usings
- MediatR para commands/queries
- FluentValidation para validação de entrada
- Entity Framework Core 8
- PostgreSQL 16
- Redis 7 com Redis GEO
- Docker Compose para ambiente local
- xUnit e FluentAssertions para testes
- Swagger/OpenAPI em ambiente de desenvolvimento

## Estrutura

```text
.
├── backend/
│   ├── BuscaAi.slnx
│   ├── docker-compose.yml
│   ├── src/
│   │   ├── BuscaAi.Api/             # Controllers, middleware e composição da aplicação
│   │   ├── BuscaAi.Application/     # Commands, queries, validators e interfaces
│   │   ├── BuscaAi.Domain/          # Entidades, enums, regras e serviços de domínio
│   │   └── BuscaAi.Infrastructure/  # EF Core, PostgreSQL, Redis e repositórios
│   └── tests/
│       └── BuscaAi.Tests/           # Testes unitários
├── BuscaAi_MVP_Copilot.md           # Especificação funcional do produto
└── README.md
```

## Executar localmente com Docker

Pré-requisitos:

- Docker Desktop com Docker Compose habilitado
- Portas `5432`, `6379` e `8080` disponíveis

Suba PostgreSQL, Redis e a API:

```powershell
cd backend
docker compose up --build
```

A API aplica automaticamente as migrations do EF Core quando inicia no Compose local.

URLs úteis:

- Swagger: http://localhost:8080/swagger
- Health check: http://localhost:8080/health
- PostgreSQL: `localhost:5432`
- Redis: `localhost:6379`

Para parar os containers:

```powershell
docker compose down
```

Para remover também os dados persistidos do PostgreSQL:

```powershell
docker compose down -v
```

## Executar sem Docker

Pré-requisitos:

- .NET SDK 8
- PostgreSQL acessível
- Redis acessível

Ajuste as connection strings em `backend/src/BuscaAi.Api/appsettings.json` ou use variáveis de ambiente:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=buscaai;Username=buscaai;Password=buscaai"
$env:ConnectionStrings__Redis = "localhost:6379"
$env:ApplyMigrations = "true"

dotnet run --project backend/src/BuscaAi.Api/BuscaAi.Api.csproj
```

## Testes e build

Na raiz do repositório:

```powershell
dotnet build backend/BuscaAi.slnx
dotnet test backend/tests/BuscaAi.Tests/BuscaAi.Tests.csproj
```

O conjunto atual cobre regras de preço, validação por modalidade, matching de drones, autonomia, propostas e transições do lifecycle com PIN.

## Principais endpoints

### Solicitações

- `POST /api/delivery-requests` cria uma solicitação e calcula o preço sugerido.
- `GET /api/delivery-requests/{id}/matches` consulta prestadores próximos e compatíveis.
- `GET /api/delivery-requests/{id}/offers` lista propostas recebidas.
- `POST /api/delivery-requests/{id}/status` avança o lifecycle operacional.

### Propostas

- `POST /api/delivery-requests/{id}/driver-offers` cria proposta de entregador.
- `POST /api/delivery-requests/{id}/drone-offers` cria proposta de drone.
- `POST /api/delivery-requests/{id}/offers/{offerId}/accept` aceita uma proposta e rejeita as demais pendentes.

### Entrega e drone

- `POST /api/delivery-requests/{id}/flight-plan` cria e valida um plano de voo.
- `PUT /api/drivers/{id}/location` atualiza a localização do entregador.
- `PUT /api/drivers/{id}/availability` altera o status online/offline.
- `PUT /api/drones/{id}/telemetry` atualiza posição e bateria do drone.
- `PUT /api/drones/{id}/status` altera o status operacional do drone.

O endpoint de status usa os seguintes avanços controlados:

```json
{
  "status": "ArrivedAtPickup"
}
```

Para confirmar retirada ou entrega, informe o PIN de quatro dígitos:

```json
{
  "status": "ItemPickedUp",
  "pin": "1234"
}
```

## Fluxo de entrega

```text
SearchingProvider
    -> ReceivingOffers
    -> ProviderSelected
    -> GoingToPickup
    -> ArrivedAtPickup
    -> ItemPickedUp       (PIN de retirada)
    -> InTransit
    -> ArrivedAtDestination
    -> Delivered          (PIN de entrega)
```

Para drones, o plano de voo aprovado é obrigatório antes de iniciar o deslocamento para retirada.

## Banco de dados e migrations

As migrations ficam em `backend/src/BuscaAi.Infrastructure/Persistence/Migrations`.

Criar uma nova migration:

```powershell
dotnet ef migrations add NomeDaMigration `
  --project backend/src/BuscaAi.Infrastructure/BuscaAi.Infrastructure.csproj `
  --startup-project backend/src/BuscaAi.Api/BuscaAi.Api.csproj `
  --output-dir Persistence/Migrations
```

Gerar um script SQL:

```powershell
dotnet ef migrations script `
  --project backend/src/BuscaAi.Infrastructure/BuscaAi.Infrastructure.csproj `
  --startup-project backend/src/BuscaAi.Api/BuscaAi.Api.csproj `
  --idempotent
```

## Regras importantes

- Solicitações drone exigem peso do item.
- O limite atual para drones é `2000g`.
- Drones são filtrados por capacidade, disponibilidade, raio e autonomia para ida, entrega e retorno com margem de segurança.
- Propostas expiram após dois minutos.
- Apenas a proposta aceita permanece válida; as demais são rejeitadas.
- PINs são armazenados como hash, nunca em texto puro no banco.
- Migrations são aplicadas automaticamente somente quando `ApplyMigrations=true`.
- Os provedores atuais de clima e zonas de exclusão aérea são stubs para desenvolvimento local.

## Configuração Docker

O Compose define os seguintes serviços:

| Serviço | Imagem | Porta local | Persistência |
| --- | --- | --- | --- |
| `postgres` | `postgres:16-alpine` | `5432` | volume `buscaai-postgres-data` |
| `redis` | `redis:7-alpine` | `6379` | memória do container |
| `api` | build local | `8080` | sem volume |

As credenciais do Compose são destinadas exclusivamente ao ambiente local. Não reutilize esses valores em produção.

## Estado do projeto

Implementado no MVP:

- Criação de solicitações com modalidade Driver ou Drone
- Estimativa de preço por modalidade
- Matching geográfico via Redis GEO
- Propostas e aceite de propostas
- Atualização de localização de entregadores
- Telemetria e status de drones
- Validação inicial de autonomia, zonas de exclusão e clima
- Plano de voo
- Lifecycle da entrega com confirmação por PIN
- Ambiente local Dockerizado

Próximos blocos naturais:

- Autenticação e autorização
- Integração real com clima, UTM/ANAC e telemetria
- Tracking em tempo real via SignalR
- Pagamentos e carteira
- Notificações push
- Chat e avaliações
- Observabilidade e pipeline CI/CD
