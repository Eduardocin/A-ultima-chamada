# SDD ledger — plan: docs/superpowers/plans/2026-10-15-sprint-01-task-03-interaction.md

## Escopo e base

Tarefa 3 autorizada em 2026-10-15, execução nativa. Requisito S01-INT; sem implementar tarefas 4/5. Base `54033bb`, branch development, stage vazio no início.

Ruling: manter checkout existente como nas tarefas 1/2 para usar o Editor aberto — evita duplicar projeto/importação — sem isolamento adicional. Ruling: usar este registro durável para as etapas 3A/3B/3C em vez do parser SDD de tarefas — formato português do plano — conferência manual do progresso.

Preservar fora do commit: alterações preexistentes em .vscode/settings.json, Packages/manifest.json, Packages/packages-lock.json, ProjectSettings/EditorBuildSettings.asset, ProjectSettings/ProjectSettings.asset, ProjectSettings/Packages/com.unity.ai.assistant/Settings.json e ProjectSettings/SceneTemplateSettings.json. Plano detalhado e vínculo no plano da sprint são documentos desta entrega ainda não versionados.

## Pre-flight

- 3A → 3B: CurrentTarget/RefreshTarget alimentam view explícita; implementar ligação de UI somente em 3B.
- 3A → 3C: TryInteract será chamado pelo evento InteractPressed do leitor existente; não alterar asset de entrada.
- 3C → tarefa 4: manter HandleCancelPressed sem ação, sem referência a tipos de diálogo inexistentes; SetInteractionEnabled permite bloqueio futuro.
- TMP Essentials ausentes; pacote TMP já instalado via uGUI. Preparar recursos pelo importador oficial não interativo em 3B; sem novo pacote.
- Skills executing-plans, TDD, Unity CLI, uGUI e física 2D consultadas nesta sessão; verification-before-completion e revisão final aplicadas ao concluir.

## Baseline

CLI fora do sandbox conectou ao Editor correto, Unity 6000.5.9f1, PID 8099, ready. Auto-tick já habilitado (16 ms). Baseline EditMode iniciada com run_tests --mode editor; chamada excedeu 30 segundos sem resultado. editor_status também excedeu timeout; log mostra início de 3 testes, sem resultado final. Falha de infraestrutura, não evidência de teste RED. Solicitado foco no Editor/verificação de diálogo ao usuário. Nenhum código de comportamento alterado.

Usuário identificou seletor de arquivos aberto. Reinício do Pipeline restabeleceu comandos; nova tentativa de baseline assíncrona abriu o seletor novamente. Captura enviada pelo usuário confirmou diálogo Salvar, com nome vazio em Assets. Test Framework solicita salvar cenas modificadas antes de testar. Orientado salvar cena auxiliar nova como Assets/Scenes/LocalWorkspace.unity, sem sobrescrever SampleScene; cena do usuário será preservada fora do commit. Testes de interação/prompt/entrada preparados em /tmp/task03-prep, fora de Assets, sem interromper a baseline com reimportações.

Invocação run_tests --mode all --async_tests true foi rejeitada pelo Pipeline: combinação não suportada nesta versão. Nenhum teste executado por essa chamada; usar editor/playmode separadamente. Essas ocorrências não contam como RED.

Após salvar a cena e cancelar execução antiga, baseline confirmada: **3/3 EditMode e 35/35 PlayMode**, zero falhas/ignorados/inconclusivos. Relatórios locais Temp/task03-baseline-edit.json e Temp/task03-baseline-play.json. Testes 3A e contratos mínimos sem comportamento copiados para Assets após a baseline. Nenhum critério alterado por causa das falhas de infraestrutura.

Ruling: substituir GetInstanceID por GetEntityId no desempate técnico e nos testes — o Editor 6000.5.9f1 emite CS0619 (obsoleto com erro) para GetInstanceID, e seu XML instalado confirma EntityId comparável — mantém estabilidade durante a sessão, sem alterar requisito de produto. O teste chamado antes da leitura dessa falha foi cancelado; erro de compilação não conta como RED. Plano atualizado para a API disponível.

## Etapa 3A

RED real da fixture PlayerInteractionTests: **17 casos, 1 aprovado e 16 falhas de assertions**, zero ignorados/inconclusivos. NoTargetDoesNothing passou defensivamente; demais casos falharam por alvo null, despacho false ou eventos ausentes. Relatório local Temp/task03-3a-red.json. Implementados somente após o RED: consulta expansível, resolução na hierarquia, deduplicação, distância à borda, desempate estável por EntityId, validação, evento e bloqueio.

Primeira execução após implementação: **16/17 aprovados**; LayerAndTriggerFiltering(False) falhou. Diagnóstico temporário Temp/Task03PhysicsProbe.cs, executado pelo Editor e restaurando queriesHitTriggers no finally: com filtro useTriggers=true, consulta por List e coleção nativa retornam 1 collider quando global=true e 0 quando global=false. A premissa de independência de triggers no plano não é suportada por este Editor. Solicitada decisão do usuário antes de alterar expectativa técnica; nenhum critério da spec foi alterado.

Ruling: enquanto aguarda essa decisão, adiantar testes/apresentação 3B e entrada 3C com a política global atual preservada — falha isolada e causa reproduzida, demais 16 testes 3A passam — conclusão e GREEN completo dependem da decisão e da nova validação. Não esconder a falha nem modificar configuração global para fazê-la passar.

## Etapa 3B

TMP Essentials importados por InteractionUiSetup via ImportResources(true,false,false); sem Examples & Extras e sem novo pacote. Acrescentadas referências aos assemblies TMP/uGUI existentes. Primeira tentativa de teste durante compilação encontrou 0 casos e foi descartada como infraestrutura; após compilação completed sem erros, fixture real executou **5 testes: 1 aprovado, 4 falhas de assertions** por prompt ausente/inicialmente visível e objeto indisponível. MissingPresentationReferencesAreSafe passou. Relatório Temp/task03-3b-red.json. Só então implementadas view, ligação explícita e alternância de cor.

## Decisão aprovada sobre triggers

Usuário escolheu “Preservar a configuração e documentar que triggers seguem queriesHitTriggers”. Registro aceito: [ADR-002](../decisions/ADR-002-interaction-trigger-query-policy.md). Plano e teste técnico ajustados para essa política; nenhum requisito da spec alterado. Resultado anterior 16/17 preservado em Temp/task03-3a-trigger-failure.json. Nova execução conjunta 3A/3B validará a política aprovada e a apresentação.

Execução conjunta após implementação 3B e decisão: 21/22 aprovados; somente a assertion de ocultação inicial da corrotina falhou. Causa verificada na linha 84: Unity pode executar Update/seleção entre SetUp e início da corrotina. A verificação de ocultação em Awake foi movida para imediatamente após ativar a view no SetUp, antes de criar player/alvo; assertions de mostrar/ocultar durante frames permanecem. Correção de timing da fixture, sem mudar comportamento ou critério.

GREEN 3A/3B concluído: **22/22 aprovados**, zero falhas/ignorados/inconclusivos. Temp/task03-3ab-green.json. Contém todos os 17 casos de seleção e 5 de apresentação, com política de triggers aprovada. Em seguida adicionados sete testes de integração ao FoundationInputTests e somente o campo serializado da interação ao roteador, ainda sem assinatura/despacho, para RED 3C.

## Etapa 3C

RED FoundationInputTests: **22 casos, 16 aprovados e 6 falhas de assertions**; integração esperava amarelo após E válido e renderer continuou branco. Testes antigos e o caso defensivo de referências ausentes passaram. Relatório Temp/task03-3c-red.json. Só então conectados evento InteractPressed, despacho único e remoção simétrica de assinatura antes do retorno antecipado de OnDisable. PlayerInputReader e FoundationControls não foram alterados.

GREEN 3C: 22/22 aprovados (Temp/task03-3c-green.json). Primeira regressão completa: **3/3 EditMode + 64/64 PlayMode**, zero falhas/ignorados/inconclusivos. Relatórios Temp/task03-final-edit.json e Temp/task03-final-play.json.

## Revisão final e rodada única de correção

Revisão independente somente leitura não encontrou defeitos runtime nos cinco focos; confirmou recursos TMP byte a byte contra o unitypackage oficial. Achado rotulado Minor: teste de reativação verificava somente cor e poderia passar com três chamadas por E. Reclassificado como Important de verificação: o caso mais provável de assinatura residual viola diretamente o critério explícito de uma chamada por pressionamento e passaria no teste existente. A implementação revisada remove corretamente assinaturas; a correção é no teste.

Mutation RED em andamento: substituídas assertions de cor por contador do alvo de teste, exigindo 1/2 chamadas. Remoção de assinatura foi TEMPORARIAMENTE retirada do roteador para reproduzir a regressão; versão correta salva em Temp/task03-router-before-mutation.cs e deve ser restaurada imediatamente após observar RED. Não versionar essa mutação. Nenhum outro achado entra na rodada de correção.

Mutation RED observado: RouterReenableDoesNotDuplicateInteraction falhou com **Expected 1 / But was 3**, provando a lacuna apontada. Relatório Temp/task03-review-mutation-red.json. Roteador correto restaurado imediatamente dos bytes salvos; somente o teste de contagem permanece como alteração final. Nova regressão completa verificará GREEN e ausência de efeitos colaterais. Sem achados menores adiados após a reclassificação/correção.

## Verificação final

- GREEN após correção de cobertura: **64/64 PlayMode e 3/3 EditMode**, zero falhas/ignorados/inconclusivos. O teste reforçado passou dentro da suíte completa. Relatórios finais Temp/task03-final-play.json e Temp/task03-final-edit.json.
- Roteador final comparado byte a byte à versão correta salva antes da mutação: idêntico; mutação não integra a entrega.
- Resultado por teste, hashes SHA-256 do código/testes finais, REDs e decisão aprovadas em [sprint-01-task-03-evidence.json](sprint-01-task-03-evidence.json). Working tree testada sobre base 54033bb, Unity 6000.5.9f1.
- Console final: compilationFailed=false, compiling=false, **0 erros**. Um aviso atual do Unity.AI.Toolkit.Accounts: Account API did not become accessible within 30 seconds, sem relação com interação. Histórico do Pipeline retém timeout do seletor modal, dois CS0619 resolvidos antes do RED de comportamento e avisos de conta; não foram ocultados como se nunca tivessem ocorrido.
- GUIDs de Assets auditados: sem duplicação; scripts, pastas e recursos novos têm `.meta`. Revisor comparou 80 arquivos TMP/assets/metas com o pacote oficial: idênticos, sem recursos faltando. Nenhum asset de terceiro foi editado.
- `Physics2DSettings.asset` estava limpo no início, mas foi reserializado pelo Editor (schema 5→11) ao alternar/restaurar queriesHitTriggers nos testes. O valor global permaneceu 1. Após os testes, somente essa reserialização foi restaurada byte a byte de HEAD; diff vazio confirmado. Cópia migrada local em Temp/task03-physics-migrated.asset; diagnóstico temporário de consulta removido. Demais alterações locais preservadas.

## Limites considerados na revisão

Ruling: NPC, progressão de diálogo e exclusividade E mundo/diálogo permanecem na tarefa 4 — dependem dos componentes de diálogo ainda ausentes — esse fluxo não foi validado nesta entrega.
Ruling: legibilidade, referências finais e fluxo da Foundation permanecem na tarefa 5 — não há cena/prefabs finais nesta tarefa — a integração visual não foi demonstrada.
Ruling: não afirmar funcionamento em build standalone — não houve execução de build e o projeto não tem pipeline de build — evidência limitada ao Unity Editor.
Ruling: aplicar a política global de triggers escolhida pelo usuário em ADR-002 — preservar configuração em vez de contornar o motor — triggers ficam inelegíveis quando queriesHitTriggers=false, como documentado e testado.
Ruling: arquivos alheios e cena LocalWorkspace do usuário ficam fora do commit — sem autorização para integrar trabalho alheio — revisão/versionamento deles continua com a equipe. A suíte foi executada com o ambiente local de pacotes existente.
Ruling: restauração seletiva da reserialização de física foi verificada pelo agente principal após revisão — arquivo estava limpo antes dos testes — revisor não verificou essa etapa posterior; hashes/diff foram conferidos localmente.

## Entrega

Task 3: complete quanto aos componentes e à validação automatizada de S01-INT. Implementados contrato comum, seleção/revalidação, prompt, objeto de cor e E press-only, com bloqueio disponível para diálogo. Nenhum NPC, diálogo, memória, pista ou Foundation implementado.

Commit seletivo da entrega: `feat: add shared world interaction`. Inclui código/testes/metas, recursos TMP Essentials importados, auxiliar do Editor, ADR-002, planos, README, backlog e evidências. Não incluir pacotes/configurações locais nem LocalWorkspace. Sem push, merge ou mudança de branch.

Verificação do stage: 109 arquivos somente da entrega, hashes do código/testes correspondem à evidência final, nenhum Packages/ProjectSettings/.vscode/Assets/Scenes incluído. `git diff --cached --check` passa para código/documentação próprios; recursos oficiais TMP e `.meta` mantêm whitespace de origem (confirmados idênticos ao pacote), sem limpeza de arquivos de terceiros. Stage inicial vazio e alterações alheias preservadas.
