# Cafeteria After Animation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Dar vida à Cafeteria restaurada com notas musicais, vapor, disco girando e folhagem discreta, mantendo o Before e o gameplay existentes.

**Architecture:** Sequências PixelLab em camadas locais, reproduzidas por `TowerSpriteSequence` sem modificar essa classe. Um `CafeteriaAmbientPresentation` observa `InvestigationState` e ativa as sequências somente após recuperar `Memory_music`; a cena mantém referências explícitas e os renderizadores originais como apresentação estática.

**Tech Stack:** Unity 6000.5.9f1, C#, URP 2D, SpriteRenderer, Unity Test Framework, Unity CLI, PixelLab.

**Spec:** `docs/superpowers/specs/2026-11-17-cafeteria-after-animation-design.md`; base narrativa em `docs/specs/sprint-05-cafeteria.md`.

Status: plano aprovado e execução nativa iniciada em 2026-11-17. O usuário dispensou reviews adicionais e pediu evidências para aprovação própria. Não haverá reviewer subagent.

## Global Constraints

- Unity `6000.5.9f1`; namespace `UltimaChamada`; sem atualizar pacotes, URP ou ProjectSettings.
- Movimento novo somente no After, após recuperar `Memory_music` com Dona Marta; preservar idles existentes.
- Preservar cena local modificada, layout, 768 células, pares Before/After, sprites fonte, apoios, colisões, três pistas, Dona Marta, HUD, diálogos, porta e áudio.
- Cenas e importação por API do Unity, nunca YAML manual.
- Builders, backups, candidatos rejeitados e scripts de geração em `.superpowers/`, fora de `Assets` e do commit; assets finais com `.meta`.
- Não renomear nem modificar `TowerSpriteSequence`; não modificar a Torre ou incluir alterações de ProjectSettings no conjunto.
- Aprovação visual e testes são evidências distintas. Não marcar sprint concluída sem integração e versionamento pela equipe.

## Review Focus

1. Descoberta/pistas ou recuperação de outra memória não podem antecipar os efeitos — teste `OnlyMusicRecoveryActivatesSequences`, tarefa 1.
2. Reativação do controlador numa partida já restaurada e reload em Before devem sincronizar sem frames antigos — testes `ReenableSynchronizesRecoveredState` e `ReloadStartsBefore`, tarefas 1/3.
3. Camada inválida ou removida não deve deixar duplicação visível nem bloquear as demais — teste `InvalidReplacementKeepsStaticRenderer`, tarefa 1.
4. A troca Before/After, em qualquer ordem de callback, não deve deixar o renderizador original e a sequência sobrepostos — teste `RecoveryReplacesVisualsWithoutMovingSupports`, tarefa 3.
5. Efeitos não podem cobrir pistas/UI ou parecer presos à porta; sorting e emissão seguem o apoio — teste `LayersUseSupportDepthAndPreserveClues` e aceite visual, tarefa 3.

## File Structure

| Arquivo | Responsabilidade |
|---|---|
| `Assets/Scripts/World/CafeteriaAmbientPresentation.cs` + `.meta` | Estado After, tempo, visibilidade de camadas e substituição estática. |
| `Assets/Scripts/World/TowerSpriteSequence.cs` | Reutilizar sem alterações: frames, FPS, fase e visibilidade. |
| `Assets/Tests/EditMode/CafeteriaAmbientPresentationTests.cs` + `.meta` | Transições e ciclo de vida determinísticos. |
| `Assets/Tests/PlayMode/CafeteriaAmbientSceneTests.cs` + `.meta` | Cena salva, integração temporal, física e narrativa. |
| `Assets/Art/Environment/Cafeteria/Animations/{Notes,MachineSteam,CupSteam,Record,Vine}/Sequence.png` + `.meta` | Somente folhas finais aprovadas, com sprites fatiados. Incluir `.meta` das novas pastas. |
| `Assets/Scenes/Cafeteria.unity` | Integrar efeitos sem reconstruir a montagem. Preservar `.meta` e GUID existentes. |
| `.superpowers/cafeteria-after-animation/` | Baseline, fontes auxiliares, previews, geração, importação e edição one-shot fora do jogo. |
| `docs/evidence/cafeteria-after-animation-2026-11-17/{README.md,baseline.json,sequences.json,generation-manifest.json,validation.json}` | Proveniência, parâmetros finais e evidências. Capturas Before/After e GIFs aceitos no mesmo diretório. |
| `docs/specs/sprint-05-cafeteria.md` | Referenciar requisitos CAF-A01 a CAF-A07 e registrar resultados efetivamente obtidos. |

## Task 1: Controlador After e baseline protegido — CAF-A01/06/07

**Files:** criar `Assets/Scripts/World/CafeteriaAmbientPresentation.cs`, `Assets/Tests/EditMode/CafeteriaAmbientPresentationTests.cs`, respectivos `.meta`; criar baseline local e `docs/evidence/cafeteria-after-animation-2026-11-17/baseline.json`.

**Interfaces:**
- Consome `InvestigationState.IsRecovered(MemoryData)`, evento `MemoryRecovered`, `DiscoverMemory`, `DiscoverClue`, `TryReconstruct`.
- Consome `TowerSpriteSequence.Configure(SpriteRenderer, Sprite[], float, float = 0f): bool`, `EvaluateAt(float): void`, `SetVisible(bool): void`.
- Produz `CafeteriaAmbientPresentation.Configure(InvestigationState stateRef, MemoryData memoryRef, TowerSpriteSequence[] layers, SpriteRenderer[] staticSources): void`. Arrays paralelos, mesmo tamanho; `staticSources[i]` nulo significa sobreposição sem fonte para esconder. Tamanhos distintos lançam `ArgumentException` antes de alterar vínculos existentes.
- Produz `RefreshPresentation(): void` e `EvaluateAt(float elapsedSeconds): void`. `Configure` não avança tempo. A sequência é válida quando `SetVisible(true)` realmente habilita seu SpriteRenderer; camada inválida mantém a fonte estática. Esta integração exige o renderer no mesmo GameObject da sequência.

- [x] **Step 1:** Registrar `git status`, stage, versão e hash da cena atual; copiar cena e `.meta` para `.superpowers/cafeteria-after-animation/`. Registrar hashes de todos os PNG/`.meta` Before/After existentes, transform/renderer/collider dos apoios e referências narrativas. Capturar o estado salvo no Editor se houver: não sobrescrever trabalho não salvo nem executar `CafeteriaSceneBuilder`.
- [x] **Step 2:** Criar os testes abaixo usando memória/clues reais de teste válidos e sprites em memória; adicionar o componente por reflexão até existir, como nos testes da Torre. Não criar dependência de testes sobre PixelLab ou rede.

| Teste | Asserções determinísticas |
|---|---|
| `OnlyMusicRecoveryActivatesSequences` | Before, `DiscoverMemory` e pistas: renderer desabilitado; outra memória recuperada: continua oculto; `TryReconstruct(music, "marta")`: renderer habilitado. |
| `DisableRestoresSourcesAndStopsPresentation` | Após After, desativar controlador oculta sequência e reativa fonte; `EvaluateAt(1)` desativado não troca frame. |
| `ReenableSynchronizesRecoveredState` | Recuperar música com controlador desativado; habilitar e atualizar apresentação: camada visível, fonte oculta, avaliação inicial reiniciada em zero. |
| `InvalidReplacementKeepsStaticRenderer` | Frame nulo ou sequência ausente: fonte habilitada, nenhuma exceção; outra camada válida continua visível. |
| `ConfigureRejectsMismatchedArraysWithoutLosingBindings` | Arrays 2/1 lançam `ArgumentException`; configuração válida anterior permanece funcional. |
| `EvaluationPreservesSupportsAndSanitizesTime` | Tempo 0 e 0,25 selecionam frames correspondentes; negativo, NaN e infinito equivalem a zero. Transform do apoio e materiais compartilhados permanecem iguais. |

- [x] **Step 3:** Executar `unity test . --mode EditMode --filter CafeteriaAmbientPresentationTests --output .superpowers/cafeteria-after-animation/tests-controller-red.xml`; confirmar falha por componente ausente, não por fixture inválida.
- [x] **Step 4:** Implementar somente a interface definida. Assinar/desassinar `MemoryRecovered`; `OnEnable` sincroniza e zera tempo, `OnDisable` oculta sequências e restaura fontes. `Update` avança por `Time.deltaTime` somente em Play + After. Reconfigurar primeiro restaura vínculos antigos. Não usar buscas globais ou alterar os assets da memória. O controlador não avança tempo no modo de edição; sincroniza o estado estático por ExecuteAlways.
- [x] **Step 5:** Repetir o filtro e executar EditMode `Tower` para cobrir a dependência reutilizada. Esperado: todos passam; fontes e cena continuam inalteradas nesta tarefa. Salvar resultados; preparar commit seletivo `feat(cafeteria): controlar animacoes ambientais pelo estado da musica` somente quando o usuário autorizar commits deste trabalho.

## Task 2: Folhas PixelLab e importação — CAF-A02/03/04/05/07

**Files:** criar as cinco famílias de `Animations` indicadas acima e seus `.meta`; criar `sequences.json`, `generation-manifest.json` e previews nas evidências; helpers locais em `.superpowers/cafeteria-after-animation/`.

**Interfaces:**
- Produz sprites por `AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()`, ordenados por índice explícito registrado no manifesto.
- `sequences.json` contém para cada família: caminho final, frameCount, FPS, pivot normalizado, PPU, canvas e ordem dos frames; para cada instância: apoio por caminho único, offset local, escala e fase em segundos. Pivôs/PPU são calibrados pelo tamanho atual do apoio e registrados como números finais antes da integração, nunca inferidos em runtime.
- Geração usa PixelLab (`animate_image`/`vfx_workbench` e operações de composição suportadas), com contratos consultados na execução. Não pressupor resolução/preço/opções da versão anterior do serviço.

- [x] **Step 1:** Produzir primeiro `Notes` (24 quadros, 12 FPS) e `MachineSteam` (24, 12 FPS). Usar o acabamento dos assets After como referência. Notas com até três símbolos pequenos, trajetórias individuais, saída na corneta e pausa; vapor fino/intermitente, apoio imóvel. Registrar prompts, parâmetros, IDs, tentativas rejeitadas e origens sem versionar URLs temporárias.
- [x] **Step 2:** Fazer preview dos dois ciclos sobre os apoios atuais, no tamanho real de gameplay, usando câmera temporária via Editor API e removendo-a depois. Apresentar ao usuário antes de gerar as famílias restantes. Se houver símbolos deformados, emissão fora do apoio ou acabamento incompatível, corrigir o primeiro lote; não declarar aceite por um GIF isolado ampliado.
- [x] **Step 3:** Após aceite do primeiro lote, produzir `Record` (16, 8 FPS), `CupSteam` (24, 12 FPS) e `Vine` (16, 4 FPS). Record usa a vitrola real, não o sprite do disco com capa. Record/Vine são quadros completos recompostos com região imóvel original e somente disco/folhagem animados; alfa, perspectiva e acabamento devem coincidir. Folhagem: raiz fixa, desvio máximo de dois pixels nativos. Se a composição suportada não preservar o apoio, interromper essa família e apresentar a limitação.
- [x] **Step 4:** Importar/fatiar pela API `TextureImporter`/Sprite Editor do Unity; preservar alfa, filtro e densidade coerentes com cada fonte; manter canvas/pivô constantes entre frames. Ajustar FPS aos valores acima; completar os valores finais de pivô/PPU e instâncias em `sequences.json`. Usar a única xícara avulsa existente, `DeskTeacup`, com fase 0,8 s; a inspeção confirmou que a segunda não existe e não foram adicionados props. Vines existentes usam fases `0,4 × índice` s, por ordem lexicográfica dos caminhos únicos.
- [x] **Step 5:** Verificar por relatório: frames 24/24/24/16/16, FPS 12/12/12/8/4 para Notes/MachineSteam/CupSteam/Record/Vine; mesmo retângulo/pivô por família; frames não idênticos, alfa transparente externo e nenhuma região móvel cortada. Comparar pixels da região imóvel Record/Vine com os originais, registrar máscaras e zero diferenças nessa região; avaliar visualmente loop, acabamento e origem. Essas checagens não devem virar testes que apenas repetem constantes do importador.
- [x] **Step 6:** Preparar commit seletivo das folhas finais, `.meta` e proveniência, `art(cafeteria): adicionar ciclos ambientais do After`, somente após autorização de commit. Auxiliares de importação/geração e candidatos intermediários continuam locais.

## Task 3: Integração da cena salva e aceite — CAF-A01 a CAF-A07

**Files:** modificar `Assets/Scenes/Cafeteria.unity`; criar `Assets/Tests/PlayMode/CafeteriaAmbientSceneTests.cs` + `.meta`; completar evidências e atualizar `docs/specs/sprint-05-cafeteria.md` com resultados e limitações.

**Interfaces:**
- Consome Task 1 e os sprites/parâmetros finais da Task 2.
- Mantém `PlazaNarrativePresentation`, `MemoryGate`, `MemoryPickup`, `ClueInteractable` e `InvestigationNpc` existentes. Usa `WorldDepthOrder` com `feetAnchor` explícito no apoio e targetRenderer na sequência.
- Produz cena que funciona diretamente do arquivo salvo sem nenhum builder/helper.

- [x] **Step 1:** Criar testes PlayMode que carreguem `Assets/Scenes/Cafeteria.unity` e descarreguem sem salvar; restaurar qualquer opção temporária de sessão. Escrever `BeforeAndDiscoveryKeepAmbientLayersHidden` (nenhuma camada visível ou avanço de FrameIndex mesmo após descobrir memória), `ReloadStartsBefore` (After anterior não persiste) e `RecoveryReplacesVisualsWithoutMovingSupports` (frame muda em 0,3 s; posições/rotações/escalas de cafeteira, vitrola, louças e raiz das plantas iguais; estáticos substituídos ocultos somente After). Usar reflexão para identificar o controlador ausente no RED.
- [x] **Step 2:** Acrescentar `LayersUseSupportDepthAndPreserveClues`: zero scripts ausentes, referências obrigatórias completas, 768 células, pares de piso efetivamente pintados válidos, camadas sem colliders e apoios explícitos; UI/pickup/três pistas/Dona Marta/porta preservados. Comparar baseline das pistas e apoios, sem usar coordenadas de destino que possam estar dentro dos móveis.
- [x] **Step 3:** Acrescentar `ExistingInvestigationLoopStillCompletes`: caminhar com `PlayerMovement` e física até Partitura, Fotografia, Vitrola e Dona Marta, interagir com `PlayerInteraction` e fechar diálogos pelo controlador existente. Antes da reconstrução, nenhuma animação; depois, `IsRecovered(music)` verdadeiro, `MemoryGate.IsOpen` verdadeiro e camadas visíveis. Não teletransportar como evidência de percurso. Testar que avanço das camadas não muda sprite/visibilidade das pistas coletadas.
- [x] **Step 4:** Executar `unity test . --mode PlayMode --filter CafeteriaAmbientSceneTests --output .superpowers/cafeteria-after-animation/tests-scene-red.xml`. Confirmar falha por integração ausente. Preservar separadamente falhas de baseline, sem ajustar critérios para acomodá-las.
- [x] **Step 5:** Pela API do Editor, criar raiz ambiental independente da porta. Remover apenas `GramophoneMusicNotes` legado; preservar `MemoryGate.openVisuals`. Criar Notes/MachineSteam/CupSteam com fontes estáticas nulas e Record/Vine com renderizadores originais paralelos no controlador. Usar referências diretas e parâmetros finais do manifesto. Manter pares originais em `PlazaNarrativePresentation`, que troca sprites mas não controla visibilidade dessas fontes. Não executar o builder nem escrever YAML. Salvar a cena e retirar os helpers de `Assets` antes do teste final.
- [x] **Step 6:** Executar EditMode `CafeteriaAmbientPresentationTests|Tower` e PlayMode `CafeteriaAmbientSceneTests|InvestigationFlowTests|TowerVisualRevisionSceneTests` com `unity test . --mode <modo> --filter '<filtro>' --output .superpowers/cafeteria-after-animation/<modo>-green.xml`. Esperado: todos passam; comparar com baseline se houver falha fora da tarefa. Sem repetir o conjunto após aprovação, salvo nova alteração relevante.
- [x] **Step 7:** Registrar avanço real de frames e tempo em Play, capturas equivalentes Before/After e GIFs no tamanho de jogo. Conferir notas pequenas/localizadas, vapor sem cobrir interação, disco em perspectiva, vegetação discreta, oclusão com Elias e ausência de camadas duplicadas ou halos dominantes. Solicitar aceite visual final. Não inferir fluidez a partir de uma captura estática.
- [x] **Step 8:** Completar `validation.json` com hash da cena testada, versão Unity, resultados por teste, estado de cada CAF-A, 768 células/pares, referências, hashes das fontes, apoios/colliders preservados e limitações. Rever o diff/stage: Cafeteria modificada preexistente deve ser preservada e reconhecida no escopo; arquivos de outras tarefas não entram automaticamente. Preparar commit seletivo `feat(cafeteria): integrar vida ambiental no After` quando autorizado. Push/merge exigem autorização própria, não herdada do envio anterior da Torre.

## Self-review e handoff

Cobertura: CAF-A01 → tarefas 1/3; CAF-A02–05 → tarefas 2/3; CAF-A06 → tarefas 1/3; CAF-A07 → todas. As cinco condições de Review Focus têm testes nomeados nas tarefas correspondentes. Assinaturas e arrays paralelos são iguais em todo o plano; nenhuma nova dependência externa de runtime é necessária. Origem/PPU/instâncias são decisões de autoria verificadas antes da integração, com registro obrigatório; não ficam como buscas implícitas em runtime.

Planejamento aprovado pelo usuário; tarefas implementadas e verificadas: 27/27 EditMode e 16/16 PlayMode. Primeiro lote V2 aprovado. Próximo gate: aceite visual final da integração. Nenhum commit/push foi autorizado ou realizado nesta tarefa. Método nativo já escolhido na sessão é a recomendação para esta sequência dependente e para economizar contexto; não iniciar geração nem código antes da revisão. Usar `superpowers:executing-plans` ao executar. O usuário dispensou a revisão independente final; manter testes e aceite direto das evidências visuais.

## Fechamento da execução — 2026-11-17

Os checkboxes registram a implementação/verificação; passos de commit são condicionais e permanecem sem execução por falta de autorização específica. Nove camadas integradas, quatro GIFs reais de Play Mode, 32 amostras em 4,9 s de jogo; 128 transforms/30 colliders existentes preservados. Rulings de produção e limitações em `docs/evidence/cafeteria-after-animation-2026-11-17/README.md`. O usuário dispensou reviewers independentes. Aceite final da cena e commit/push continuam separados.

## Publicação autorizada — 2026-11-17

Após o aceite final, o usuário autorizou o commit da Cafeteria e a abertura do PR junto com a Torre na branch `codex/torre`, contra `development`. As notas anteriores sobre autorização pendente são históricas. ProjectSettings, New Sprite, New Unity Project e materiais de outras tarefas ficam fora. Sem merge automático.
