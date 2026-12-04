# Revisão visual da Torre — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Recompor a Torre com os assets atuais, corrigir arquitetura/proporções/atmosfera e integrar animações do PixelLab, incluindo sino pendular para frente/trás.

**Architecture:** Aplicar alterações localizadas à cena existente pelo Editor, com autoria idempotente restrita à Torre. Separar a reprodução de quadros (`TowerSpriteSequence`) da ativação por estado narrativo (`TowerAnimationPresentation`); manter os suportes e o gameplay existentes. Derivar piso, sombras e sequências dos assets atuais, sem alterar fontes ou materiais compartilhados.

**Tech Stack:** Unity 6000.5.9f1; URP 2D 17.6.0; Pipeline 0.8.0-exp.1; Tilemap, física 2D, Input System e Unity Test Framework existentes; PixelLab `animate_image_pixminimax`/`animate_image`; NUnit.

**Spec:** [Desenho aprovado TOW-R01 a TOW-R06](../specs/2026-11-16-tower-visual-revision-design.md), [S06 atualizada](../../specs/sprint-06-tower.md) e [ADR-012](../../decisions/ADR-012-tower-visual-revision.md).

Status: plano e execução nativa aprovados em 2026-11-16; implementação aplicada localmente, com testes dirigidos e gravação temporal registrados. Em 2026-11-17, a revisão estática identificou alterações posteriores na cena salva e um problema no caminho legado de captura. Fechamento e integração pendentes; ver [preparação do commit](../../sprints/sprint-06-commit-preparation.md).

## Global Constraints

- Manter `Assets/Scenes/Tower.unity`, Grid/Tilemap de 32 × 24 células, 768 células e grade física de 1 × 1; cantos cortados ficam dentro dessa base.
- Preservar assets originais/GUIDs, controles, escala do personagem, câmera de exploração, conteúdo narrativo e referências de gameplay existentes.
- Sino com eixo superior fixo e balanço pendular em profundidade; Before estático; After com sequências locais; recipientes, altar e plataforma imóveis.
- Não modificar Editor, pacotes, pipeline, `FoundationSprite.mat`, ProjectSettings ou outras áreas como efeito colateral.
- C# e identificadores em inglês, namespace raiz `UltimaChamada`; textos e evidências em português.
- Cenas, prefabs, importações, meshes e tiles serializados somente pelo Editor/ferramentas suportadas; assets junto com `.meta`.
- Reutilizar o checkout atual adequado e preservar stage e modificações locais; não fazer push, merge ou commit de arquivos anteriores do usuário. Checkpoints deste plano são evidências e revisão do diff; não autorizam versionar a Torre inteira, ainda não rastreada.
- Antes de sair de Play ou salvar, preservar o estado local. Se ajustes não salvos não puderem ser preservados com segurança, esclarecer com o usuário antes de descartá-los.
- Aprovação do desenho/plano não equivale a aceite visual. Nenhum teste ou captura antiga comprova a revisão.

## Review Focus

- Cena suja em Play pausado: preservar edição salva e ajustes runtime antes de parar o jogo; verificação documental na tarefa 1.
- Recarga, reativação e recuperação de outra memória: efeitos After não podem vazar para Before nem reiniciar repetidamente; testes na tarefa 2.
- Piso recortado e cantos: transformação não pode deixar células sem par After ou abrir passagem nas diagonais; testes na tarefa 3.
- Transparência, tamanho de jogo e emenda do sino: ausência de fundo/segundo sino, eixo preso e três ciclos sem salto; inspeção temporal nas tarefas 1 e 5.
- Oclusão e alcance das pistas após mudar móveis: bases, sombras e paredes não podem impedir concluir o fluxo atual; teste de integração e percurso na tarefa 5.

## Arquivos e responsabilidades

| Arquivo | Responsabilidade |
| --- | --- |
| `Assets/Scripts/World/TowerSpriteSequence.cs` — novo | Selecionar quadros de uma sequência local sem mover o Transform |
| `Assets/Scripts/World/TowerAnimationPresentation.cs` — novo | Ativar sequências pelo estado da memória e controlar tempo local After |
| `Assets/Editor/Aurora/TowerAnimationImport.cs` — novo | Importar quadros transparentes com pivô/PPU consistentes |
| `Assets/Editor/Aurora/TowerVisualRevisionSetup.cs` — novo | Aplicar composição visual à cena aberta; preservar gameplay; gerar relatório |
| `Assets/Editor/Aurora/TowerSceneBuilder.cs` — modificar | Integrar autoria nova e impedir reconstrução silenciosa da cena existente |
| `Assets/Scenes/Tower.unity` — modificar no Editor | Composição e referências finais |
| `Assets/Art/Environment/Tower/Animations/{Bell,Resonance,Compass,Flame,Flower}/` — novos derivados | Sequências PixelLab, uma folha `Sequence.png` por família |
| `Assets/Art/Environment/Tower/Derived/{Before,After}/StoneFloor.png` — novos derivados | Cópias da arte de piso para recorte 4 × 4, sem alterar os PNGs fonte |
| `Assets/Tiles/Tower/{Before,After}/ExpandedFloor_00.asset` a `ExpandedFloor_15.asset` — novos | Pares dos 16 recortes do piso ampliado |
| `Assets/Art/Environment/Tower/Derived/Architecture/` — se necessário | Meshes/recortes de encontros arquitetônicos derivados das fontes existentes |
| `Assets/Tests/EditMode/TowerSpriteSequenceTests.cs` — novo | Seleção de quadros e configuração inválida |
| `Assets/Tests/EditMode/TowerAnimationEffectsTests.cs` — revisar | Novo contrato de estado narrativo e suportes imóveis; substituir teste horizontal obsoleto |
| `Assets/Tests/PlayMode/TowerVisualRevisionSceneTests.cs` — novo | Cena real, pares de piso, referências e integração |
| `docs/evidence/tower-visual-revision-2026-11-16/` — novo | Baseline, prompts/parâmetros/jobs, recortes/pivôs, capturas, testes e limitações |

Os scripts procedurais anteriores podem permanecer como fontes históricas, mas nenhuma instância ativa de `TowerBellEffect`/`TowerAfterGlowEffect` deve controlar a cena revisada. Não criar dependência runtime de `AgentScripts`; não editar os auxiliares temporários anteriores como parte desta entrega.

## Comandos de verificação

Executar da raiz do projeto, mirando o Editor existente. Os parâmetros abaixo foram consultados no Pipeline desta sessão; redescobrir se o catálogo mudar. Em todo `unity command`, manter `--caller plugin --skill unity-cli`. Flags após `--` pertencem ao comando do Editor.

```powershell
unity status --format json
unity command run_tests --caller plugin --skill unity-cli --format json -- --mode editor --filter Tower --async_tests true
unity command test_status --caller plugin --skill unity-cli --format json
unity command run_tests --caller plugin --skill unity-cli --format json -- --mode playmode --filter TowerVisualRevisionSceneTests --async_tests true
unity command console --caller plugin --skill unity-cli --format json -- --tail 40 --level error
```

Resultado esperado: testes concluídos, zero falhas no filtro e nenhuma exceção nova da revisão. Salvar resultados e contagens; `run_tests` retornando um job não significa aprovação. Usar o Test Runner já aberto/Editor existente, sem iniciar uma segunda instância batch sobre o projeto aberto. Arquivos de resultados exportados entram em evidências; logs completos permanecem fora do Git.

---

### Task 1: Preservar o baseline e validar o sino no PixelLab — TOW-R04/TOW-R06

**Files:** criar evidências `baseline.md`, `baseline-layout.json`, `generation-manifest.json`, `prompts.md` e `bell-candidate/` em `docs/evidence/tower-visual-revision-2026-11-16/`. Backups de trabalho em `.superpowers/tower-visual-revision/`, fora de Assets e sem versionar. Originais: `Assets/Art/Environment/Tower/After/GreatBellBody.png` e `GreatBellAltarFrame.png`, somente leitura.

**Interfaces:** consome o baseline da cena salva/aberta e a arte atual; produz um candidato transparente do corpo do sino, com metadados de quadros, pivô superior, escala, FPS e uma sequência de pelo menos três ciclos. As tarefas 2/4 consomem esses dados.

- [ ] **Step 1:** Registrar branch, status/stage, versão do Editor, cena/dirty/Play/pause, câmera, IDs narrativos atuais e Console. Exportar posições, escalas, sorting, colliders e ligações dos objetos que serão ajustados. Guardar backup byte a byte da cena salva e de seu `.meta` e hashes das fontes atuais.
- [ ] **Step 2:** Comparar o estado runtime com a cena salva aberta aditivamente para leitura. Registrar overrides manuais relevantes e preservá-los em uma cópia de trabalho pelo Editor antes de parar Play; não persistir estado transitório de investigação como edição de autoria. Se não for possível distinguir alterações do usuário, pedir a decisão específica antes de descartar o estado.
- [ ] **Step 3:** Usar as ferramentas do PixelLab para preparar um derivado do corpo do sino em canvas transparente de até 256 × 256, preservando a proporção, margem para movimento e uma âncora superior identificável. Não redimensionar ou recortar o original destrutivamente.
- [ ] **Step 4:** Gerar inicialmente 16 quadros por `animate_image_pixminimax`, com descrição de balanço para frente/trás, suporte fixo, perspectiva da boca coerente, desaceleração nos extremos e retorno à pose inicial. Manter seed, parâmetros, job ID, fonte e dimensões no manifesto. Usar o mesmo quadro inicial/final quando o mecanismo permitir; não animar o altar inteiro.
- [ ] **Step 5:** Aguardar o job pelo PixelLab, consultar `get_image` e inspecionar todos os quadros, extremos e emenda. Registrar exatamente quais índices entram na reprodução; o resultado inclui o quadro de entrada e não deve introduzir pausa por poses duplicadas. Não concatenar ida/volta com ordem arbitrária para esconder defeitos.
- [ ] **Step 6:** Compor uma prévia com a moldura existente no tamanho de jogo em 1280 × 720 e 1920 × 1080, cobrindo pelo menos três ciclos. Verificar identidade, transparência, bordas, eixo fixo e ausência de sino duplicado. Se a ferramenta não preservar o visual, registrar o resultado e trazer a limitação ao usuário; não substituir o movimento por deslizamento.
- [ ] **Step 7:** Revisar o diff e o manifesto. Encerrar esta tarefa com o candidato considerado utilizável e limitações documentadas, antes de gerar o lote secundário. Nenhum efeito secundário ou código de produto é necessário para provar este candidato.

### Task 2: Reprodução de sequências e ativação narrativa — TOW-R04/TOW-R05/TOW-R06

**Files:** novos `TowerSpriteSequence.cs`, `TowerAnimationPresentation.cs`, `TowerSpriteSequenceTests.cs`; revisar `TowerAnimationEffectsTests.cs`. Usar os assemblies existentes `Assets/Tests/EditMode/UltimaChamada.EditMode.Tests.asmdef` e `Assets/Scripts/UltimaChamada.Runtime.asmdef`, sem novas dependências.

**Interfaces produzidas, namespace `UltimaChamada.World`:**

- `TowerSpriteSequence.Configure(SpriteRenderer target, Sprite[] frames, float framesPerSecond, float phaseSeconds = 0f) : bool`: serializa/configura referências; falso e renderer oculto para target/quadros ausentes, quadros nulos ou FPS não positivo/não finito.
- `TowerSpriteSequence.SetVisible(bool visible) : void` e `EvaluateAt(float elapsedSeconds) : void`: selecionam o quadro pelo tempo; não alteram posição, rotação ou escala. `FrameIndex : int` permite inspeção determinística. Sem relógio independente em Update.
- `TowerAnimationPresentation.Configure(InvestigationState state, MemoryData memory, TowerSpriteSequence[] sequences) : void`, `RefreshPresentation() : void`, `EvaluateAt(float elapsedSeconds) : void`: somente controla as sequências atribuídas e a memória configurada. Update avança um relógio local After em Play; a entrada no After e a reativação começam em tempo zero, respeitando a fase de cada sequência.
- Consome `InvestigationState.IsRecovered(MemoryData)`, evento `MemoryRecovered` e os dados já existentes; não modifica `MemoryData`, pistas ou diálogos.

- [ ] **Step 1:** Escrever testes RED `Configure_InvalidInput_HidesSequence`, `EvaluateAt_SelectsFramesAndWraps`, `SetVisible_DoesNotMoveTarget`. Com quatro sprites distintos a 4 FPS e fase zero, verificar os índices abaixo e Transform invariável; uma sequência de um único quadro permanece estável. Criar/destruir sprites e texturas temporários no teste.

```csharp
sequence.EvaluateAt(0f);    Assert.That(sequence.FrameIndex, Is.EqualTo(0));
sequence.EvaluateAt(.25f);  Assert.That(sequence.FrameIndex, Is.EqualTo(1));
sequence.EvaluateAt(1f);    Assert.That(sequence.FrameIndex, Is.EqualTo(0));
```

- [ ] **Step 2:** Executar filtro EditMode `TowerSpriteSequenceTests` e registrar a falha por tipos/métodos ausentes; implementar `TowerSpriteSequence` e repetir até passar. Selecionar `floor(max(0, elapsed + phase) * fps) % frameCount`; habilitar/desabilitar o renderer, não o GameObject do controlador.
- [ ] **Step 3:** Substituir o teste de oscilação horizontal por testes RED `Before_HidesAllSequences`, `Recovery_StartsAfterWithoutMovingSupports`, `UnrelatedMemory_DoesNotActivateOrRestart`, `DisableEnable_RebindsOnceAndRestarts`, `NewUnrecoveredState_HidesPreviousAfter`. Criar memórias válidas com `ClueData.Initialize` e `MemoryData.Initialize`; recuperar via `DiscoverMemory`, `DiscoverClue` e `TryReconstruct(memory, "helena")`, como nos fixtures existentes. Verificar estrutura/base antes e depois em posição, rotação e escala, não somente Y igual a zero.
- [ ] **Step 4:** Implementar `TowerAnimationPresentation` com inscrição/desinscrição simétrica, referências explícitas, reinicialização local e avaliação determinística. Refresh sem mudança de estado não reinicia o ciclo; OnDisable oculta as sequências; reconfigurar uma sessão remove a inscrição anterior.
- [ ] **Step 5:** Executar o filtro EditMode `Tower` e registrar GREEN. Revisar os testes antigos de pulsação para que comprovem o contrato aprovado, não a implementação procedural substituída. Revisar diff somente dos arquivos desta tarefa.

### Task 3: Arquitetura, proporções e autoria segura — TOW-R01/TOW-R02/TOW-R06

**Files:** criar `TowerVisualRevisionSetup.cs`; modificar `TowerSceneBuilder.cs` e cena pelo Editor; criar piso derivado e `ExpandedFloor_00..15.asset` Before/After conforme mapa de arquivos; iniciar `TowerVisualRevisionSceneTests.cs`.

**Interfaces, namespace `UltimaChamada.Editor`:** `TowerVisualRevisionSetup.ApplyToOpenScene(bool allowExistingRevisionUpdate = false) : string` exige Edit Mode e `Tower.unity` aberta, faz backup e aplica mudanças somente aos objetos visuais nomeados no baseline, retorna relatório JSON de contagens/alterações. `TowerVisualRevisionSetup.ValidateOpenScene() : string` lê referências, grid, pares e componentes sem simular nem salvar estado narrativo. Raiz própria `Tower/Environment/VisualRevision` guarda novos módulos, sombras e luzes; objetos existentes são reposicionados com Undo, preservando referências.

- [ ] **Step 1:** Criar testes de cena RED `Ground_Has768CellsAndEveryTileHasBeforeAfterPair`, `Scene_HasNoMissingReferencesAndPreservesNarrativeBaseline` e `Perimeter_HasClosedSidesAndCornerColliders`. Ler o baseline da tarefa 1: manter os IDs realmente existentes, sem importar os IDs divergentes da prosa antiga da S06. Sob `#if UNITY_EDITOR`, usar `EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Tower.unity", new LoadSceneParameters(LoadSceneMode.Single))` e aguardar inicialização, seguindo `FoundationSceneTests`. A Torre não consta no Build Settings atual; não acrescentá-la como efeito colateral dos testes. Restaurar dispositivos/InputSettings no teardown como nos testes existentes.
- [ ] **Step 2:** Implementar `ApplyToOpenScene` sem usar `NewScene`/`BuildAll` para atualizar a Torre. Validar condições antes de qualquer mutação; usar um grupo Undo e referências por caminhos do baseline. A reaplicação exige o parâmetro explícito, atualiza a raiz existente e não duplica objetos ou cria conteúdo narrativo.
- [ ] **Step 3:** Compor laterais, quatro cantos inclinados e acabamento externo com os módulos atuais. Usar recortes/geometria derivada apenas nos encontros arquitetônicos; móveis, janelas e personagens mantêm suas proporções. Colisores 2D devem seguir cada trecho visível; revisar encontros e entrada sul. Registrar coordenadas finais no relatório da revisão.
- [ ] **Step 4:** Copiar as texturas de piso para `Derived/{Before,After}/StoneFloor.png`, preservar as fontes e importar as cópias em 16 recortes 4 × 4 de tamanho idêntico por par. Para as fontes atuais de 712 × 712, cada recorte tem 178 × 178 e PPU 178. Pintar as 768 células com o padrão 4 × 4; atribuir os 16 pares em `PlazaNarrativePresentation.tiles`. O desenho do piso passa a cobrir quatro células por lado, sem escalar o Grid ou os colliders.
- [ ] **Step 5:** Ajustar plataforma/mobiliário/pontos de apoio tomando o player como referência; manter entrada → plataforma → sino, áreas funcionais e corredores dos dois lados. Ajustar colliders de bases e posições dos filhos de pistas junto dos suportes, preservando alcance e referências. Não mover as pistas para alvos novos nem mudar seus IDs.
- [ ] **Step 6:** Proteger `TowerSceneSetup.BuildAll()` contra sobrescrever uma Torre já existente sem confirmação explícita de reconstrução, e apontar o fluxo normal de ajuste para `ApplyToOpenScene`. Toda reconstrução deliberada deve chamar a mesma autoria visual nova; nenhum caminho pode reintroduzir os efeitos procedurais como resultado final. Não executar reconstrução integral nesta revisão.
- [ ] **Step 7:** Verificar visualmente Before/After, executar os testes dirigidos, percorrer cantos e corredores em Play e testar uma reaplicação em cópia temporária de cena via Editor: mesma contagem de objetos e referências. Salvar apenas a cena de autoria validada; não salvar preview After como progresso de partida.

### Task 4: Importar o sino, efeitos e atmosfera — TOW-R03/TOW-R04/TOW-R05

**Files:** criar `TowerAnimationImport.cs`, folhas `Sequence.png` nas cinco famílias de `Animations/`, respectivas `.meta`; modificar `TowerVisualRevisionSetup.cs` e a cena pelo Editor. Manifesto e metadados ficam em evidências.

**Interfaces, namespace `UltimaChamada.Editor`:** `TowerAnimationImport.ImportSequence(string texturePath, RectInt[] frameRects, Vector2 normalizedPivot, float pixelsPerUnit) : Sprite[]`, ordenado pela lista explícita de quadros. A autoria liga esses arrays a `TowerSpriteSequence.Configure` e todas as sequências ao presenter da tarefa 2.

- [ ] **Step 1:** Importar o candidato da tarefa 1 com alpha, sem mipmaps/compressão destrutiva e pivô superior consistente; usar a escala de mundo registrada na prévia. Manter os mesmos parâmetros de importação entre quadros. Conferir filtering no tamanho de jogo e registrar a escolha, sem mudar o estilo dos assets fonte.
- [ ] **Step 2:** Ligar corpo animado à moldura `GreatBellAltarFrame` no After, mantendo o altar completo atual no Before. Criar uma única instância do corpo e evitar binds estáticos que sobrescrevam seus quadros. Remover instâncias de `TowerBellEffect`/`TowerAfterGlowEffect` da cena revisada via Editor; os novos renderers e o presenter passam a controlar a apresentação.
- [ ] **Step 3:** Gerar no PixelLab, somente após o sino utilizável, ciclos locais de ressonância, pontos luminosos da plataforma, chamas e brilhos da flor. Reutilizar a sequência Flame entre lanternas/velas com fases distintas; usar máscaras/quadros transparentes derivados das áreas atuais, sem redesenhar suportes. Registrar todas as chamadas e resultados, incluindo tentativas rejeitadas.
- [ ] **Step 4:** Importar as quatro famílias secundárias pela mesma API. Instanciar sobreposições somente nos pontos aprovados; manter plataforma, lanternas, cúpula e mesas imóveis. Remover camadas antigas que dupliquem o novo efeito, preservando as texturas fonte.
- [ ] **Step 5:** Acrescentar sombras estáticas de contato usando o sprite radial existente com tint/escala apropriados, sob os apoios. Criar luzes locais estáticas compatíveis com o material atual: Before frio/discreto, After quente nas janelas/altar/lanternas, magia violeta/dourada nas áreas definidas. Usar referências explícitas de apresentação para os pares, sem modificar material compartilhado ou settings globais.
- [ ] **Step 6:** Comparar todas as camadas antes/depois e durante exploração; corrigir sorting pelos apoios, inclusive sob o player e atrás das paredes. Validar ausência de retângulos opacos, duplicação de chamas/vidro/flor, halos que lavem os detalhes e mudanças de tamanho entre quadros. Executar o filtro EditMode `Tower` após ligar as referências.

### Task 5: Integração real, evidências e entrega — TOW-R01 a TOW-R06

**Files:** completar `TowerVisualRevisionSceneTests.cs`; relatórios, capturas e sequência temporal em `docs/evidence/tower-visual-revision-2026-11-16/`; atualizar o estado documental da S06 e deste plano conforme o que foi executado.

**Interfaces:** consome a cena atualizada e o relatório `ValidateOpenScene()`, sem criar API de gameplay. Resultados de testes e capturas ficam separados da aprovação humana.

- [ ] **Step 1:** Completar testes PlayMode `Recovery_ActivatesSequencesAndPreservesSupports`, `Reload_StartsBeforeWithHiddenAfterEffects`, `BothCompassSides_AllowPlayerPassage`, `MovedClues_RemainReachableAndExistingFlowCompletes`. Usar física/movimento reais e os componentes de interação existentes; obter posições e colliders pela cena, não teletransportar através de paredes como prova de percurso. Checar aproximação de todos os alvos antes de exercer a reconstrução atual.
- [ ] **Step 2:** Executar EditMode `Tower`, PlayMode `TowerVisualRevisionSceneTests` e a regressão existente `InvestigationFlowTests` em PlayMode. Falhas anteriores devem ser distinguidas por baseline, sem ajustar critérios para passar. Corrigir regressões desta revisão e repetir apenas os checks afetados.
- [ ] **Step 3:** No Editor existente, confirmar avanço real de `Time.frameCount` antes de avaliar as animações. Se necessário, usar `set_autotick` de sessão e `Application.runInBackground` temporário, restaurando os valores anteriores ao terminar, sem persistir mudanças de ProjectSettings. Play não pode estar pausado durante a prova temporal.
- [ ] **Step 4:** Capturar visão geral e exploração Before/After em 1920 × 1080 e 1280 × 720, com câmeras equivalentes entre estados. Para overview, usar câmera temporária de revisão e removê-la; manter câmera de gameplay seguindo o player. Capturar a aba Game com `source=screen` quando a UI fizer parte da comparação. Conferir o caminho retornado pelo Pipeline: nesta versão a captura anterior recebeu prefixo `Assets/`; mover somente o arquivo gerado para evidências e não deixar cópias acidentais em Assets.
- [ ] **Step 5:** Gravar pelo menos três ciclos contínuos do sino em Play, com timestamps/frameCount e captura dos extremos/emenda; produzir GIF/vídeo a partir dessa sequência real. Comparar suporte e eixo em todos os quadros e observar efeitos secundários isolados e juntos. A prévia gerada na tarefa 1 não substitui esta integração real.
- [ ] **Step 6:** Percorrer manualmente entrada, laterais/cantos, dois corredores da plataforma, mesa de cartografia, outros alvos e Helena. Completar o fluxo existente e conferir saída/MemoryGate. Verificar oclusão por paredes e parapeitos e Console. Se houver bloqueio narrativo preexistente que impeça concluir o fluxo sem mudar gameplay, registrar exatamente essa limitação e solicitar decisão separada, sem declarar TOW-R06 atendido.
- [ ] **Step 7:** Escrever `validation.json` com versão, baseline/revisão, 768 células, pares válidos, referências/scripts ausentes, fontes preservadas, resultados/contagens por teste e estado de cada TOW-R. Escrever `README.md` das evidências com capturas, animação e verificações pendentes. Comparar hashes das fontes e diff/stage com a tarefa 1; arquivos externos ao escopo permanecem preservados.
- [ ] **Step 8:** Fazer a revisão final exigida pelo método de execução escolhido, apresentar imagens/animação ao usuário e distinguir critérios verificados de aceite visual ainda pendente. Não marcar backlog/sprint concluídos sem as evidências e o versionamento pela equipe. Não commitar a Torre inteira porque vários arquivos anteriores ainda são untracked; qualquer commit posterior deve ser seletivo, com escopo acordado.

## Dependências e cobertura

| Requisito | Tarefas | Prova principal |
| --- | --- | --- |
| TOW-R01 | 3, 5 | Perímetro em Before/After + física nos cantos/laterais |
| TOW-R02 | 3, 5 | Piso 4 × 4 em 768 células + percurso e alcance |
| TOW-R03 | 4, 5 | Apoios/oclusão e comparações de iluminação |
| TOW-R04 | 1, 2, 4, 5 | Candidato PixelLab + três ciclos reais e suporte fixo |
| TOW-R05 | 2, 4, 5 | Estados, fases, recipientes imóveis e revisão visual |
| TOW-R06 | Todas | Baseline preservado, cena real, regressão e evidências |

Ordem: 1 → 2 → 3 → 4 → 5. O sino é a primeira validação visual porque a resolução do serviço é o maior risco. O lote secundário depende dele e a integração depende da composição final; não há vantagem em delegar essas etapas simultaneamente.

## Auto-revisão do plano

Cobertura TOW-R01 a TOW-R06 mapeada acima; os cinco riscos de Review Focus têm verificação atribuída. APIs de reprodução/importação/autoria têm nomes e tipos únicos. Não há pacotes, alterações globais ou mudanças narrativas planejadas. Coordenadas finais e acabamento permanecem escolhas de execução limitadas pelo desenho aprovado. Nenhum comando de teste foi executado como parte da escrita deste plano.

## Revisão e escolha de execução

Escolha aprovada pelo usuário: execução **nativa**, pelo próprio agente, com uma revisão independente final. A revisão foi concluída por leitura estática em 2026-11-17 e encontrou os bloqueadores registrados na preparação do commit; eles não foram corrigidos nesta etapa de organização. Checkboxes acima permanecem como roteiro, não como comprovação de conclusão integral.

## Fix e limpeza autorizados em 2026-11-17

O usuário autorizou corrigir os bloqueadores e retirar arquivos que não pertencem ao jogo, incluindo builders de mapa. A cena salva passa a ser a fonte da montagem; as ferramentas temporárias não fazem parte da entrega. Isso substitui a proposta de corrigir o caminho antigo de captura/reconstrução do builder.

1. Reproduzir a ausência do pickup/UI com teste PlayMode; reforçar a cobertura dos vínculos e dos tiles efetivamente pintados (TOW-R02/R06).
2. Restaurar somente `ClueParchment` e `NarrativeUI` de um snapshot salvo pelo Unity, remapear referências para a cena atual e limpar vínculos/efeitos sem suporte. Usar a API do Editor em batch, sem interface e sem reconstruir o layout. Preservar as demais remoções e os transforms existentes.
3. Remover componentes legados desativados e arquivar fora de `Assets` os três builders/importadores, a cópia em `AgentScripts`, os dois efeitos substituídos e seus testes antigos. Manter arquivos `.meta` com as cópias locais; não incluir o arquivo de reparo na entrega.
4. Validar a cena salva em PlayMode, os componentes em EditMode, GUIDs/metadados e preservação dos arquivos externos ao escopo. Registrar os resultados e distinguir verificação funcional de aceite visual final.
