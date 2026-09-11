# BuscaAí — MVP de Marketplace para Retirada e Entrega de Itens (Entregador Humano ou Drone)

> Documento de contexto para desenvolvimento com GitHub Copilot

**Versão inicial • Setembro de 2026**
**Atualização de escopo • Setembro de 2026 — modelo de entrega passou a ser híbrido: o usuário escolhe entre entregador humano e drone autônomo no momento da solicitação.**

> **Uso sugerido:** adicione este arquivo ao repositório como `docs/PRODUCT_SPEC.md` ou `.github/copilot-instructions.md` (adaptando o conteúdo) para fornecer contexto ao GitHub Copilot.

## 1. Visão do Produto

O BuscaAí é um aplicativo sob demanda para conectar pessoas que precisam que um item seja retirado em um local e entregue em outro endereço. O usuário escolhe a modalidade de entrega — um entregador humano ou um drone autônomo — conforme disponibilidade, peso/dimensão do item e preferência pessoal.

**Exemplo principal:**

> “Esqueci meu notebook no escritório. Preciso que alguém — ou um drone — retire na recepção e entregue na minha casa.”

O diferencial do produto é combinar duas formas de logística sob demanda (humana e aérea autônoma) com um modelo de marketplace: o aplicativo sugere um preço para cada modalidade disponível, entregadores e operadores de frotas de drones próximos podem aceitar ou propor outro valor, e o usuário escolhe a melhor proposta.

## 2. Problema que o Produto Resolve

- Pessoas esquecem chaves, documentos, mochilas, celulares, notebooks, roupas ou outros itens em casas, empresas, escolas, hotéis e estabelecimentos.
- Aplicativos tradicionais de delivery são focados em restaurantes, lojas ou pacotes previamente preparados, e dependem apenas de veículos terrestres presos ao trânsito.
- Entregas terrestres em grandes centros urbanos sofrem com trânsito e tempo de deslocamento; para itens leves, um drone pode ser uma alternativa mais rápida.
- Muitas retiradas exigem uma pequena interação humana no ponto de origem: falar com recepção, informar um nome, mostrar um PIN ou colocar o item no compartimento do drone.
- O usuário quer resolver o problema rapidamente, escolhendo a modalidade mais adequada, sem precisar se deslocar pessoalmente.
## 3. Proposta de Valor

- Solicitação em poucos passos.
- Usuário escolhe a modalidade de entrega: entregador humano ou drone autônomo.
- Preço sugerido automaticamente pelo app para cada modalidade disponível.
- Possibilidade de proposta/contraoferta entre usuário e entregador ou operador de frota de drones.
- Entregadores e drones próximos recebem a solicitação em tempo real.
- Chat e instruções específicas para a retirada.
- Rastreamento do entregador ou do drone e do item em tempo real.
- Confirmação de retirada e entrega usando PIN e foto/câmera.
- Pagamento protegido pela plataforma.
## 4. Exemplos de Uso

- Buscar chave esquecida na casa de um familiar.
- Retirar notebook, carregador ou documento no escritório.
- Buscar mochila ou material escolar esquecido.
- Retirar óculos, roupa ou objeto deixado em hotel.
- Buscar compra pronta em uma loja.
- Retirar roupa na lavanderia.
- Buscar documento em contador ou escritório.
- Buscar um item na casa de um amigo e entregar ao usuário.

> **Observação:** itens que excedam o peso/dimensão suportados pelo drone (ver seção 8) só podem ser entregues pela modalidade de entregador humano.

## 5. Fluxo Principal do Usuário

1. Usuário abre o app e seleciona “Buscar um item”.
1. Informa endereço de retirada e endereço de entrega.
1. Descreve o item, categoria, peso/dimensões aproximadas e valor estimado.
1. Escolhe a modalidade de entrega — entregador humano ou drone — ou deixa o app sugerir a melhor opção com base no item e na disponibilidade.
1. O app calcula distância, tempo e preço recomendado para a modalidade escolhida.
1. A solicitação é enviada para entregadores ou operadores de frota de drones próximos, conforme a modalidade.
1. Entregadores/operadores podem aceitar o preço sugerido ou enviar uma proposta.
1. Usuário aceita uma proposta.
1. Pagamento é autorizado e fica retido pela plataforma.
1. O entregador se desloca até o ponto de retirada, ou o drone decola em direção a ele.
1. Retirada é confirmada por PIN e/ou foto.
1. Usuário acompanha o trajeto/voo em tempo real.
1. Entrega é confirmada por PIN.
1. Pagamento é liberado ao entregador ou operador de frota.
1. Usuário avalia o serviço prestado.
## 6. Fluxo de Atendimento: Entregador ou Drone

### 6.1 Fluxo do Entregador Humano

1. Fica online/offline no aplicativo.
1. Compartilha localização enquanto estiver disponível.
1. Recebe oportunidades próximas.
1. Visualiza retirada, destino, distância, categoria do item e preço sugerido.
1. Aceita ou envia proposta de preço.
1. Após aceitação, recebe os detalhes completos e instruções.
1. Confirma chegada na retirada.
1. Confirma item recebido.
1. Realiza transporte.
1. Confirma entrega.
1. Recebe saldo na carteira.

### 6.2 Fluxo do Drone e do Operador de Frota

1. Operador de frota mantém drones disponíveis/carregando em estações cadastradas.
1. Cada drone reporta localização, nível de bateria e status continuamente (telemetria).
1. Sistema identifica oportunidades compatíveis com o alcance e a capacidade de carga do drone.
1. Operador visualiza retirada, destino, distância, peso do item e preço sugerido.
1. Operador aceita ou envia proposta de preço para um drone disponível.
1. Após aceitação, o sistema gera um plano de voo e valida zonas de exclusão aérea e clima.
1. Drone decola de forma autônoma, monitorado remotamente por um operador certificado.
1. Confirma chegada na estação/ponto de retirada.
1. Confirma item carregado no compartimento.
1. Realiza o voo até o destino.
1. Confirma entrega e retorna à estação de origem ou à mais próxima.
1. Operador de frota recebe saldo na carteira.
## 7. Escopo do MVP

| Módulo | Funcionalidades iniciais |
| --- | --- |
| Autenticação | Cadastro/login por e-mail ou telefone; JWT; recuperação de acesso. |
| Usuário | Perfil, endereços favoritos e histórico de solicitações. |
| Entregador | Cadastro, documentos básicos, status online/offline e localização atual. |
| Operador de Frota | Cadastro, documentos/licenças, drones vinculados e status da frota. |
| Drone | Cadastro, capacidade de carga, autonomia, status (disponível/em voo/carregando) e localização atual. |
| Estação/Hub | Cadastro de pontos de pouso e carregamento próximos a origem/destino (uso do drone). |
| Solicitação | Origem, destino, descrição, categoria, peso/dimensões, instruções, fotos opcionais, valor estimado e modalidade de entrega. |
| Preço | Estimativa automática e faixa recomendada por modalidade. |
| Matching | Encontrar entregadores ou drones próximos, conforme a modalidade escolhida, e distribuir a solicitação. |
| Propostas | Aceitar preço sugerido ou enviar contraproposta. |
| Plano de Voo | Validação de zonas de exclusão aérea, clima e rota antes da decolagem (somente modalidade drone). |
| Chat | Mensagens entre usuário e entregador/suporte após interesse/aceite. |
| Tracking | Atualização da localização/telemetria do entregador ou drone em tempo real. |
| Retirada | PIN e foto para comprovação. |
| Entrega | PIN obrigatório para conclusão. |
| Pagamento | Autorização, retenção e liberação após conclusão. |
| Avaliação | Notas de 1 a 5 e comentário opcional. |
| Notificações | Push para proposta, aceite, chegada/decolagem, retirada e entrega. |


## 8. Regras de Negócio Iniciais

- O usuário escolhe a modalidade de entrega (entregador humano ou drone) no momento da solicitação; o app pode restringir modalidades indisponíveis para o item informado.
- Itens que excedam o peso/dimensão do compartimento do drone só podem ser atendidos por entregador humano.
- Somente entregadores online, ou drones disponíveis com bateria suficiente para o trajeto completo (ida, entrega e retorno, com margem de segurança), dentro de um raio configurável, recebem solicitações.
- O usuário vê um preço recomendado, mas o entregador ou operador de frota pode propor outro valor dentro de limites definidos pela plataforma.
- Uma proposta possui tempo de expiração.
- Quando uma proposta é aceita, as demais são automaticamente canceladas.
- O endereço completo e dados sensíveis podem ser ocultados até a aceitação.
- Itens proibidos, ilegais, perigosos, inflamáveis, baterias soltas, líquidos, animais vivos, dinheiro em espécie e objetos acima do limite de valor não devem ser aceitos.
- Entregas por drone exigem um plano de voo aprovado (rota livre de zonas de exclusão aérea e condições climáticas seguras) e pouso/decolagem apenas em estações homologadas.
- A entrega só pode ser encerrada após confirmação do PIN do destinatário.
- O pagamento é liberado somente após conclusão da entrega ou resolução administrativa.
- Cancelamentos podem gerar taxa dependendo do estágio da solicitação.
## 9. Modelo de Preço


**Fórmula inicial sugerida:**

```text
Preço sugerido (entregador humano) = tarifa base + km até retirada + km até entrega + tempo estimado + complexidade + demanda
Preço sugerido (drone) = tarifa base + km aéreos (retirada + entrega) + faixa de peso do item + tempo de voo estimado + taxa de estação + demanda
```

**Exemplo:**

Para a mesma rota, o app pode apresentar faixas diferentes por modalidade: entregador humano R$ 32 a R$ 40; drone R$ 18 a R$ 24 (quando o item for compatível).

| Componente | Entregador | Drone |
| --- | --- | --- |
| Tarifa base | R$ 8,00 | R$ 5,00 |
| Distância | R$ 18,00 | R$ 9,00 |
| Tempo estimado | R$ 6,00 | R$ 3,00 |
| Complexidade/Taxa de estação | R$ 4,00 | R$ 2,00 |
| Faixa de peso | — | R$ 2,00 |
| Preço recomendado | R$ 36,00 | R$ 21,00 |

## 10. Arquitetura Técnica Sugerida

```text
Mobile App (React Native)
        |
        v
ASP.NET Core Web API (.NET 8/9)
        |
  -------------------------------------------------------------
  |        |        |         |         |         |           |
Orders   Matching  Drivers   Fleet   Telemetry  Payments   Chat/Suporte
  |        |        |         |         |         |
PostgreSQL Redis  SignalR  SignalR  MQTT/Drone SDK  Provider de pagamento
            |                          |
          GEO                   Zonas de Exclusão Aérea (No-Fly)
            |                          |
   localização/matching em tempo real  controle e monitoramento de voo
   (entregadores e drones)
```

## 11. Stack Recomendada

| Camada | Tecnologia |
| --- | --- |
| Mobile | React Native + TypeScript |
| Backend | ASP.NET Core Web API (.NET 8 ou superior) |
| Arquitetura | Clean Architecture + DDD leve |
| Banco principal | PostgreSQL |
| Cache e localização | Redis + GEO |
| Tempo real | SignalR |
| Controle de drones | MAVSDK/PX4, DJI SDK ou plataforma parceira de logística aérea |
| Telemetria | MQTT |
| Espaço aéreo | Integração com dados de zonas de exclusão/UTM (ANAC ou equivalente) |
| Mensageria futura | RabbitMQ, Azure Service Bus ou AWS SQS |
| Mapas | Google Maps Platform ou Mapbox |
| Push | Firebase Cloud Messaging |
| Pagamento | Mercado Pago, Pagar.me ou Stripe conforme disponibilidade |
| Storage | Azure Blob Storage ou AWS S3 |
| Observabilidade | OpenTelemetry + Application Insights/Grafana |
| Containerização | Docker |
| CI/CD | GitHub Actions |


## 12. Entidades Principais

- User
- Driver
- FleetOperator
- Drone
- Station
- Address
- DeliveryRequest
- DeliveryItem
- DriverOffer
- DroneOffer
- FlightPlan
- Delivery
- DeliveryTrackingPoint
- ChatMessage
- Payment
- WalletTransaction
- Rating
- Notification
## 13. Modelo Inicial de DeliveryRequest

```text
DeliveryRequest
- Id: Guid
- CustomerId: Guid
- PickupAddressId: Guid
- DeliveryAddressId: Guid
- ItemDescription: string
- ItemCategory: enum
- ItemWeightGrams: int?
- ItemDimensionsCm: string?
- EstimatedItemValue: decimal?
- PickupInstructions: string?
- DeliveryMode: DeliveryMode (Driver | Drone)
- SuggestedPrice: decimal
- MinSuggestedPrice: decimal
- MaxSuggestedPrice: decimal
- Status: DeliveryRequestStatus
- SelectedOfferId: Guid?
- FlightPlanId: Guid?
- CreatedAt: DateTimeOffset
- ExpiresAt: DateTimeOffset?
```

## 14. Status Sugeridos

```text
Draft
SearchingProvider
ReceivingOffers
ProviderSelected
FlightPlanApproved
GoingToPickup
ArrivedAtPickup
ItemPickedUp
InTransit
ArrivedAtDestination
Delivered
Cancelled
Disputed
```

> `FlightPlanApproved` aplica-se somente à modalidade drone; é ignorado no fluxo de entregador humano.

## 15. Matching de Entregadores e Drones

Primeira versão do algoritmo:

1. Consultar entregadores online ou drones disponíveis (conforme a modalidade escolhida) em um raio inicial, por exemplo 3 km para entregadores e 5 km para drones.
1. Para drones, filtrar por autonomia suficiente para o trajeto completo (ida + entrega + retorno, com margem de segurança) e por capacidade de carga compatível com o item.
1. Para entregadores, filtrar por tipo de veículo e capacidade, quando aplicável.
1. Para drones, verificar zonas de exclusão aérea e condições climáticas na rota candidata.
1. Ordenar por menor tempo total (deslocamento até a retirada + duração do trajeto/voo).
1. Enviar a solicitação para um grupo pequeno de entregadores ou operadores de frota elegíveis.
1. Se não houver interesse após alguns segundos, expandir progressivamente o raio.
1. Usar Redis GEO para consultas geoespaciais rápidas de entregadores, drones e estações.
## 16. Segurança e Confiança

- Verificação de identidade do entregador; verificação de licença do operador de frota e certificação dos drones.
- Plano de voo aprovado automaticamente antes de cada decolagem, para entregas via drone (rota, zonas de exclusão e clima).
- Sistema de desvio de obstáculos e procedimento de pouso de emergência para drones.
- PIN de retirada.
- PIN obrigatório de entrega.
- Registro de horário, localização e telemetria (quando aplicável) em cada etapa.
- Fotos/vídeo opcionais na retirada e entrega.
- Mascaramento de telefone.
- Chat dentro da plataforma.
- Limite de valor do item no MVP; limite adicional de peso/dimensão para a modalidade drone.
- Lista de itens proibidos.
- Registro de auditoria (e trilha de voo, quando aplicável) para disputas.
- Sistema de reputação de entregadores e operadores de frota.
## 17. Modelo de Monetização

- Comissão percentual sobre cada entrega, paga ao entregador ou ao operador de frota parceiro.
- Taxa de serviço paga pelo usuário.
- Taxa de saque rápido do entregador/operador de frota.
- Taxa de uso das estações/hubs de pouso e carregamento (modalidade drone).
- Plano empresarial futuro para empresas com volume recorrente.
- Entrega prioritária como opção premium.
## 18. Fases de Desenvolvimento

| Fase | Objetivo |
| --- | --- |
| Fase 1 | Autenticação, perfis, endereços, criação de solicitação (com escolha de modalidade) e cálculo básico de preço. |
| Fase 2 | Entregadores online e operadores de frota de drones, geolocalização, matching e propostas para ambas as modalidades. |
| Fase 3 | Aceite, plano de voo (drone), lifecycle da entrega, PINs e tracking em tempo real. |
| Fase 4 | Chat, notificações push e avaliações. |
| Fase 5 | Pagamento real, carteira, disputas e painel administrativo. |
| Fase 6 | Otimizações, segurança, métricas, observabilidade e escala para ambas as modalidades. |


## 19. Fora do MVP

- Roteirização com múltiplas entregas.
- Entregas entre cidades.
- Voos além da linha de visão (BVLOS) sem aprovação regulatória completa.
- Leilão aberto para dezenas de entregadores ou operadores de frota.
- Seguro completo para itens de alto valor.
- Entrega de itens volumosos (acima da capacidade de qualquer modalidade).
- Voos noturnos sem autorização regulatória específica.
- Integração empresarial via API.
- Sistema avançado de fidelidade e assinatura.
## 20. Prompt Base para Usar no GitHub Copilot

**Cole o texto abaixo no Copilot Chat junto com este documento como referência:**

```text
Você será meu pair programmer neste projeto.

Estamos construindo o MVP do BuscaAí, um marketplace de retirada e entrega sob demanda com duas modalidades: entregador humano e drone autônomo, à escolha do usuário. Leia este documento como fonte principal de requisitos.

Stack principal:
- Backend: ASP.NET Core Web API (.NET 8+)
- Mobile: React Native + TypeScript
- PostgreSQL
- Redis GEO
- SignalR
- MQTT para telemetria de drones
- Clean Architecture + DDD leve
- Docker
- GitHub Actions

Regras para geração de código:
1. Priorize código simples, testável e pronto para produção.
2. Use SOLID e Dependency Injection sem overengineering.
3. Separe Domain, Application, Infrastructure e API.
4. Use async/await e CancellationToken nas operações I/O.
5. Use DTOs e validação de entrada, incluindo regras específicas por modalidade (ex.: peso/dimensão obrigatórios apenas quando a modalidade for drone).
6. Evite lógica de negócio nos controllers.
7. Crie testes unitários para regras de negócio críticas, incluindo cálculo de preço por modalidade, validação de plano de voo e matching de entregadores/drones.
8. Para funcionalidades em tempo real (tracking e telemetria), usar SignalR.
9. Para matching geográfico de entregadores, drones e estações, considerar Redis GEO.
10. Antes de implementar uma feature grande, proponha estrutura, contratos, entidades e fluxo.

Primeiro objetivo: criar a solution inicial do backend, estrutura de projetos, entidades principais (incluindo Driver, Drone, FleetOperator e Station) e endpoint de criação de DeliveryRequest com suporte a modalidade de entrega.
```

## 21. Primeiras Tasks para o Copilot

1. Criar solution BuscaAi.sln.
1. Criar projetos BuscaAi.Api, BuscaAi.Application, BuscaAi.Domain, BuscaAi.Infrastructure e BuscaAi.Tests.
1. Configurar referências entre projetos seguindo Clean Architecture.
1. Criar entidades User, Driver, FleetOperator, Drone, Station, Address, DeliveryRequest, DriverOffer e DroneOffer.
1. Criar enum DeliveryMode (Driver, Drone) e enums de status.
1. Configurar EF Core + PostgreSQL.
1. Criar migration inicial.
1. Implementar CreateDeliveryRequestCommand com validação por modalidade (peso/dimensão obrigatórios apenas para drone).
1. Adicionar FluentValidation.
1. Criar endpoint POST /api/delivery-requests.
1. Criar testes unitários do cálculo de preço por modalidade.
1. Adicionar Dockerfile e docker-compose com PostgreSQL e Redis.
1. Implementar serviço inicial de cálculo de preço.
1. Implementar atualização de localização do entregador e telemetria (posição/bateria) do drone.
1. Implementar consulta de entregadores, drones e estações próximos via Redis GEO.
1. Implementar validação básica de plano de voo (zonas de exclusão aérea), somente para a modalidade drone.
## 22. Critérios para o MVP ser Considerado Utilizável

- Usuário consegue cadastrar origem, destino, item e escolher a modalidade de entrega.
- App calcula preço sugerido para a modalidade escolhida.
- Entregadores ou operadores de frota de drones próximos e compatíveis recebem a solicitação.
- Pelo menos um entregador ou operador consegue aceitar ou propor preço.
- Usuário consegue selecionar uma proposta.
- Ambos acompanham o status da entrega em tempo real (e telemetria, quando for drone).
- Retirada é confirmada (pelo entregador ou pelo drone).
- Usuário acompanha a localização em tempo real.
- Entrega é concluída com PIN.
- Histórico registra toda a operação, incluindo a modalidade utilizada e o plano de voo (quando aplicável).
