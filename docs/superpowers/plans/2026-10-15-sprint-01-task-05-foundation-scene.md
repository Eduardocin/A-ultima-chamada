# Tarefa 5 — Cena Foundation e prefabs integrados Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Entregar Foundation editável e jogável diretamente no Editor, com três prefabs, conteúdo de Caio, referências válidas e evidências de recarga, entrada e apresentação (S01-INTG; integração de S01-MOV/CAM/INT/DIA).

**Architecture:** Reutilizar os componentes das tarefas 1–4. Prefabs guardam conteúdo e referências internas; dependências de cena são overrides explícitos das instâncias. Controlador e Canvas pertencem à cena; não adicionar bootstrap, busca global ou gerenciador runtime. Auxiliares de autoria executados pelo Editor criam assets e montagem persistente.

**Tech Stack:** Unity 6000.5.9f1, URP 2D 17.6.0, Input System 1.20.0, uGUI 2.5.0/TMP e Essentials existentes, Unity Test Framework 1.7.0, C#.

**Spec:** [S01-INTG e critérios integrados](../../specs/sprint-01-foundation.md), aprovados em 2026-10-15; [tarefa 5 do plano da sprint](2026-10-15-sprint-01-foundation.md#tarefa-5--cena-e-prefabs-integrados-s01-05--s01-intg). Ler AGENTS.md, README, visão do produto e backlog da sprint antes da execução.

Status: execução autorizada pelo usuário em 2026-10-15, método nativo. Etapas 1/2 implementadas em 6ff1a9e/f258c6f; verificações da etapa 3 executadas (17/17 EditMode + 100/100 PlayMode), revisão independente concluída sem achados. [Evidências e ajustes de execução](../../sprints/sprint-01-task-05-progress.md). Valores de composição abaixo são propostas técnicas para esta demonstração, sem definir arte, balanceamento ou plataforma final do MVP.

## Global Constraints

- “Uma cena `Foundation` em `Assets/Scenes/` reúne player, câmera, chão, obstáculos, NPC, objeto e interface.”
- “Player, NPC e objeto reutilizável são prefabs com referências válidas.”
- “A cena pode ser aberta diretamente para o teste; recarregá-la reinicia o estado transitório.”
- “Placeholders permitem identificar personagens, limites e alvos; instruções visíveis informam WASD/setas, E e Escape no diálogo.”
- “Console sem erros introduzidos pelo fluxo e nenhuma referência ausente nos componentes entregues.”
- “SampleScene e assets de template permanecem preservados até decisão explícita de limpeza.” Preservar também LocalWorkspace, stage e alterações locais do usuário.
- Física 2D, namespace `UltimaChamada`, identificadores em inglês e apresentação em português. Não atualizar Editor/pacotes/render pipeline/configurações globais; não alterar Build Settings para os testes.
- Cenas, prefabs, assets serializados e `.meta` pelo Editor/APIs suportadas, sem YAML manual. Nenhum asset de terceiro modificado; TMP Essentials já existem.
- Sem novos sistemas de gameplay, pistas, memórias, flags, inventário, menu, áudio ou arte final. Não fazer push/merge. A tarefa 6 consolida o aceite da sprint e a revisão da equipe.

## Base verificada e alternativas

- HEAD `92b1b49`; implementação do diálogo em `50fcbc2`. Última evidência registrada: 13/13 EditMode + 93/93 PlayMode. É histórico; executar baseline novamente ao implementar.
- Foundation, prefabs e CaioFoundation.asset não existem. SampleScene e LocalWorkspace existem; esta última é do usuário e não integra esta entrega.
- Router, NPC e view requerem o mesmo DialogueController; suas referências são atribuídas antes de habilitar. ContentRoot é filho separado; controller/router/view ficam ativos mesmo com o painel oculto.
- InputActionImporter instalado cria InputActionReference persistentes como subassets de FoundationControls. Usar esses subassets por action.id/map, excluindo duplicatas ocultas; não salvar referências criadas apenas em memória no prefab.
- API local documentada: `EditorSceneManager.LoadSceneAsyncInPlayMode(string, LoadSceneParameters)` permite teste por caminho sem Build Settings. Shader instalado: `Universal Render Pipeline/2D/Sprite-Unlit-Default`.
- Alternativa recomendada: dependências externas em overrides serializados das instâncias, sem código runtime novo. Embutir toda UI/sessão no prefab Player acopla apresentação ao ator; adicionar binder runtime introduz ordem de inicialização e APIs sem necessidade. As duas alternativas ficam descartadas nesta proposta.

## Review Focus

1. Prefab com referência temporária de Input ou referência de cena perdida ao salvar: reabrir assets e Foundation e validar o grafo persistido (Task 1/2).
2. NPC, view e router apontando para sessões diferentes; root escondendo os próprios componentes: exigir controlador único e painel filho com estado inicial oculto (Task 2).
3. Recarga/reentrada após conversa aberta e objeto alterado: sessão fechada, cor inicial, posição inicial e próxima fala inicial, sem dados mutados (Task 2/3).
4. Reativar reader/router ou fechar diálogo diante de outro alvo: exatamente um destino por E e controles restaurados com W mantido (Task 2).
5. Texto cortado, glyph ausente ou screenshot sem Canvas: verificar as três falas, instruções e prompt nas duas resoluções com captura que inclua overlay; observar câmera em movimento (Task 3).

## Arquivos e responsabilidades

| Ação | Caminho | Responsabilidade |
| --- | --- | --- |
| Criar | `AgentScripts/FoundationAssetSetup.cs` | Autoria de placeholders, conteúdo e três prefabs pelo Editor |
| Criar | `AgentScripts/FoundationSceneSetup.cs` | Autoria da cena, UI e overrides explícitos |
| Criar | `Assets/Art/Placeholders/Square.png`, `FoundationSprite.mat` na mesma pasta | Sprite branco e material próprios, reutilizáveis e sem iluminação necessária |
| Criar | `Assets/ScriptableObjects/Dialogue/CaioFoundation.asset` | Nome e três falas de demonstração |
| Criar | `Assets/Prefabs/Player/Player.prefab` | Entrada, movimento, colisão e interação do player |
| Criar | `Assets/Prefabs/NPC/Caio.prefab` | NPC, conteúdo e collider de interação |
| Criar | `Assets/Prefabs/Interactables/InspectableObject.prefab` | Objeto com resposta visual de cor |
| Criar | `Assets/Scenes/Foundation.unity` | Ambiente, instâncias, câmera, sessão e Canvas |
| Criar | `Assets/Tests/EditMode/FoundationPrefabTests.cs` | Contratos persistidos de conteúdo/prefabs |
| Criar | `Assets/Tests/PlayMode/FoundationSceneTests.cs` | Fluxo real da cena, teclado, bloqueio e recarga |
| Atualizar na execução | README, backlog e planos | Instruções reais de abrir/testar; estado comprovado |
| Criar na execução | `docs/sprints/sprint-01-task-05-progress.md`, `sprint-01-task-05-evidence.json` | Resultados por caso, revisão testada e limitações |
| Criar na execução | `docs/sprints/evidence/task-05/` | Capturas reais da apresentação nas duas resoluções |

Cada asset/pasta nova em Assets inclui `.meta` gerado pelo Unity. Não criar asmdefs, ações, fontes, layers globais ou novos scripts runtime. Se a integração revelar defeito nos componentes existentes, reproduzir com teste RED antes da correção mínima e registrar os arquivos adicionais.

## Contratos de montagem propostos

### Assets e prefabs

- `FoundationAssetSetup.CreateReusableAssets() : string`, auxiliar fora de Assets, executado por run_script. Usa AssetDatabase, TextureImporter, SerializedObject e PrefabUtility. Retorna caminhos criados/preservados; não sobrescreve assets existentes desconhecidos nem troca GUIDs em reexecuções. Conflitos são diagnosticados antes de escrever.
- Square.png: textura branca 32×32 gerada pelo Editor, Sprite Single, 32 pixels/unit, mipmaps=false, filtro Point. Material próprio com shader unlit 2D acima, sem alterar render settings ou materiais do template. Cores são por SpriteRenderer.
- Player: root escala 1, posição local zero no prefab, Rigidbody2D dinâmico/gravidade zero/rotação Z congelada/interpolação/Continuous, BoxCollider2D sólido 0,8×0,8; visual ciano de 0,8×0,8. PlayerInputReader, PlayerMovement (3), FoundationInputRouter, PlayerInteraction (alcance 1,25) e filho InteractionPoint em (0,0,0).
- Referências internas do Player: router→reader/movement/interaction; interaction→InteractionPoint; reader→subassets persistentes Move/Interact/Cancel do map Foundation no asset existente. Preservar inputactions e GUIDs. Slots router.dialogueController e interaction.promptView pertencem à montagem externa.
- Caio: collider sólido 0,8×0,8, visual roxo, NpcInteractable e dialogueData→CaioFoundation.asset. Slot dialogueController externo. Objeto: collider sólido 0,8×0,8, visual laranja, InspectableObject→SpriteRenderer interno, inspectedColor amarelo. Todos em layer Default, máscara da interação somente Default; paredes sem IInteractable são ignoradas. Não depender de triggers nem mudar queriesHitTriggers (ADR-002).
- Identificação visível: labels TMP em português `Você`, `Caio` e `Objeto` como filhos dos respectivos prefabs em (0;0,9;0), sem collider, rect inicial 4×0,7 e fonte 3,5 em world space. Ajustar tamanho visual na Task 3; fonte existente, contraste claro e sorting acima do chão/atores.
- Slots externos são intencionalmente não preenchidos no asset reutilizável, pois não podem referenciar objetos de uma cena. Na Foundation todas essas dependências obrigatórias são overrides não nulos antes de habilitar. Nenhum prefab deve ter Missing Script, referência quebrada ou referência temporária; não adicionar busca/injeção automática para esconder ligação ausente.
- CaioFoundation: Speaker `Caio`; falas exatas do plano da sprint:
  1. `Tenho a sensação de que deveria estar esperando alguém.`
  2. `Esta praça parece guardar uma lembrança.`
  3. `Talvez eu consiga entender isso depois.`

### Cena e UI

- `FoundationSceneSetup.CreateScene() : string` cria cena nova por EditorSceneManager, sem substituir SampleScene/LocalWorkspace. Antes de trocar cena, verificar cena do usuário salva; se houver alterações, preservá-las pelo fluxo do Editor. Não chamar menu de salvar que abra modal inadvertidamente. Se Foundation já existir, inspecionar/preservar edições antes de atualizar.
- Roots: Environment, Player (instância do prefab), Caio (instância), InspectableObject (instância), Main Camera, DialogueSystem (DialogueController) e FoundationUI (Canvas/views). Nenhum script de montagem é necessário ao apertar Play ou abrir a cena diretamente.
- Área de teste delimitada: paredes sólidas de espessura 0,5 nos centros x=±12/y=±8 (dimensão externa 24×16 mais espessura); chão visual 48×32 sem collider. Obstáculo sólido central em (0,-2), tamanho 3×2, com espaço para faces/cantos e retirada. Chão escuro, limites cinza e obstáculo distinguível; sprites usam o material próprio.
- Posições iniciais: Player (-5,0), Caio (-2,1), objeto (2,1), todos z=0. Player começa fora do alcance dos alvos. Câmera em (-5,0,-10), ortográfica size=5,4, offset XY zero, CameraFollow.target→Player. Sem limites de câmera, suavização ou Cinemachine. Sorting: chão -20, sólidos 0, atores 10, labels 20.
- FoundationUI: Screen Space Overlay, CanvasScaler ScaleWithScreenSize, referência 1920×1080 e match=0,5. Apenas texto/painéis, sem botões: não adicionar outro consumidor de Input, EventSystem ou navegação de UI desnecessários.
- Instrução superior persistente: `WASD / Setas: mover | E: interagir`, TMP 30, margens de 24 unidades de Canvas. Prompt separado, TMP 30, ancorado no centro inferior em (0;306), tamanho inicial 600×60 em unidades do Canvas, acima do diálogo. InteractionPromptView na raiz ativa, contentRoot filho inicialmente inativo.
- Painel de diálogo ancorado na base, stretch horizontal, margens laterais 32, inferior 24, altura inicial 260. Fundo escuro opaco/alto contraste; conteúdo com padding 24, nome TMP 32, fala TMP 32 com quebra de linha e área de pelo menos 110 de altura, rodapé TMP 26 `E: continuar | Esc: fechar`. Texto completo, sem typewriter/truncamento e raycastTarget=false. Ajustes de padding/tamanho que preservem o conteúdo são parte da validação visual.
- DialogueView na raiz ativa com controller/speakerLabel/lineLabel/contentRoot explícitos. Painel e prompt são irmãos filhos, não ancestrais de view/router/controlador. Salvá-los ocultos para evitar painel vazio antes dos callbacks.
- Overrides: router.dialogueController, NPC.dialogueController e view.dialogueController→único DialogueSystem; interaction.promptView→view do prompt. Aplicar overrides na cena, nunca Apply de referências de cena aos prefabs. Salvar e reabrir Foundation pelo Editor para conferir persistência.

## Task 1: Assets reutilizáveis e conteúdo persistido

**Consome:** componentes existentes, subassets InputActionReference e TMP. **Produz:** placeholders, CaioFoundation e três prefabs com dependências internas completas e slots de cena documentados.

- [x] Conferir Git/stage e ferramentas; ler TDD/Unity CLI/uGUI. Preservar checkout acordado para Editor aberto, confirmar projeto/versão/cena salva, habilitar auto-tick e executar baseline completa editor/playmode. **Expected:** instância correta e regressão sem falhas; números históricos não substituem resultado atual.
- [x] Escrever FoundationPrefabTests antes da autoria. Carregar assets por AssetDatabase; referências via SerializedObject/PrefabUtility, sem parsing de YAML. Casos:

| Teste | Assertions do contrato |
| --- | --- |
| `PlayerPrefabHasPersistentInputAndInternalReferences` | Prefab contém um reader/router/movement/interaction e collider sólido; router aponta para componentes internos, InteractionPoint é filho; três refs de Input persistentes resolvem ações corretas no asset FoundationControls, sem ref apenas em memória. Slots externos documentados são null no prefab. |
| `NpcAndObjectPrefabsKeepReusableContent` | Caio aponta para conteúdo persistido válido, collider habilitado, slot controller externo; objeto aponta para renderer interno com sprite/material válidos e cor inicial distinta de amarelo. Nenhum Missing Script nos três prefabs. |
| `CaioContentPlaysWithoutMutatingAsset` | Abrir conteúdo real num controlador temporário mostra as três falas na ordem acima, fecha e reabre na primeira; Speaker=Caio e conteúdo original permanece inalterado. EditMode chama só APIs públicas, sem simular callbacks físicos. |

- [x] Executar RED: `unity command run_tests --mode editor --filter FoundationPrefabTests --async_tests true --caller plugin --skill unity-cli --format json`; aguardar test_status completo. **Expected:** assertions de assets/configuração ausentes; zero testes ou erro de compilação não contam como RED.
- [x] Escrever e executar FoundationAssetSetup.CreateReusableAssets pelo Editor; criar pastas/metas, assets e prefabs conforme contrato. Reabrir assets salvos para conferir persistência e ausência de referências temporárias.
- [x] Repetir a fixture. **Expected:** todos os casos aprovados e compilação sem erros. Auditar assets/metas e diff seletivo; não incluir pacotes/configurações locais.
- [x] Commit seletivo dos arquivos desta etapa: `feat: add reusable foundation prefabs`. Registrar comando, resultado e revisão no ledger.

## Task 2: Foundation ligada e fluxo real da cena

**Consome:** Task 1 e APIs existentes. **Produz:** Foundation.unity abrível diretamente, referências compartilhadas e integração automatizada comprovada.

- [x] Criar FoundationSceneTests com teclado virtual no Input System real e preparação/carga/restauração em UnitySetUp/UnityTearDown (ajuste de execução: a ordem UnitySetUp→SetUp NUnit foi comprovada no runner; ver registro). Guardar/restaurar settings e dispositivos. Carregar por `EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Foundation.unity", new LoadSceneParameters(LoadSceneMode.Single))`, sem Build Settings. Validar SceneAsset antes de carregar para RED por assertion, sem exceção do loader.
- [x] Resolver componentes somente nos roots da cena carregada; buscas são infraestrutura de teste, não código de produção. Usar referências reais salvas de Input, não substituir o leitor por outro mock. Após carga/refoco, manter updates manuais de Input; Press/Release síncronos para despacho, frames/física reais para movimento/câmera. Rebuscar componentes após reload; não usar wrappers destruídos. No teardown, desabilitar/descarregar os atores antes de restaurar dispositivos/settings da fixture; criar uma cena runtime vazia de apoio se necessário para não tentar descarregar a última cena. Descarregar somente a Foundation de teste, sem salvar mutações; a saída do Play Mode preserva a cena original do Editor.
- [x] Escrever todos os casos abaixo antes de montar Foundation e executar RED da fixture. **Expected:** cena ausente detectada por assertions. Implementar a montagem somente após ler o resultado.

| Teste | Sequência e assertions |
| --- | --- |
| `SceneHasCompletePersistentWiring` | Um player, câmera ortográfica com target correto, NPC, objeto, controlador e Canvas ativos. Todos os slots externos não nulos e os três consumidores apontam para o mesmo controller; prefabs vinculados e referências internas corretas. UI ligada, painéis ocultos no início, collider/material/sprites válidos; sem Missing Script. |
| `SceneKeyboardOpensAdvancesCancelsAndRestoresMovement` | Posicionar player a 1 unidade de Caio, atualizar física/foco. W move a 3±0,001; E abre primeira fala sem avançar e para imediatamente; E mantido por quatro ticks não repete. Novos E exibem segunda/terceira e encerram; painel/prompt/controle coerentes. Reabrir e Escape fecha; W mantido retoma no próximo tick físico. |
| `SceneObjectAndDialogueUseExclusiveInteraction` | Fora do alcance E é inofensivo. Perto do objeto, um E altera cor; ticks mantidos não alternam de novo. Conversa aberta impede TryInteract; E que fecha, mesmo com objeto elegível mais próximo, não o aciona. Após fechar, um novo E pode alterar o objeto. |
| `SceneObstacleStopsAndAllowsRetreat` | Player à esquerda do obstáculo real em `(-2.6, -2)`, mover para direita até contato por ticks físicos reais; limite direito do collider do player ≤ limite esquerdo do obstáculo +0,05. Recuar desloca o player para fora sem bloqueio permanente. Não invocar física por SendMessage em EditMode. |
| `CameraFollowsScenePlayerAndKeepsDepth` | Mover player, aguardar física e LateUpdate/EndOfFrame; câmera acompanha Transform XY dentro de 0,05 e mantém Z=-10; player está dentro do viewport. Tremor perceptível ainda exige Task 3. |
| `ReloadResetsTransientState` | Alterar cor do objeto e deixar conversa aberta na segunda fala; recarregar por caminho. Sessão fechada, painel oculto, velocidade zero, Player(-5,0), cor inicial e conteúdo asset inalterado. Nova conversa começa na primeira fala, avança uma por E e fecha normalmente. |
| `EnableDisableDoesNotDuplicateInput` | Repetir dois ciclos de reader/router na cena carregada; depois E gera exatamente 1 abertura, 3 eventos de fala ao completar e 1 fechamento. Para contagem de chamadas ao mundo, substituir apenas na instância transitória InspectableObject por InteractionTestTarget existente: exigir Calls=1 e depois 2, sem salvar cena/asset. |

- [x] Executar RED: `unity command run_tests --mode playmode --filter FoundationSceneTests --async_tests true --caller plugin --skill unity-cli --format json`; aguardar resultado por caso antes de criar cena.
- [x] Escrever/executar FoundationSceneSetup.CreateScene pelo Editor e preencher contrato de cena/UI. Instanciar prefabs, atribuir dependências antes de ativar, persistir overrides e salvar. Reabrir cena salva e inspecionar referências, vínculos dos prefabs e painéis inicialmente ocultos.
- [x] Repetir FoundationSceneTests. **Expected:** todos os casos aprovados, zero ignorados/inconclusivos inesperados e nenhum erro de Console introduzido. Corrigir falhas de composição no Editor; defeitos runtime exigem reprodução RED→GREEN e registro do desvio.
- [x] Commit seletivo: `feat: integrate foundation test scene`. Registrar os resultados antes de avançar.

## Task 3: Apresentação, reentrada e entrega verificadas

**Consome:** Foundation salva e fixtures verdes. **Produz:** evidências visuais/integradas da tarefa, documentação de uso e revisão final. Não encerra automaticamente a tarefa 6 nem o aceite da equipe.

- [x] Abrir Foundation diretamente, entrar em Play Mode e verificar identificação de player/NPC/objeto, instruções, chão/limites/obstáculo, alcance/prompt e conversa completa em português. Andar contra faces/cantos e recuar; observar câmera em movimento contínuo, diagonais e soltura. Exercitar conclusão/Escape e retorno dos controles. **Expected:** alvos reconhecíveis, nenhum atravessamento/softlock e acompanhamento sem tremor perceptível.
- [x] Validar Game View em **1920×1080 e 1280×720**. Em cada tamanho, inspecionar as três falas, nome, instruções de E/Escape e prompt, sem clipping/glyph ausente/sobreposição que impeça leitura. Registrar dimensão efetiva, viewport e texto testado. Não tratar contagem de chars ou screenshot redimensionado como aceite visual.
- [x] Salvar capturas `foundation-1920x1080.png` e `foundation-1280x720.png` com a fala mais extensa e instruções visíveis; acrescentar captura extra caso outro estado revele problema. Capturar a Game View real incluindo Canvas overlay (por ScreenCapture em Play Mode ou ferramenta suportada que o inclua). A implementação instalada de screenshot do Pipeline usa Camera.Render em RenderTexture; **não presumir que mostra Screen Space Overlay**. Confirmar dimensões e UI nas imagens e inspecioná-las com view_image.
- [x] Descobrir os comandos suportados antes de definir resolução/captura; não inventar flags. Não recorrer à reflexão privada do Editor nem mudar o Canvas salvo só para a imagem parecer correta. Se não houver controle suportado do tamanho, orientar seleção da resolução na Game View e registrar essa dependência; se uma verificação não puder ser realizada, deixá-la explicitamente pendente.
- [x] Sair/entrar em Play Mode duas vezes e reabrir Foundation do disco: diálogo fechado, objeto na cor inicial, prompt só com alvo e cada novo E inicia/avança uma vez. Registrar que a reentrada real no Editor foi executada; teste de reload não a substitui. Repetir smoke de conversa após a reabertura, preservando outras cenas.
- [x] Executar regressão completa editor e playmode separadamente sobre a composição final. **Expected:** todos aprovados, sem falhas/ignorados/inconclusivos inesperados; arquivar relatório por caso e revisão/hash dos assets testados. Não repetir suíte após mudança apenas documental.
- [x] Consultar compilação/Console, auditar Missing Scripts, referências finais, GUIDs/metas e stage. Preservar alterações globais do usuário; se Editor reserializar arquivo inicialmente limpo, registrar e restaurar apenas bytes prévios comprovados. Erros históricos/externos não são defeitos novos, mas devem ser descritos.
- [x] Fazer a revisão independente final exigida pelo método nativo. Corrigir achados relevantes na rodada definida pela skill com reprodução RED→GREEN/regressão, sem assumir aprovação antes do parecer. Atualizar README com caminho da cena, controles e dependências; backlog e planos somente com evidência. Guardar registros/capturas da tarefa 5, mantendo `sprint-01-evidence.md` e conclusão formal da sprint na tarefa 6.
- [x] Commit seletivo de evidências/documentação e ajustes visuais próprios: `docs: record foundation scene verification` (ou commit de correção apropriado se houver código/assets alterados). Manter branch e arquivos alheios; sem push/merge. Registrar qualquer verificação manual pendente sem declarar S01-INTG integralmente aceito.

## Operação dos testes e limites

Na execução, seguir Unity CLI e TDD; usar CLI fora do sandbox para detectar o Editor conectado. `set_autotick --enable true`; depois de recompile, aguardar recompile_status=completed, failed=false, errors=[] antes de run_tests. Ler test_status=completed e relatório por caso antes da próxima rodada. `mode all` com async_tests não é suportado nesta instalação: usar editor/playmode separadamente.

Antes de alterar a cena ativa ou iniciar Test Runner, garantir que o trabalho do usuário está salvo, sem seletor modal. Não iniciar outra instância Unity sobre o mesmo projeto. Assets salvos passam por APIs Editor; testes alteram somente instâncias transitórias em Play Mode, sem persistir sessão/cor nos assets. Não mudar build settings, modo global de física ou domínio/reload settings para facilitar testes. Build standalone não integra este plano e não será declarado validado.

## Autorrevisão e handoff

- S01-INTG mapeado: conteúdo/prefabs na Task 1, cena/grafo/recarga na Task 2, abertura direta/UI/Console e evidências na Task 3. MOV/CAM/INT/DIA exercitados nos componentes reais e no smoke visual, sem criar sistemas novos.
- Os cinco focos têm testes ou observação/captura explícita. Input persistente, overrides, root filho, controlador único e reentrada são tratados; não há dependência de Build Settings ou arquivo de conexão dentro do commit.
- Task 1 → Task 2 consome os caminhos/slots documentados; Task 2 → Task 3 consome Foundation editável. Os títulos Task N permitem o parser SDD; método nativo segue a decisão anterior da sessão.
- Plano revisado pelo autor quanto a escopo, assinaturas, cobertura e ausência de placeholders. Autorrevisão original foi documental; execução e evidências posteriores constam no registro da tarefa.
- Execução autorizada nesta sessão; alterações de infraestrutura da fixture estão registradas, sem alterar a spec de comportamento.
