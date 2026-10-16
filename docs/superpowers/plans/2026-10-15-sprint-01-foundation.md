# Sprint 1 — Fundação Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Entregar uma cena Foundation em que o jogador anda, colide, interage com objetos e conversa com um NPC.

**Architecture:** Componentes separados para entrada, movimento físico, câmera, seleção de alvo e diálogo. Um roteador de entrada escolhe entre mundo e diálogo a cada pressionamento; referências explícitas conectam componentes. Conteúdo de diálogo usa ScriptableObject e estado transitório permanece na sessão de runtime.

**Tech Stack:** Unity 6000.5.9f1; URP 2D 17.6.0; Input System 1.20.0; uGUI 2.5.0; Unity Test Framework 1.7.0; C#.

**Spec:** [S01 — Fundação jogável](../../specs/sprint-01-foundation.md), aprovada pelo usuário em 2026-10-15. Leia também `AGENTS.md` na raiz.

Status do plano: tarefas 1 a 5 autorizadas e implementadas por execução nativa. Foundation integrada e revisão independente sem achados. Regressão final: 17/17 EditMode + 100/100 PlayMode; UI inspecionada nas duas resoluções. Tarefa 6 (roteiro humano e aceite da equipe) permanece pendente. Evidências em `docs/sprints/sprint-01-task-0{1,2,3,4,5}-progress.md`.

## Global Constraints

- “WASD e setas movem o personagem nos dois eixos do plano 2D.”
- “Cada pressionamento gera no máximo uma interação.”
- “E inicia a conversa; o mesmo pressionamento não avança a primeira fala.”
- “Durante a conversa, movimento e novas interações com o mundo ficam bloqueados.”
- “Uma cena `Foundation` em `Assets/Scenes/` reúne player, câmera, chão, obstáculos, NPC, objeto e interface.”
- “SampleScene e assets de template permanecem preservados até decisão explícita de limpeza.”
- Manter as versões acima; usar física 2D, namespace `UltimaChamada` e texto de apresentação em português.
- Não incluir memórias, pistas, flags, progressão, salvamento, menu de pausa, arte/áudio finais ou dependências novas de produto.
- Assets serializados, cenas, prefabs e `.meta` são criados pelo Editor/ferramentas suportadas. Não escrever YAML manualmente.
- Preservar o stage existente. Na inspeção inicial o repositório não tinha commits; a base inicial foi posteriormente versionada em `8801397`. Commits de tarefa devem incluir somente os arquivos da tarefa e seus `.meta`, nunca absorver alterações alheias. Se não houver uma forma segura de commit seletivo, manter a entrega local e registrar o versionamento pendente.

## Review Focus

1. Teclas opostas, tecla mantida e perda de foco: não gerar deslocamento residual nem interações repetidas; testar na tarefa 1 e na tarefa 4.
2. Vários colliders do mesmo objeto e alvos equidistantes: uma única chamada no alvo estável; testar na tarefa 3.
3. Alvo destruído ou desabilitado antes da interação: prompt desaparece e acionamento é inofensivo; testar na tarefa 3.
4. Diálogo sem conteúdo, fechamento repetido ou componente desabilitado: controles retornam e nenhuma exceção é lançada; testar na tarefa 4.
5. Reentrada em Play Mode e recarga da cena: dados não acumulam estado, falas recomeçam e não há assinaturas duplicadas de entrada; testar na tarefa 5.

## Decisões de implementação propostas

- Criar `Assets/Settings/FoundationControls.inputactions`, sem alterar o asset de input do template. Map `Foundation`: `Move` (Vector2, único composite digital com bindings alternativos WASD/setas por direção), `Interact` (Button, E, press only), `Cancel` (Button, Escape, press only). O template atual usa Hold em Interact; não reutilizar essa configuração. O composite único também anula teclas opostas entre os dois grupos.
- Não usar callbacks independentes para iniciar e avançar diálogo. O `FoundationInputRouter` consulta o estado no início do acionamento e despacha para um único destino.
- Movimento padrão de 3 unidades/s e alcance padrão de 1,25 unidade, ambos configuráveis. Tolerâncias de teste: velocidade `0,001`, distância de física `0,05` unidade. Estes são valores de partida do plano, não requisitos de balanceamento do produto.
- Física do player: Rigidbody2D dinâmico, gravidade zero, rotação Z congelada, interpolação e detecção contínua. Atualizar velocidade em FixedUpdate e zerá-la imediatamente ao bloquear controles.
- Câmera sem suavização nesta sprint: acompanhar XY em LateUpdate com profundidade inicial preservada, alvo interpolado e offset XY configurável.
- Alcance usa a menor distância entre InteractionPoint e o collider do candidato, incluindo o limite. Deduplicar por componente interativo; em empate manter o alvo atual válido, depois usar EntityId como desempate estável durante a sessão (GetInstanceID é obsoleto com erro neste Editor). Triggers seguem queriesHitTriggers, conforme ADR-002 aprovada; a implementação preserva essa configuração.
- uGUI com Canvas Scaler (referência 1920×1080), texto dinâmico com quebra de linha e painel capaz de acomodar as falas do protótipo. A resolução é uma referência de layout desta cena, não uma definição da plataforma final.

## Estrutura e contratos

Um assembly runtime `Assets/Scripts/UltimaChamada.Runtime.asmdef` referencia Input System, uGUI e TextMeshPro já instalado. Testes usam `UltimaChamada.EditMode.Tests` e `UltimaChamada.PlayMode.Tests`, com referência ao runtime e Test Framework; os de entrada também referenciam a infraestrutura de testes do Input System disponível no pacote instalado. Não alterar os assemblies do template.

| Área | Arquivos a criar | Responsabilidade |
| --- | --- | --- |
| Player | `Assets/Scripts/Player/PlayerInputReader.cs`, `PlayerMovement.cs`, `FoundationInputRouter.cs` | Ler ações, executar física e rotear comandos |
| Camera | `Assets/Scripts/Camera/CameraFollow.cs` | Acompanhar alvo em XY |
| Interaction | `Assets/Scripts/Interaction/IInteractable.cs`, `PlayerInteraction.cs`, `InspectableObject.cs` | Contrato, detecção/seleção e objeto demonstrativo |
| Dialogue | `Assets/Scripts/Dialogue/DialogueData.cs`, `DialogueController.cs` | Conteúdo e sessão |
| NPC | `Assets/Scripts/NPC/NpcInteractable.cs` | Iniciar conversa pelo contrato comum |
| UI | `Assets/Scripts/UI/InteractionPromptView.cs`, `DialogueView.cs` | Apresentar estado, sem processar teclas |
| Conteúdo | `Assets/ScriptableObjects/Dialogue/CaioFoundation.asset` | Três falas placeholder em português |
| Prefabs | `Assets/Prefabs/Player/Player.prefab`, `Assets/Prefabs/NPC/Caio.prefab`, `Assets/Prefabs/Interactables/InspectableObject.prefab` | Elementos reutilizáveis |
| Integração | `Assets/Scenes/Foundation.unity` | Montagem editável da demonstração |
| Evidências | `docs/sprints/sprint-01-evidence.md` | Resultados reais e limitações |

Nos caminhos agrupados acima, nomes sem prefixo de pasta pertencem à mesma pasta do primeiro arquivo da célula. Todos os arquivos em Assets incluem os `.meta` gerados pelo Unity.

## Como executar as verificações

Usar Unity Test Runner no Editor conectado: `Window > General > Test Runner`, aba EditMode ou PlayMode, selecionar a fixture indicada e executar `Run Selected`. Resultado de aprovação: todos os testes selecionados passam, zero falhas e zero erros de compilação. Registrar contagem e resultado; o plano não presume que estes testes já existam.

Na primeira tarefa, conferir a disponibilidade das ferramentas de controle do Editor e ler as skills Unity CLI e TDD aplicáveis antes de utilizá-las. Para execução via CLI, usar o comando suportado pela versão instalada e salvar o relatório XML; não inventar sintaxe neste plano. Não iniciar outro processo Unity sobre o projeto já aberto. Se o Editor não estiver acessível, continuar apenas o trabalho independente e registrar Play Mode/aceite visual como pendentes.

Em cada tarefa de código, escrever os testes antes da implementação, executar e confirmar a falha pelo comportamento ausente; implementar o mínimo e executar novamente. Erros de configuração da infraestrutura não contam como evidência de teste vermelho do comportamento. Não criar testes triviais para pastas ou documentação.

### Tarefa 1 — Movimento verificável (S01-01 / S01-MOV)

**Files:** criar os três arquivos de Player da tabela, runtime asmdef, os dois asmdefs de teste em `Assets/Tests/EditMode/UltimaChamada.EditMode.Tests.asmdef` e `Assets/Tests/PlayMode/UltimaChamada.PlayMode.Tests.asmdef`, input asset e `Assets/Tests/EditMode/PlayerMovementTests.cs`, `Assets/Tests/PlayMode/PlayerMovementPhysicsTests.cs`, `Assets/Tests/PlayMode/FoundationInputTests.cs`.

**Interfaces:**
- Produz `PlayerInputReader : MonoBehaviour`: `Vector2 Move { get; }`, eventos `Action InteractPressed`, `Action CancelPressed`; referências serializadas às três ações. Habilitar/desabilitar e assinar/desassinar de modo simétrico; limpar Move ao desabilitar/perder foco.
- Produz `PlayerMovement : MonoBehaviour`: `void SetMoveInput(Vector2 input)`, `void SetControlEnabled(bool enabled)`, `bool ControlEnabled { get; }`. Limitar magnitude a 1, preservar vetores menores, aplicar velocidade configurada.
- Produz `FoundationInputRouter : MonoBehaviour`: `void HandleInteractPressed()`, `void HandleCancelPressed()`. Nesta etapa apenas encaminha Move; completar despacho nas tarefas 3/4. Não criar métodos que lancem NotImplementedException para futuros componentes.

- [x] Escrever testes: `DiagonalHasSameSpeedAsAxis` compara velocidades para (1,0) e (1,1), ambas 3 ±0,001; `ReleaseAndOppositeKeysStopMovement` exige velocidade zero ao soltar e ao pressionar direções opostas; `DisabledControlsStopImmediately` bloqueia enquanto move e exige velocidade zero.
- [x] Escrever testes de entrada com teclado virtual: WASD e setas geram o mesmo vetor; pressionar/segurar E por vários ticks de entrada emite um evento; liberar e pressionar novamente emite o segundo; perder foco limpa movimento. Isolar e restaurar dispositivos/estado em teardown.
- [x] Criar somente a infraestrutura necessária e executar as fixtures para confirmar as falhas do comportamento ausente; distinguir falhas de infraestrutura no registro.
- [x] Implementar entrada e movimento; criar obstáculos temporários nos testes de física e verificar colisão em faces e cantos, sem atravessamento nem bloqueio ao afastar-se. Em `SpeedDoesNotDependOnRenderRate`, simular o mesmo segundo com passos físicos iguais e diferentes frequências de atualização da intenção; comparar deslocamento com tolerância 0,05.
- [x] Executar as três fixtures; exigir todos os testes aprovados. Evidências: 3 EditMode + 29 PlayMode, zero falhas.
- [x] Revisar somente os arquivos desta tarefa e fazer commit seletivo: `feat: add foundation player movement`. Alterações do Editor em ProjectSettings ficam fora da entrega.

### Tarefa 2 — Câmera ortográfica (S01-02 / S01-CAM)

Detalhamento autorizado: [plano da tarefa 2](2026-10-15-sprint-01-task-02-camera.md). Implementação validada com seis testes PlayMode; [evidências](../../sprints/sprint-01-task-02-progress.md). Aceite visual na tarefa 5.

**Files:** criar `Assets/Scripts/Camera/CameraFollow.cs` e `Assets/Tests/PlayMode/CameraFollowTests.cs`.

**Interfaces:** consome Transform do player; produz `CameraFollow : MonoBehaviour` com `void SetTarget(Transform target)`, offset XY serializado e acompanhamento em LateUpdate. Captura Z inicial em Awake; alvo ausente não altera posição nem lança exceção.

- [x] Escrever `FollowsXYAndPreservesInitialZ`: câmera em Z=-10, alvo muda para (4,3); após atualização, XY corresponde ao alvo+offset e Z continua -10. `MissingTargetKeepsCameraPosition` exige posição preservada.
- [x] Executar a fixture e confirmar falha antes da implementação.
- [x] Implementar CameraFollow sem zoom ou dependência nova.
- [x] Executar a fixture e verificar todos os testes aprovados. O julgamento visual de tremor ocorre na tarefa 5.
- [x] Revisar e versionar seletivamente os arquivos da tarefa: `feat: add foundation camera follow`.

### Tarefa 3 — Interação comum e prompt (S01-03 / S01-INT)

Detalhamento autorizado: [plano da tarefa 3](2026-10-15-sprint-01-task-03-interaction.md). Componentes implementados e testados; [evidências](../../sprints/sprint-01-task-03-progress.md). Integração NPC/diálogo e Foundation nas tarefas 4/5.

**Files:** criar os arquivos de Interaction e InteractionPromptView da tabela; criar `Assets/Tests/PlayMode/PlayerInteractionTests.cs`; modificar `FoundationInputRouter.cs`.

**Interfaces:**
- Produz `IInteractable`: `bool CanInteract { get; }`, `string Prompt { get; }`, `void Interact()`.
- Produz `PlayerInteraction : MonoBehaviour`: `IInteractable CurrentTarget { get; }`, `void RefreshTarget()`, `bool TryInteract()`, `void SetInteractionEnabled(bool enabled)`, evento `Action<IInteractable> TargetChanged`. Referências serializadas: ponto, alcance e layer mask. TryInteract revalida disponibilidade/alcance, retornando false sem alvo válido.
- Produz `InteractionPromptView : MonoBehaviour` com `void Show(string text)` e `void Hide()`; apresenta `E — {Prompt}`. PlayerInteraction notifica a view por ligação explícita; sem busca global.
- Produz `InspectableObject : MonoBehaviour, IInteractable`, com alternância de cor observável em cada Interact e texto `Examinar objeto`.
- Roteador consome `PlayerInteraction.TryInteract()` uma vez por evento de E.

- [x] Escrever `SelectsClosestInRange`, `IncludesRangeBoundary`, `NoTargetDoesNothing`, `EqualDistanceKeepsCurrentTarget` e `MultipleCollidersInteractOnce`: verificar alvo escolhido, retorno e contagem exata de chamadas em dublês de interação.
- [x] Escrever `DestroyedOrDisabledTargetIsIgnored` e `PromptTracksAvailability`: remover/desabilitar alvo depois da seleção, pressionar E e exigir zero chamadas, ausência de exceção e prompt oculto; reativar exige redetecção.
- [x] Executar os testes e confirmar falha; implementar consulta de colliders 2D, deduplicação, escolha estável, revalidação e prompt. Não impor limite silencioso de candidatos de um buffer fixo.
- [x] Conectar roteador à interação e estender FoundationInputTests: manter E não repete a mudança de cor; uma segunda pressão gera a segunda chamada.
- [x] Executar PlayerInteractionTests e FoundationInputTests; exigir todos aprovados.
- [x] Revisar e versionar seletivamente: `feat: add shared world interaction`.

### Tarefa 4 — Conversa e controle exclusivo da entrada (S01-04 / S01-DIA)

Detalhamento autorizado: [plano da tarefa 4](2026-10-15-sprint-01-task-04-dialogue.md). Componentes implementados e testados; [evidências](../../sprints/sprint-01-task-04-progress.md). Revisão independente final concluída sem achados; montagem e aceite visual na tarefa 5.

**Files:** criar os arquivos de Dialogue, NPC e DialogueView da tabela; criar `Assets/Tests/EditMode/DialogueControllerTests.cs` e `Assets/Tests/PlayMode/DialogueInputRoutingTests.cs`; modificar `FoundationInputRouter.cs`.

**Interfaces:**
- Produz `DialogueData : ScriptableObject`: `string Speaker { get; }`, `IReadOnlyList<string> Lines { get; }`, `void Initialize(string speaker, string[] lines)` para criação de conteúdo/testes; sessão não altera estes dados. Conteúdo null, sem falas ou com todas as falas vazias é inválido; ignorar falas individuais vazias.
- Produz `DialogueController : MonoBehaviour`: `bool IsOpen { get; }`, `bool TryOpen(DialogueData data)`, `void Advance()`, `void Close()`, eventos `Action<bool> OpenChanged`, `Action<string,string> LineChanged` (speaker, texto). TryOpen com sessão aberta retorna false; Close é idempotente; OnDisable fecha a sessão.
- Produz `DialogueView : MonoBehaviour`: `void ShowLine(string speaker, string text)`, `void Hide()`; apresentação uGUI somente.
- Produz `NpcInteractable : MonoBehaviour, IInteractable`: referências a DialogueData e DialogueController; indisponível sem conteúdo/controlador válido ou com sessão já aberta; prompt `Conversar`.
- Roteador consome IsOpen: se estava aberto no início de E, chama Advance; senão chama TryInteract. Cancel fecha somente a sessão ativa. OpenChanged bloqueia/libera PlayerMovement e PlayerInteraction; ao habilitar o roteador, sincronizar com o estado atual. Ao desabilitar, remover assinaturas e liberar controles.

- [x] Escrever testes com falas `Primeira`, `Segunda`: abrir mostra Primeira; Advance mostra Segunda; novo Advance fecha; reabrir começa em Primeira. Assert de Speaker, IsOpen, eventos e dados originais inalterados.
- [x] Escrever `EmptyDialogueDoesNotLock`, `CloseIsIdempotent`, `DisableReleasesControls`: entradas inválidas retornam false, fechamento repetido não duplica evento e desabilitação restaura movimento/interação.
- [x] Escrever testes de integração com teclado virtual: E que abre não avança; E mantido não repete; novo E avança uma fala; movimento/objeto ficam bloqueados; Escape fecha sem interagir; conclusão e cancelamento permitem mover novamente, inclusive com tecla de movimento ainda mantida.
- [x] Executar e confirmar falhas; implementar conteúdo, sessão, NPC, view e despacho exclusivo. Encerrar a sessão antes de remover ligações necessárias à liberação de controles.
- [x] Executar DialogueControllerTests, DialogueInputRoutingTests e as fixtures de entrada/interação anteriores; exigir aprovação de todos e ausência de exceções.
- [x] Revisar e versionar seletivamente: `feat: add basic npc dialogue`.

### Tarefa 5 — Cena e prefabs integrados (S01-05 / S01-INTG)

Detalhamento autorizado: [plano da tarefa 5](2026-10-15-sprint-01-task-05-foundation-scene.md). Implementado em 6ff1a9e/f258c6f; [evidências](../../sprints/sprint-01-task-05-progress.md). Revisão independente concluída sem achados; aceite humano na tarefa 6.

**Files:** criar cena, três prefabs e CaioFoundation.asset da tabela; criar `Assets/Tests/PlayMode/FoundationSceneTests.cs`. Criar assets visuais placeholder somente se necessários, em `Assets/Art/Placeholders/`. Modificar README com instruções reais de abertura da cena.

**Interfaces:** consome os componentes anteriores por referências serializadas; produz Foundation aberta diretamente no Editor. Testes carregam a cena pelo caminho com suporte de teste do Editor; não é necessário alterar Build Settings nem criar fluxo de build nesta sprint.

- [x] Escrever FoundationSceneTests: carregar a cena, localizar um player/câmera, validar referências dos componentes e verificar NPC/objeto e Canvas ativos. Confirmar falha pela ausência da cena antes da montagem.
- [x] Criar pelo Editor uma cena com chão, limites e obstáculo central, câmera ortográfica, player, NPC e objeto. Configurar ponto/alcance/layers, input, roteador e ligações de UI; salvar prefabs e instâncias sem referências cruzadas inválidas.
- [x] Criar três falas para Caio: `Tenho a sensação de que deveria estar esperando alguém.`, `Esta praça parece guardar uma lembrança.`, `Talvez eu consiga entender isso depois.` Não registrar pistas nem memórias.
- [x] Configurar Canvas, prompt e diálogo com nomes/textos em português, instruções `WASD / Setas: mover | E: interagir` e `E: continuar | Esc: fechar` no diálogo. Exibir texto completo sem clipping em 1920×1080 e 1280×720 na Game View.
- [x] Adicionar testes `ReloadResetsTransientState` e `EnableDisableDoesNotDuplicateInput`: conversar/alterar objeto, recarregar, exigir diálogo fechado, cor inicial e próxima conversa na primeira fala; alternar habilitação do roteador e exigir uma chamada por E.
- [x] Executar FoundationSceneTests e suíte PlayMode; percorrer a cena, observar estabilidade da câmera e verificar referências/Console. Corrigir falhas e repetir somente as verificações afetadas.
- [x] Revisar assets e `.meta`, atualizar README e versionar seletivamente: `feat: integrate foundation test scene`.

### Tarefa 6 — Aceite e evidências (S01-06 / todos)

**Files:** criar `docs/sprints/sprint-01-evidence.md`; atualizar `docs/sprints/sprint-01.md` e README conforme o estado real.

**Interfaces:** consome testes e roteiro do backlog; produz evidências por requisito, sem alterar escopo.

- [ ] Executar suíte EditMode e PlayMode completa uma vez sobre a entrega integrada; registrar resultados e relatórios disponíveis.
- [ ] Executar os onze passos do roteiro manual do backlog, incluindo faces/cantos, desempate, conversa vazia, cancelamento e recarga; registrar resultado por S01-MOV/CAM/INT/DIA/INTG, versão do Editor, data e revisão ou indicação de working tree.
- [ ] Inspecionar Console após o fluxo, Missing Scripts/referências nos componentes entregues e pareamento de assets/`.meta`. Registrar qualquer erro preexistente separadamente, com evidência.
- [ ] Revisar diff final contra spec e limites de escopo; resolver defeitos encontrados com teste de regressão apropriado antes de repetir a verificação afetada.
- [ ] Atualizar estados e checklists somente com evidência; marcar impedimentos e validações não executadas. Fazer commit seletivo da documentação se seguro: `docs: record sprint 1 acceptance evidence`.

## Cobertura e revisão do plano

| Requisito | Tarefas | Evidência principal |
| --- | --- | --- |
| S01-MOV | 1, 5, 6 | Movimento normalizado, física, controles e roteiro |
| S01-CAM | 2, 5, 6 | XY/Z, teste visual de estabilidade |
| S01-INT | 3, 4, 5, 6 | Alcance, desempate, disponibilidade, uma chamada por E, prompt |
| S01-DIA | 4, 5, 6 | Sequência, isolamento da entrada, cancelamento e dados vazios |
| S01-INTG | 5, 6 | Cena, prefabs, recarga, legibilidade, Console e referências |

Autorrevisão documental: todos os grupos da spec têm tarefa e evidência; os cinco riscos de Review Focus estão associados a testes; assinaturas dos produtores e consumidores foram conferidas. Nenhuma evidência de execução é declarada neste plano.

## Handoff

Aguardar revisão do plano e escolha do método antes de implementar. Recomenda-se execução nativa nesta conversa, pois as entregas dependem dos mesmos componentes, prefabs e Editor. A alternativa é execução por subagentes com revisão a cada tarefa, com custo maior de contexto. Revisão final e restrições de ferramentas devem seguir as skills do método escolhido; não prometer revisão independente se ela não foi executada.
