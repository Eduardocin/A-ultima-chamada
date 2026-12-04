# Arquitetura de Sistemas

Data: 2026-12-03

Este documento descreve como o jogo guarda e usa o progresso do jogador: pistas, memórias, entregas, portões, troca de cena e fim de jogo. Ele não descreve o plano técnico, mas registra o que foi implementado. A seção [Plano técnico × implementação](#plano-técnico--implementação) explica as diferenças.

## Visão geral

1. **Dados.** Memórias e pistas são ScriptableObjects (`MemoryData`, `ClueData`) que o jogo apenas lê. O que o jogador já fez fica em um componente por cena, o `InvestigationState`, guardado só pelos IDs.
2. **Eventos.** O `InvestigationState` avisa quando o estado muda, e cada parte (portão, cenário, música, HUD) reage do seu jeito.
3. **Estado.** Ao sair de uma cena, o estado é copiado para o `SceneTravelSession`. A próxima cena restaura essa cópia ao carregar. Não há save em disco.

```
 Dados (somente leitura)           Estado da partida (1 por cena)          Quem reage
 ┌──────────────┐                 ┌──────────────────────────┐            ┌────────────────────────┐
 │ MemoryData   │◄── lê ──────────│ InvestigationState       │── evento ─►│ MemoryGate (portões)   │
 │ ClueData     │                 │  pistas encontradas      │            │ Apresentações do mundo │
 └──────────────┘                 │  memórias descobertas    │            │ Música e SFX           │
                                  │  memórias recuperadas    │            │ HUD, objetivo, diário  │
 Quem altera                      └────────────▲─────────────┘            └────────────────────────┘
 ┌──────────────────────────┐                  │ Capture / Restore
 │ MemoryPickup             │── descobre ──────┤
 │ ClueObject / ClueInteract│── registra ──────┤      ┌──────────────────────┐
 │ InvestigationNpc         │── reconstrói ────┘      │ SceneTravelSession   │ (estático, entre cenas)
 └──────────────────────────┘                         └──────────────────────┘
```

Todo o código fica em `Assets/Scripts`, nos namespaces `UltimaChamada.Investigation` e `UltimaChamada.Interaction`.

## Dados: `MemoryData` e `ClueData`

Os assets ficam em `Assets/ScriptableObjects/Investigation/` (Praça na raiz, depois `Cafeteria/` e `Tower/`). O jogo nunca escreve neles em tempo de execução.

**`MemoryData`** (`Investigation/MemoryData.cs`)

| Campo | Uso | Regra |
| --- | --- | --- |
| `id` | Chave da memória no estado | obrigatório, único |
| `title` | Nome mostrado no HUD e no diário | — |
| `associatedNpcId` | Quem pode receber a memória | tem de ser igual ao `npcId` de um `InvestigationNpc` |
| `requiredClues` | Pistas necessárias para reconstruir | sem espaços vazios |
| `reconstructedText` | Frase completa, com todas as pistas | até 100 caracteres, sem citar o dono |
| `openingFragment` | Trecho mostrado ao descobrir | até 30 caracteres, sem pontuação final |

**`ClueData`** (`Investigation/ClueData.cs`): `id` (obrigatório e único), `title`, `description` e `memoryFragment` (até 30 caracteres, sem pontuação final). O fragmento entra na frase parcial da memória.

### Conteúdo atual

| Área | Memória (`id`) | Dono | Pistas (`id`, na ordem de `requiredClues`) | Quem descobre a memória |
| --- | --- | --- | --- | --- |
| Praça | `friendship` — Amizade | `caio` | `fragment` (carta), `note` (bilhete no banco), `photo` (fotografia) | carta |
| Cafeteria | `music` — Música | `marta` | `sheet_music` (partitura), `cafe_photo` (fotografia), `gramophone` (vitrola) | partitura |
| Torre | `memory_tower` — Memória Final | `helena` | `clue_tower_parchment` (pergaminho), `clue_tower_hourglass_quill` (ampulheta), `clue_tower_framed_photos` (retratos) | pergaminho |

Os IDs têm dois padrões (`friendship`, `note` e `memory_tower`, `clue_tower_*`). Os dois funcionam; renomear agora quebraria testes e cenas, então a mistura fica documentada aqui.

## Estado da partida: `InvestigationState`

`Investigation/InvestigationState.cs`. Existe **um por cena** (Praça, Cafeteria, Torre), com `DefaultExecutionOrder(-10000)` para restaurar o estado antes de qualquer outro componente ler.

Guarda três conjuntos de IDs (pistas encontradas, memórias descobertas e memórias recuperadas) e dois de controle do vídeo de recompensa (`presentedByVideo` e `presentationPending`).

**Consultas**

| Método | Verdadeiro quando |
| --- | --- |
| `HasClue(pista)` | a pista foi encontrada |
| `IsDiscovered(memória)` | o fragmento da memória foi coletado |
| `CountFound(memória)` | número de pistas necessárias já encontradas |
| `CanReconstruct(memória)` | descoberta, ainda não recuperada e com todas as pistas |
| `IsRecovered(memória)` | entregue ao dono |
| `IsPresented(memória)` | recuperada e com o vídeo de recompensa já terminado |

**Alterações**: `DiscoverClue`, `DiscoverMemory` e `TryReconstruct(memória, npcId)`. Esta última só aceita se `CanReconstruct` for verdadeiro **e** o `npcId` for o dono. Todas são idempotentes: repetir não muda nada nem dispara eventos de novo.

**Eventos**

| Evento | Quando dispara | Quem escuta |
| --- | --- | --- |
| `ClueDiscovered` | pista nova | `InvestigationSfx`, notificações |
| `MemoryDiscovered` | fragmento coletado | `InvestigationSfx`, HUD |
| `MemoryRecovered` | entrega aceita | `MemoryPresentation` (inicia o vídeo), `PlazaMusic`, `InvestigationSfx`, `MemoryJournalView` |
| `PresentationChanged` | recompensa visual liberada (logo após a entrega, ou ao fim do vídeo) | `MemoryGate`, `PlazaNarrativePresentation`, `CafeteriaAmbientPresentation`, `TowerAnimationPresentation`, `StateSpriteSwap` |
| `Changed` | qualquer mudança, inclusive ao restaurar | HUD (`InvestigationHudView`), `ObjectiveBannerView`, `MemoryJournalView` |

### Estados de uma memória

O plano previa um enum com cinco estados. Na implementação, o estado é **deduzido** dos conjuntos, o que evita guardar a mesma informação em dois lugares:

| Estado do plano | Como é deduzido |
| --- | --- |
| Locked | a área ainda não está acessível (o bloqueio é o portão, não a memória) |
| Discovered | `IsDiscovered` e nenhuma pista |
| Investigating | `IsDiscovered` e `0 < CountFound < total` |
| Reconstructed | `CanReconstruct` |
| Recovered | `IsRecovered` (e `IsPresented` depois do vídeo) |

Pistas achadas **antes** do fragmento contam normalmente: o NPC só passa a reagir depois que a memória é descoberta.

## Fluxo de uma memória

```
MemoryPickup ──DiscoverMemory──► memória descoberta (+ primeira pista)
ClueObject / ClueInteractable ──DiscoverClue──► pistas
InvestigationNpc (estágio Ready) ──TryReconstruct──► memória recuperada
   └─ MemoryRecovered ─► MemoryPresentation toca o vídeo (o jogo congela)
                          └─ fim do vídeo ─► CompletePresentation ─► PresentationChanged
                                                └─ portão abre, cenário muda
```

- **`MemoryPickup`** (`Interaction/MemoryPickup.cs`): coleta o fragmento, descobre a memória e pode registrar uma pista junto (a carta, a partitura e o pergaminho fazem isso). Ver [ADR-006](../decisions/ADR-006-memory-pickup-discovery.md).
- **Pistas** têm duas versões: `ClueObject`, que registra pelo `ClueManager` e é usado na Praça ([ADR-007](../decisions/ADR-007-clue-manager-objects.md)), e `ClueInteractable`, que fala direto com o estado e aceita um texto alternativo depois de outra pista (`conditionClue`). Ele é usado na Cafeteria e na Torre ([ADR-012](../decisions/ADR-012-cafeteria-interacoes-passagens.md)); por exemplo, a vitrola muda de texto depois da fotografia.
- **`InvestigationNpc`** (`Investigation/InvestigationNpc.cs`) escolhe a fala por estágio: `NoClues`, `Partial`, `Ready` e `Recovered`. No estágio `Ready`, falar com o dono abre a fala de revelação e chama `TryReconstruct`. É a "entrega" do GDD. Os NPCs Caio e Helena vêm de prefabs (`CaioNarrative`, `Helena`); a Dona Marta está na cena da Cafeteria.
- **`MemoryPresentation`** (`Investigation/MemoryPresentation.cs`) registra a memória como "apresentada por vídeo". Depois da entrega, espera o diálogo fechar, toca o vídeo pelo `VideoInterlude` e só então libera a recompensa visual. A memória e o diálogo de recuperada valem na hora; só o portão e o cenário esperam.

**Proteções contra travamento no vídeo**: se o clipe faltar, der erro, for pulado (E, Enter ou Esc) ou passar do tempo previsto, o `VideoInterlude` encerra e libera a recompensa. Se a cena for desativada durante o vídeo, `UnregisterPresentation` também libera.

## Progressão e desbloqueios

O plano previa um `ProgressionManager` com flags. Na implementação, a progressão é uma **cadeia de portões**, cada um preso a uma memória:

| Onde | Componente | Abre quando | Leva a |
| --- | --- | --- | --- |
| Praça, portão norte | `MemoryGate` (`friendship`) + `SceneExit` | `IsPresented(friendship)` | Cafeteria (`from_plaza`) |
| Cafeteria, porta | `SceneExit` sem portão | sempre | Praça (`from_cafe`) |
| Praça, portão sul | `MemoryGate` (`music`) + `SceneExit` | `IsPresented(music)` | Torre (`from_plaza`) |
| Torre, saída sul | `SceneExit` sem portão | sempre | Praça (`from_tower`) |
| Torre, sino | `SceneEndingInteractable` (`memory_tower`) | `IsRecovered(memory_tower)` e o sino examinado uma vez depois disso | Ending |

Como cada área só fica acessível depois da memória anterior, a Memória Final só pode ser recuperada com Amizade e Música já recuperadas, sem precisar de uma regra separada. A passagem para a Torre está em [ADR-014](../decisions/ADR-014-plaza-tower-passage.md).

- **`MemoryGate`** (`Investigation/MemoryGate.cs`): enquanto fechado, mostra o diálogo de portão trancado; ao abrir, desliga o colisor e troca o sprite. O campo `afterMemory` só escolhe a arte do portão no cenário restaurado.
- **`SceneExit`** (`Interaction/SceneExit.cs`): é um gatilho depois do portão. Ao entrar com o portão aberto, tira a foto do estado (`Capture`), prepara a viagem e faz o fade. `fallbackScene` só é usado se a cena de destino não estiver no build.

## Estado entre cenas: `SceneTravelSession`

`Interaction/SceneTravelSession.cs` é uma classe estática que guarda **uma** viagem pendente: cena de destino, ponto de chegada e a foto do estado (`Snapshot`, com pistas, memórias descobertas e recuperadas).

1. `SceneExit` ou `SceneEndingInteractable` chamam `Prepare(destino, chegada, state.Capture())`.
2. Na cena nova, o `InvestigationState` restaura a foto no `Awake`, e o `SceneArrival` (`DefaultExecutionOrder(-9000)`) põe o jogador no marcador da chegada e chama `Complete`, que limpa a viagem pendente.
3. As apresentações leem o estado já restaurado no `OnEnable`, e a área aparece restaurada se a memória dela já foi recuperada.

**Começar de novo sem estado sujo**: `TitleMenu` chama `SceneTravelSession.Reset()` ao clicar em Jogar, e o mesmo `Reset` roda ao abrir o jogo (`RuntimeInitializeOnLoadMethod`). Como o estado vive em componentes das cenas, carregar a Praça sem foto pendente começa do zero. Voltar ao título pela pausa ou pelo fim do jogo e jogar de novo passa por esse `Reset`.

**Limitações conhecidas**

- O vídeo pendente (`presentationPending`) não viaja na foto. Isso é intencional, porque o vídeo congela o jogo e não dá para sair da cena no meio dele.
- Toda saída de cena nova precisa chamar `Prepare` com `state.Capture()`; sem isso, o progresso se perde na troca.
- Não há save/load em disco (fora do escopo do MVP, segundo o GDD).

## Objetivo e HUD

O objetivo atual é calculado a partir do estado, sem guardar nada:

- `ObjectiveBannerView` e `InvestigationHudView` montam a frase por memória e por estágio, com textos configurados em cada cena. Na Praça, `nextMemory` / `nextRecoveredObjective` trocam o objetivo para "Atravesse o portão ao sul, rumo à Torre." quando a Música já foi recuperada.
- `InvestigationObjective` guarda os textos padrão, usados quando a cena não configura um. O texto padrão "portão ao sul, rumo à Cafeteria" está desatualizado (o portão da Cafeteria é o norte), mas só aparece na cena de teste `PracaTeste`, porque a Praça do jogo usa o texto da cena.
- `MemoryJournalView` (tecla M) é o quadro de memórias: mostra quantas memórias já foram recuperadas e, para cada uma, as pistas encontradas (as que faltam aparecem como "???").

## Plano técnico × implementação

| Plano técnico | O que existe | Por quê |
| --- | --- | --- |
| `GameManager` | `TitleMenu`, `SceneFader`, `SceneExit`, `SceneEndingInteractable` | O `AGENTS.md` evita um gerenciador global; cada peça tem uma responsabilidade pequena |
| `StoryFlags` (`Set`, `Get`, `OnFlagChanged`) | conjuntos de IDs do `InvestigationState` + eventos | Uma flag era sempre "pista X encontrada" ou "memória Y recuperada"; os conjuntos guardam isso sem duplicar |
| `MemoryState` / `NPCState` / `ClueType` | estado deduzido; `InvestigationNpc.Stage`; tipo de pista não foi necessário | Menos informação repetida e menos chance de estados contraditórios |
| `MemoryManager`, `ClueManager`, `InvestigationManager` | `InvestigationState` + `ClueManager` | O estado inteiro cabe em um componente pequeno e testável |
| `MemoryDelivery` | `InvestigationNpc` + `TryReconstruct` | A entrega acontece na conversa com o dono |
| `ProgressionManager` | cadeia `MemoryGate` → `SceneExit` | A ordem das áreas já garante a ordem das memórias |
| `WorldStateController` | apresentações por área ouvindo `PresentationChanged` | Cada cena troca Before/After do seu jeito |
| Persistência entre cenas | `SceneTravelSession` | Em memória, sem save em disco |

As flags do plano técnico correspondem a estas consultas:

| Flag do plano | Consulta equivalente |
| --- | --- |
| `memory_friendship_discovered` | `IsDiscovered(friendship)` |
| `clue_bench_found` / `clue_photo_found` | `HasClue(note)` / `HasClue(photo)` |
| `friendship_memory_recovered` | `IsRecovered(friendship)` |
| `cafe_unlocked` | `IsPresented(friendship)` (portão norte aberto) |
| `music_memory_recovered` | `IsRecovered(music)` |
| `tower_event_revealed` | fala de revelação da Dona Marta (`MartaReady`), sem estado próprio |
| `tower_unlocked` | `IsPresented(music)` (portão sul aberto) |
| `final_memory_recovered` | `IsRecovered(memory_tower)` |

## Testes

Os testes de Sistemas ficam em `Assets/Tests` e rodam no Test Runner do Unity:

- **EditMode**: `InvestigationStateTests`, `ClueManagerTests`, `InvestigationNpcTests`, `SceneTravelSessionTests`, `Sprint4LogicTests`, `MemoryCardTextTests`.
- **PlayMode**: `InvestigationFlowTests`, `MemoryPickupTests`, `ClueObjectTests`, `CafeteriaJourneyTests`, `S06EntryFlowTests`, `TowerEndingTests`, `Ui12GateTests`, `Ui14MemoryVideoTests`.

## Como foi verificado

- **Fatos verificados por leitura do código e das cenas** em `b9a88ca`: classes, métodos, eventos e quem os escuta; ligação de portões, saídas e marcadores de chegada nas cenas `PlazaTerrainV2Prototype`, `Cafeteria` e `Tower`; IDs, donos e pistas dos assets de memória.
- **Dados conferidos por script fora do Unity:** nenhum ID repetido, nenhuma pista vazia, cada pista usada por uma única memória, donos com NPC correspondente e textos dentro dos limites dos campos.
- **Não verificado nesta redação:** nenhum teste foi executado e o jogo não foi aberto no Editor para escrever este documento. Os resultados de testes mais recentes estão nos registros de execução, como o [ui-14-progress](../sprints/ui-14-progress.md).
- **Ainda não existe validador automático** dos assets de memória e pista (S6-IA-02, proposto): as regras da seção [Dados](#dados-memorydata-e-cluedata) são conferidas à mão ao criar ou editar um asset.

## Como adicionar uma memória nova

1. Crie as `ClueData` (menu *Última Chamada/Clue*) com `id` único e `memoryFragment` de até 30 caracteres.
2. Crie a `MemoryData` (menu *Última Chamada/Memory*) com `id` único, `associatedNpcId` igual ao `npcId` do dono e as pistas em `requiredClues`, sem espaços vazios.
3. Na cena: um `MemoryPickup` para o fragmento, `ClueInteractable` para as pistas, um `InvestigationNpc` com as quatro falas e, se houver vídeo, um `MemoryPresentation`.
4. Para liberar a área seguinte: um `MemoryGate` com a memória nova e um `SceneExit` com `state` e `arrivalId` preenchidos, além do marcador correspondente no `SceneArrival` da cena de destino.
5. Ligue o mesmo `InvestigationState` da cena em todos esses componentes.
