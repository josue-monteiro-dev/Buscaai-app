# BuscaAí Mobile

Aplicativo Expo SDK 57 com login, endereços salvos, criação de buscas, histórico, detalhes e aceite de propostas.

## Executar

```powershell
npm install
$env:EXPO_PUBLIC_API_URL='http://localhost:8080'
npm run web
```

No Android emulador use `http://10.0.2.2:8080`; no aparelho físico use o IP da máquina na rede. A API precisa de PostgreSQL/Redis e das migrations `AddFleetOperatorOwner` e `AddAddressOwner` aplicadas. Veja o README da raiz para configurar o backend.

## Fluxo disponível

1. Cadastre uma conta ou entre.
2. Abra **Endereços** e salve retirada/destino. Preencha o endereço postal e a localização real: posição atual com permissão ou latitude/longitude manuais. Autocomplete e mapa ainda estão pendentes.
3. Abra **Nova busca**, selecione os locais, descreva o item e escolha entregador ou drone. Drone exige peso inteiro positivo de até 2.000 g.
4. Revise e envie. O preço sugerido aparece nos detalhes; nenhuma proposta é aceita automaticamente.
5. Guarde os PINs mostrados na confirmação. Eles são salvos por usuário/solicitação usando SecureStore em Android/iOS e localStorage no web. Não vão na URL e não são retornados pelas consultas da API. Se o armazenamento falhar, a tela mantém os códigos visíveis para anotação.
6. Abra o detalhe pelo histórico, compare propostas e confirme o aceite. O status e as propostas são consultados a cada 10 segundos somente com a tela em foco.

## Fluxo do entregador

1. Na home, abra **Entregar** e faça o cadastro básico de documento e veículo. O MVP ainda não executa verificação documental.
2. Autorize a localização e fique online. A API retorna oportunidades terrestres em até 3 km; o endereço completo fica oculto antes do aceite.
3. Envie uma proposta. Uma proposta válida por solicitação é permitida e expira em dois minutos.
4. Quando o cliente aceitar, a entrega aparece com os endereços e instruções. Avance cada etapa e informe os PINs recebidos do cliente na retirada e na entrega.

A tela consulta o painel a cada 10 segundos enquanto está em foco. Ela não mantém localização em segundo plano; o entregador deve usar **Atualizar minha localização** durante esta fase do MVP. O fluxo de operador de frota/drone ainda não possui interface mobile.

Os PINs ficam apenas no aparelho/navegador usado na criação; ainda não há recuperação em outro dispositivo. Uma falha de rede após o envio pode deixar o resultado incerto: confira o histórico antes de reenviar. Não há idempotência de criação no servidor nesta versão.

Endereços salvos são imutáveis. Cadastre outro endereço para usar um local diferente, sem alterar o histórico das entregas. O acompanhamento atual mostra status; mapa de tracking e fluxo operacional do prestador ainda precisam ser conectados.

## Validação

```powershell
npm run typecheck
npm run build:web
npm run test:e2e
```

Os testes Playwright exportam o web e executam três percursos com respostas de API controladas: criar busca/PIN/aceite/histórico, salvar endereço/recuperar falha e cadastro/oferta/entrega completa do entregador. No Windows usam Edge instalado; em outros sistemas usam Chromium (`npx playwright install chromium`). Para escolher outro navegador instalado, defina `PLAYWRIGHT_CHANNEL`.

O servidor de testes ocupa apenas `127.0.0.1:8091` e é encerrado pelo Playwright. Ele não se conecta ao backend de produção. Os testes HTTP do backend são executados separadamente em `backend/tests/BuscaAi.Api.Tests`.

Validação desta entrega: TypeScript e exportação web aprovados, três percursos de navegador aprovados e telas inspecionadas em largura de 390 px. GPS/permissões nativas e integração com PostgreSQL/Redis reais ainda não foram validados.

Referências de implementação: [Expo SDK 57](https://docs.expo.dev/versions/v57.0.0/), [Router](https://docs.expo.dev/versions/v57.0.0/sdk/router/) e [Location](https://docs.expo.dev/versions/v57.0.0/sdk/location/).
