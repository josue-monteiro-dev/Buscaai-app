# Plano de continuidade do BuscaAí

Atualizado em 18/09/2026. Fonte de escopo: [especificação do MVP](BuscaAi_MVP_Copilot.md), especialmente as fases da seção 18 e os critérios da seção 22.

## Estado observado

- Backend: criação de solicitações, preço, matching, propostas, plano de voo e lifecycle com PIN implementados; testes de domínio/aplicação existentes.
- Autenticação: cadastro/login, JWT e login externo presentes; autorização por proprietário implementada e coberta por testes HTTP.
- Operação: cadastro de entregadores, operadores, drones e estações; hub SignalR e painel React presentes.
- Mobile: endereços, criação de busca, PINs locais, histórico, detalhe e aceite de propostas conectados à API; status consultado periodicamente. Testes de navegador com respostas controladas aprovados; validação nativa e com serviços reais pendente.
- Clima e zonas de exclusão: provedores locais simulados. Integrações reais, pagamentos e aprovação operacional de voos permanecem fora do que foi validado.

Código presente não significa fase concluída. Há alterações locais anteriores a esta continuidade, preservadas no workspace.

## Entrega desta continuidade

- [x] Substituir solicitações fictícias da página de operações por consulta persistida.
- [x] Restringir `GET /api/operations/requests` a `Admin`, `Ops` e `Support`.
- [x] Retornar até 50 solicitações mais recentes, com modalidade, status, descrição, cidades e data de criação; sem PIN, hash ou dados de contato.
- [x] Reconciliar dados ao receber status, conectar/reconectar e a cada 30 segundos; permitir atualização manual.
- [x] Exibir estados de carregamento, vazio e falha; usar UUID completo como identidade interna.
- [x] Serializar enums do SignalR como strings, conforme os contratos TypeScript existentes.

### Autorização por proprietário — 18/09/2026

- [x] Exigir JWT por padrão nos endpoints; manter autenticação e health check públicos.
- [x] Impedir criação de solicitação/cadastro de entregador em nome de outro usuário.
- [x] Restringir leitura de propostas/matching ao cliente da solicitação ou equipe; aceite ao cliente ou Admin/Ops.
- [x] Verificar proprietário do entregador nas propostas, localização e disponibilidade.
- [x] Vincular novos operadores de frota ao usuário autenticado; verificar vínculo para cadastro/status/telemetria de drones e propostas.
- [x] Restringir avanço operacional e plano de voo ao prestador selecionado ou Admin/Ops, preservando as regras de PIN e plano aprovado.
- [x] Restringir criação de estações a Admin/Ops; Support não recebe permissão administrativa de escrita.
- [x] Criar migration `AddFleetOperatorOwner`: coluna nullable e chave estrangeira para usuário. Frotas antigas sem vínculo ficam sob gestão de Admin/Ops; não há atribuição automática de proprietário.
- [x] Validar com 43 testes HTTP de integração (JWT real, EF InMemory e GEO substituído) e 39 testes existentes. Todos aprovados.

A migration foi gerada, mas não aplicada a um banco existente. Os testes HTTP não validam PostgreSQL/Redis reais nem o navegador. O núcleo de autorização deste bloco está concluído; recuperação de acesso, verificação documental, revogação de sessões e autorização de futuros recursos continuam pendentes.

## Próximos blocos, em ordem

### Percurso do cliente entregue — 18/09/2026

- [x] `POST/GET /api/addresses` com proprietário obtido do JWT e validação de endereço/coordenadas.
- [x] Migration `AddAddressOwner`; impedir novas buscas com endereços alheios ou legados sem proprietário.
- [x] `GET /api/delivery-requests/mine?page=1` com páginas de 20 solicitações próprias e `hasMore`.
- [x] `GET /api/delivery-requests/{id}` com endereços, modalidade, status, preço sugerido e valor aceito; sem PINs ou hashes nas consultas.
- [x] Mobile: cadastro/seleção de endereços, revisão e envio da busca, PINs locais, histórico, detalhe e confirmação de aceite de proposta.
- [x] Atualizar status/propostas a cada 10 segundos enquanto o detalhe estiver em foco; cancelar consultas obsoletas ao navegar.
- [x] Remover contadores fictícios da home e conectar atalhos de histórico/endereços.
- [x] Validar 54 testes HTTP + 39 testes de domínio/aplicação, TypeScript, exportação web e 2 testes de navegador (390 px). Todos aprovados.

Limites desta entrega: localização atual via permissão do dispositivo ou coordenadas manuais; autocomplete/mapa ainda não integrado. Os testes de navegador usam respostas de API controladas e os testes HTTP usam EF InMemory. Docker não estava em execução, portanto nenhuma migration foi aplicada ao PostgreSQL e nenhum teste usou Redis real. PINs ficam no armazenamento local por usuário/solicitação; não há recuperação de PIN em outro dispositivo. Endereços salvos são imutáveis nesta versão, preservando os dados usados nas entregas antigas.

### Percurso do entregador entregue — 18/09/2026

- [x] `GET /api/providers/me` retorna somente o perfil do entregador autenticado, oportunidades elegíveis e entregas atribuídas.
- [x] Exibir oportunidades terrestres apenas quando o entregador está online, possui localização e está até 3 km da retirada.
- [x] Ocultar rua/número antes do aceite; mostrar endereço completo e instruções somente na entrega atribuída.
- [x] Impedir uma segunda proposta válida do mesmo entregador para a mesma solicitação.
- [x] Impedir cadastro duplicado de entregador por usuário no fluxo da aplicação.
- [x] Mobile: cadastro básico, localização, online/offline, oportunidades, proposta, trabalho atribuído e avanço completo com PINs.
- [x] Substituir o atalho do painel demonstrativo na home por **Entregar**, ligado ao fluxo real.
- [x] Validar com 60 testes HTTP, 39 testes de domínio/aplicação e 3 percursos Playwright. Todos aprovados.

Limites: a tela de prestador cobre entregador humano. O operador de frota ainda precisa de uma interface equivalente para cadastro de frota/drone, telemetria, oportunidades, propostas e geração do plano de voo. A lista consulta até 100 solicitações terrestres recentes e apresenta no máximo 30 oportunidades elegíveis. Atualização em segundo plano e tracking contínuo exigirão estratégia nativa de localização e consentimento explícito.

### Sequência de continuidade

1. **Segurança e identidade (fase 1):** autorização dos endpoints existentes concluída nesta continuidade. Na validação local com banco, aplicar a migration e conferir os vínculos das frotas preexistentes. Recuperação de acesso e verificação documental permanecem pendentes.
2. **Completar os percursos mobile (fases 1–3):** cliente e entregador humano conectados. Próximos passos: testar com PostgreSQL/Redis e em dispositivo, integrar mapa/autocomplete, editar perfil e oferecer recuperação segura de PIN; depois concluir a interface do operador de drone e o plano de voo.
3. **Consolidar eventos operacionais (fases 2–3):** publicar criação, propostas e aceite no hub, persistir histórico de eventos/telemetria e acrescentar filtros/paginação ao painel. Hoje esses eventos dependem da atualização periódica do snapshot.
4. **Comunicação (fase 4):** chat por entrega, notificações push e avaliações após conclusão.
5. **Transação e atendimento (fase 5):** escolher e integrar provedor de pagamentos, autorização/captura, carteira, cancelamentos e disputas; substituir os demais dados demonstrativos do back office.
6. **Preparação operacional (fase 6):** CI/CD, observabilidade, revisão de segurança e integrações reais de clima, espaço aéreo e telemetria.

## Verificação manual do painel

Validação automatizada desta entrega: build da API aprovado sem avisos/erros; 39 testes existentes do backend aprovados; build de produção do back office aprovado. Lint executado com um aviso preexistente de Fast Refresh em `auth-context.tsx`. O percurso integrado com banco, login e navegador não foi executado nesta entrega.

Com PostgreSQL, Redis e API disponíveis, autenticar com perfil operacional e abrir a página de operações. Conferir dados após recarregar, resultado vazio, indisponibilidade da API e recuperação pelo botão de atualização. Avançar uma entrega e conferir atualização do status; interromper/restabelecer o hub e conferir reconciliação. Confirmar 401 sem token e 403 com perfil de cliente.
