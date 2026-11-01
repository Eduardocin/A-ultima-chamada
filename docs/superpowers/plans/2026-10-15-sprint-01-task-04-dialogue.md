# Tarefa 4 — NPC e diálogo linear Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Entregar NPC interativo, conversa linear em português e entrada exclusiva durante diálogo, correspondentes a S01-04 / S01-DIA e ao bloqueio de prompt de S01-INT.

**Architecture:** `DialogueData` contém conteúdo; `DialogueController` mantém uma cópia das falas da sessão e publica estado/fala atual. `NpcInteractable` abre a sessão pelo contrato comum; `DialogueView` apresenta esse estado por eventos e referência explícita. `FoundationInputRouter` decide um único destino para E e coordena bloqueio/restauração de movimento e interação.

**Tech Stack:** Unity 6000.5.9f1; URP 2D 17.6.0; Input System 1.20.0; uGUI 2.5.0 com TextMeshPro e Essentials existentes; Unity Test Framework 1.7.0; C#.

**Spec:** [S01-DIA](../../specs/sprint-01-foundation.md#s01-dia--npc-e-diálogo-básico) e prompt/bloqueio de [S01-INT](../../specs/sprint-01-foundation.md#s01-int--interação), aprovados em 2026-10-15. Origem: tarefa 4 do [plano da sprint](2026-10-15-sprint-01-foundation.md). Ler `AGENTS.md` antes de executar.

Status: execução autorizada pelo usuário em 2026-10-15, método nativo. Etapas 4A/4B/4C implementadas; regressão 13/13 EditMode + 93/93 PlayMode. Revisão independente final concluída sem achados. Implementação em `50fcbc2`. [Registro e limitações](../../sprints/sprint-01-task-04-progress.md). Caminhos relativos à raiz.

## Global Constraints

- “Um NPC placeholder inicia diálogo linear com identificação do personagem e texto legível em português.”
- “E inicia a conversa; o mesmo pressionamento não avança a primeira fala.”
- “Novos pressionamentos de E avançam uma fala por vez; após a última, encerram o diálogo.”
- “Durante a conversa, movimento e novas interações com o mundo ficam bloqueados.”
- “Escape fecha o diálogo; encerramento normal ou por Escape restaura os controles.”
- “Textos ficam em dados de conteúdo separados do controlador. Conteúdo vazio falha de forma controlada, sem prender o jogador ou lançar exceção não tratada.”
- Prompt oculto durante diálogo; reutilizar `PlayerInteraction.SetInteractionEnabled` e `PlayerMovement.SetControlEnabled` existentes.
- Sem escolhas, typewriter, áudio, pistas, memórias, flags, salvamento ou menu de pausa. Preservar Editor, pacotes, render pipeline e configurações globais.
- Namespace raiz `UltimaChamada`, identificadores C# em inglês, conteúdo/apresentação em português; referências explícitas, sem singleton ou busca global.
- Assets e `.meta` pelo Editor/ferramentas suportadas, sem YAML manual. Preservar stage e alterações locais do usuário; sem push/merge nesta tarefa.
- Não criar Foundation, prefabs finais ou `CaioFoundation.asset`: tarefa 5. Conteúdo dos testes é temporário; não alterar assets TMP oficiais.

## Base verificada e dependências

- HEAD `1203263`: tarefas 1–3 implementadas. Última regressão registrada: 3 EditMode + 64 PlayMode. Estes números são histórico, não evidência desta tarefa.
- Leitor já fornece `Move`, `InteractPressed` e `CancelPressed` press-only, incluindo perda de foco. Não alterar `PlayerInputReader` nem o asset de ações.
- Roteador já guarda o leitor usado na assinatura de E e desassina antes do retorno por movimento ausente. Estender esse padrão para Cancel e estado do diálogo.
- Movimento bloqueia imediatamente a velocidade ao receber false; o leitor deve continuar habilitado durante conversa para E/Escape e para reter a intenção de movimento mantida.
- Interação limpa alvo/prompt ao bloquear e preserva bloqueio externo ao reativar o componente. NPC será MonoBehaviour com IInteractable e Collider2D elegível; seguir ADR-002 para triggers.
- TMP Essentials e referências de runtime/PlayMode já existem; não repetir importação ou mudar asmdefs sem erro de dependência demonstrado. Assembly EditMode atual referencia runtime e é suficiente para dados/eventos.
- Sem Dialogue/NPC atualmente em Assets. Preservar alterações locais de Packages, ProjectSettings, `.vscode` e a cena LocalWorkspace, verificando novamente antes da execução.

## Review Focus

1. E que abre ou encerra a conversa não pode cair também no fluxo de mundo; contagem exata de eventos/chamadas em 4C.
2. Conteúdo null, sem falas, só whitespace ou com lacunas: falha controlada ou sequência válida sem mutar asset; testes em 4A/4B.
3. Desabilitação/destruição de controlador ou roteador com conversa aberta: fechar, ocultar UI e liberar controles antes de perder assinaturas; testes em 4C.
4. Habilitar roteador/view quando a sessão já está aberta e repetir ciclos de habilitação: sincronizar estado sem assinaturas duplicadas; testes em 4B/4C.
5. W mantido durante conversa, Escape sem sessão e referências ausentes: restaurar intenção sem interação acidental nem exceção; testes em 4C.

## Arquivos e responsabilidades

| Ação | Caminho | Responsabilidade |
| --- | --- | --- |
| Criar | `Assets/Scripts/Dialogue/DialogueData.cs` | Conteúdo de diálogo em ScriptableObject |
| Criar | `Assets/Scripts/Dialogue/DialogueController.cs` | Sessão, fala atual, avanço e fechamento |
| Criar | `Assets/Scripts/NPC/NpcInteractable.cs` | Abrir sessão via IInteractable |
| Criar | `Assets/Scripts/UI/DialogueView.cs` | Painel uGUI/TMP e assinatura dos eventos de sessão |
| Modificar | `Assets/Scripts/Player/FoundationInputRouter.cs` | E/Escape exclusivos e bloqueio do mundo |
| Criar | `Assets/Tests/EditMode/DialogueControllerTests.cs` | Dados, sequência, eventos e invariância do conteúdo |
| Criar | `Assets/Tests/PlayMode/DialoguePresentationTests.cs` | NPC, UI e sincronização de apresentação |
| Criar | `Assets/Tests/PlayMode/DialogueInputRoutingTests.cs` | Teclado, controles, fechamento e ciclo de vida |
| Atualizar na execução | README, plano da sprint, `docs/sprints/sprint-01.md` | Instruções e estado comprovado |
| Criar na execução | `docs/sprints/sprint-01-task-04-progress.md` e `sprint-01-task-04-evidence.json` na mesma pasta | RED/GREEN, decisões, resultados e limitações |

Novas pastas Dialogue/NPC, scripts e testes incluem `.meta` gerados pelo Unity. Nenhum helper de montagem permanente ou pacote novo é necessário nesta tarefa.

## Contratos aprovados para execução

### 4A — Conteúdo e sessão

- `UltimaChamada.Dialogue.DialogueData : ScriptableObject`: `string Speaker { get; }`, `IReadOnlyList<string> Lines { get; }`, `bool IsValid { get; }`, `void Initialize(string speaker, string[] lines)`. Campos privados serializados `speaker` e `lines`; nome do personagem não pode ser somente whitespace, para cumprir a identificação exigida. IsValid exige nome e ao menos uma fala não vazia. Lines nunca retorna null; Initialize copia o array de entrada. Validar por comportamento do controlador/NPC, não por testes triviais de getter.
- Não remover falas vazias do asset nem usar índice/flag no ScriptableObject. Ao abrir, controlador copia Speaker e somente falas com `!string.IsNullOrWhiteSpace`, mantendo o texto original das falas válidas. Mudança posterior por Initialize ou destruição do asset não altera a conversa já aberta.
- `DialogueController : MonoBehaviour`: `bool IsOpen { get; }`, `bool TryOpen(DialogueData data)`, `void Advance()`, `void Close()`, eventos `Action<bool> OpenChanged` e `Action<string,string> LineChanged` (speaker, texto).
- Acrescentar `string CurrentSpeaker { get; }` e `string CurrentLine { get; }` para a view sincronizar uma sessão já aberta; são vazias quando fechado. Controlador não referencia UI, player ou NPC.
- TryOpen retorna false sem eventos/mudanças se estiver desabilitado/inativo, já aberto ou com dados inválidos. Ao abrir: preparar snapshot, índice zero, fala atual e IsOpen antes de notificar `OpenChanged(true)` e depois `LineChanged` com a primeira fala. Assim, consumidores já leem estado consistente ao receber abertura.
- Advance fechado é inofensivo. Aberto, avança exatamente uma fala e emite LineChanged; ao ultrapassar a última, chama Close, sem reabrir nada. Close limpa snapshot/estado e emite `OpenChanged(false)` uma única vez; não emite fala vazia como nova fala. `OnDisable` fecha; destruir o controlador ativo também deve encerrar pela mesma limpeza idempotente.

### 4B — NPC e apresentação

- `UltimaChamada.NPC.NpcInteractable : MonoBehaviour, IInteractable`: campos privados serializados `DialogueData dialogueData` e `DialogueController dialogueController`. Prompt `Conversar`; CanInteract exige NPC ativo/habilitado, dados válidos e controlador ativo/habilitado com sessão fechada. Interact revalida e chama TryOpen uma vez; dados/controlador ausentes ou destruídos são inofensivos.
- NPC deixa de ser necessário após abertura: conteúdo já está na sessão. Desabilitar/destruir NPC não altera índice nem impede concluir/cancelar a conversa. Não criar monitoramento de NPC na sessão.
- `UltimaChamada.UI.DialogueView : MonoBehaviour`: `void ShowLine(string speaker, string text)`, `void Hide()`. Campos serializados `DialogueController dialogueController`, `GameObject contentRoot`, `TMPro.TMP_Text speakerLabel` e `TMPro.TMP_Text lineLabel`. Root é filho separado; não desativar controlador, roteador ou GameObject da própria view ao esconder painel.
- A view assina OpenChanged/LineChanged em OnEnable, guardando o controlador usado. Depois sincroniza IsOpen/CurrentSpeaker/CurrentLine; não depende de ter recebido o evento original de abertura. OnDisable desassina e esconde painel; reabilitar recupera a fala corrente sem avançar conversa.
- ShowLine apresenta nome/texto completos e ativa root somente com view ativa e referências necessárias válidas; Hide é idempotente e seguro com referências ausentes. Sem leitor de teclado, lógica de avanço ou estado narrativo na view. Desabilitar a view não fecha a sessão; controlador/roteador continuam donos do fechamento e Escape permanece funcional.
- UI temporária dos testes reutiliza font asset TMP existente, contraste alto, root com dimensões não nulas e raycastTarget=false nos textos. Painel e legibilidade finais em 1920×1080/1280×720 continuam na tarefa 5.

### 4C — Entrada e restauração

- Adicionar campo serializado `DialogueController dialogueController` ao roteador e guardar a referência usada na assinatura. Conectar CancelPressed a HandleCancelPressed e OpenChanged à sincronização do bloqueio em OnEnable, além da assinatura existente de E. Sincronizar imediatamente se já houver sessão aberta.
- HandleInteractPressed mantém guarda de roteador ativo/habilitado. Consultar estado no início: se a sessão está aberta, chamar Advance e retornar, inclusive quando esse Advance fecha a sessão; senão chamar TryInteract uma vez. Não assinar o NPC/view diretamente no leitor. Se não há controlador configurado, manter o fluxo de mundo da tarefa 3.
- HandleCancelPressed somente fecha sessão aberta do controlador configurado; fechado/ausente: nenhuma ação de mundo. Não desabilitar o leitor ou suas ações durante conversa.
- Ao abrir: `movement.SetControlEnabled(false)` zera velocidade imediatamente e `interaction.SetInteractionEnabled(false)` limpa alvo/prompt. Update pode continuar encaminhando Move, pois a autorização física está bloqueada no movimento.
- Ao fechar: liberar ambos os bloqueios aplicados pelo roteador e encaminhar a intenção atual do leitor ao movimento, ou zero se leitor ausente. Isso permite retomar W ainda mantido sem nova pressão. Atualização seguinte da interação detecta alvo e restaura prompt quando elegível.
- Guardar um bool privado de bloqueio aplicado pelo diálogo: não habilitar controles arbitrariamente ao sincronizar uma sessão fechada quando esse roteador não os bloqueou. Não criar pilha/gerenciador genérico de bloqueios; não há outros sistemas de controle nesta sprint.
- OnDisable do roteador fecha sua sessão aberta antes de remover as ligações necessárias à restauração; liberar qualquer bloqueio de diálogo ainda aplicado, remover assinaturas do leitor/controlador guardados, zerar intenção e parar o movimento imediatamente conforme comportamento existente. Executar limpeza mesmo com movement=null. Controlador desabilitado/destruído fecha a sessão enquanto o roteador ainda recebe sua notificação; reabilitar começa fechado e sem assinaturas residuais.
- Referências são configuradas antes de habilitar os objetos. View e roteador usam o mesmo controlador na montagem futura; não buscar controlador global nem aceitar troca dinâmica de referências sem ciclo de desabilitar/habilitar.

## Execução 4A — Dados e sequência verificáveis

**Consome:** runtime existente. **Produz:** DialogueData e DialogueController sem dependências de UI/entrada.

- [x] Ler TDD/Unity CLI e conferir Git/stage. Verificar Editor correto, cena atual salva e nenhum seletor modal; usar CLI fora do sandbox e auto-tick, como na tarefa 3. Executar baseline EditMode/PlayMode e registrar resultado antes do comportamento novo.
- [x] Escrever DialogueControllerTests: criar GameObject/controlador e ScriptableObjects temporários, destruí-los em teardown. Em EditMode, testar métodos públicos/eventos; não simular callbacks de MonoBehaviour por SendMessage. Reusar os assemblies existentes.

| Teste | Dados e assertions |
| --- | --- |
| `OpensAdvancesClosesAndReopens` | Caio, `Primeira`/`Segunda`: TryOpen true, IsOpen true, eventos true e `(Caio,Primeira)`; Advance emite `(Caio,Segunda)`; outro fecha com false. Reabrir emite Primeira. Sem evento de fala vazia no fechamento. |
| `EmptyDialogueDoesNotLock` | Casos: data null; array null; array vazio; `null,"", "  "`; speaker somente whitespace com fala válida. TryOpen false, fechado, zero eventos. Abrir conteúdo válido depois funciona. |
| `SkipsBlankLinesWithoutChangingContent` | `"", "Primeira", null, "  ", "Segunda"`: sessão exibe só Primeira/Segunda; Speaker e array do asset permanecem iguais, inclusive lacunas. |
| `OpenSessionRejectsReplacement` | Abrir Caio/Primeira/Segunda; tentar outro conteúdo: false, nenhuma nova abertura/fala. Próximo Advance ainda mostra Segunda. |
| `SessionUsesContentSnapshot` | Abrir com Primeira/Segunda; Initialize no mesmo data com texto diferente: próximo Advance continua Segunda. Alterar array original passado a Initialize também não muda conteúdo armazenado. |
| `CloseIsIdempotentAndClosedAdvanceDoesNothing` | Abrir, fechar duas vezes e avançar fechado: um evento false, nenhuma fala extra. Estado corrente limpo e nova abertura válida funciona. |

- [x] Criar declarações mínimas compiláveis e executar RED por assertions do comportamento ausente. Erro de compilação/infraestrutura e teste com zero casos não contam como RED. Implementar contratos 4A, repetir fixture até GREEN e arquivar resultados por teste.

## Execução 4B — NPC e painel desacoplado

**Consome:** IsValid, TryOpen e estado/eventos de 4A. **Produz:** NPC pelo contrato de interação existente e view TMP sincronizável.

- [x] Escrever DialoguePresentationTests em PlayMode com Canvas/view, controlador e NPC temporários. Criar objetos inativos, atribuir referências pelo padrão SerializedObject dos testes existentes e então ativar. Verificar ocultação inicial antes de disponibilizar alvo/abrir sessão, evitando a corrida SetUp→Update identificada na tarefa 3.

| Teste | Assertions |
| --- | --- |
| `NpcOpensThroughSharedInteraction` | Ponto `(1000,1000)`, NPC com box em `(1001,1000)`, layer 30/alcance 1,25: PlayerInteraction.TryInteract abre Caio/Primeira pelo IInteractable. NPC fica indisponível enquanto aberto e volta após Close; Prompt=Conversar. |
| `InvalidNpcConfigurationIsSafe` | Dados vazios/nome ausente, controlador ausente/desabilitado ou NPC desabilitado: CanInteract false, nenhum erro ou abertura; outro conteúdo válido continua utilizável. |
| `ViewPresentsAndHidesCurrentLine` | Nome Caio e Primeira em labels; Advance mostra Segunda; Close oculta root. Reabrir mostra Primeira. Referências da UI ausentes permitem ShowLine/Hide sem exceção. |
| `ViewEnableSynchronizesOpenSession` | Abrir e avançar enquanto view desabilitada; reabilitar mostra Segunda. Repetir dois ciclos e avançar: estado/eventos do controlador não são duplicados, sem avanço causado pela view. Desabilitar view oculta painel e preserva sessão. |
| `NpcOrDataDestroyedAfterOpenDoesNotBreakSession` | Destruir NPC ou data depois de abrir: próximo Advance mostra Segunda e fechamento continua possível, sem exceção. A sessão não exige referência viva ao NPC/asset. |

- [x] Executar RED, implementar NPC/view e repetir 4A/4B até GREEN. Não criar conteúdo persistente, prefab ou cena; preservar TMP Essentials e máscaras globais. Registrar testes e Console.

## Execução 4C — E/Escape e controles exclusivos

**Consome:** eventos press-only e APIs de movimento/interação existentes, sessão 4A e NPC/view 4B. **Produz:** ciclo completo teclado → conversa → retomada em objetos temporários de teste.

- [x] Criar DialogueInputRoutingTests com InputTestFixture, teclado virtual e asset de controles clonado, seguindo FoundationInputTests. Manter ticks de entrada manuais e restaurar dispositivos/settings no teardown. Usar NPC real, outro alvo com InteractionTestTarget para contar chamadas, prompt e painel reais; configurar referências antes de habilitar.
- [x] Executar entrada determinística em PlayMode: Press/Release e InputSystem.Update manuais; quando verificar física, atualizar intenção no roteador e executar FixedUpdate em PlayMode conforme fixtures existentes. Testes de lifecycle mudam enabled/Destroy e observam callbacks reais do Unity; não chamar OnDisable diretamente nem simular callbacks físicos em EditMode.

| Teste | Sequência e assertions |
| --- | --- |
| `OpeningPressDoesNotAdvanceFirstLine` | E abre Primeira; quatro ticks mantendo E não avançam. Soltar/pressionar mostra Segunda; novo E fecha. Eventos de fala totalizam exatamente dois e abertura exatamente uma. |
| `ClosingPressDoesNotReopenOrInteractWithWorld` | Conteúdo com uma fala; primeiro E abre, segundo fecha e permanece fechado, sem nova abertura nem chamada no objeto próximo. Terceiro E pode reabrir. Impede fallback ao mundo no E que fecha. |
| `DialogueBlocksMovementWorldAndPrompt` | Andar com W antes de abrir: velocidade axial 3. Abrir com E: velocidade zero imediatamente, controles bloqueados, prompt oculto; TryInteract direto retorna false. Aproximar objeto de teste e pressionar E durante diálogo: só avança fala, contador de mundo continua zero. |
| `CompletionAndEscapeRestoreHeldMovement` | Casos conclusão e Escape: W mantido durante conversa; ao fechar, ControlEnabled true, intenção W reaplicada e velocidade 3 no próximo tick físico. Interação/prompt voltam no refresh; não exige liberar/pressionar W. |
| `CancelWithoutDialogueDoesNotInteract` | Escape com sessão fechada/controlador ausente: zero chamadas de mundo e nenhuma abertura. Repetir Close/Cancel após fechamento não duplica evento nem bloqueia controles. |
| `EmptyDialogueNeverAcquiresControlLock` | NPC com conteúdo inválido e tentativa direta de TryOpen inválido: painel fechado, movimento permitido, outro objeto válido ainda interativo. |
| `DisableOrDestroyControllerReleasesControls` | Com conversa aberta, desabilitar componente, desativar GameObject ou destruir controlador: painel oculto, movimento/interação restaurados. Após reabilitação, sessão fechada e nova abertura começa em Primeira. |
| `DisableRouterClosesAndReleasesBeforeUnsubscribing` | Abrir sessão e desabilitar roteador: fecha, esconde UI, libera bloqueio e para intenção/velocidade. Reativar e mover/interagir novamente funciona. Repetir com movement=null para verificar limpeza sem retorno antecipado indevido. |
| `EnableRouterSynchronizesAlreadyOpenDialogue` | Abrir controlador antes de habilitar roteador: ao habilitar, bloqueio e prompt sincronizam imediatamente. Repetir ciclos de roteador/leitor: cada E emite exatamente uma abertura, avanço ou fechamento, medido por contadores (não só estado final ou cor). |
| `MissingReferencesAndFocusLossAreSafe` | interaction/movement/controlador/leitor ausentes, em casos separados: callbacks e limpeza sem exceção. Perda de foco durante conversa ignora E/Escape; após recuperar foco e nova pressão de Escape, fecha e restaura controles. |

- [x] Executar RED antes de modificar o roteador. Implementar somente contratos 4C, sem alterar o leitor, ações ou APIs de movimento/interação. Executar DialogueInputRoutingTests e fixtures 4A/4B até GREEN, conferindo contagens exatas e teardown.
- [x] Executar suíte completa EditMode e PlayMode uma vez sobre a implementação final; exigir zero falhas/ignorados/inconclusivos inesperados. Consultar Console/compilação, registrar avisos alheios separadamente e conferir assets/metas. Repetir somente após mudança/falha que justifique.
- [x] Realizar revisão independente final no fluxo nativo; corrigir achados relevantes com reprodução RED→GREEN e regressão conforme skill. Não marcar S01-DIA integralmente aceito sem roteiro visual integrado da tarefa 5.
- [x] Atualizar README/backlog/plano e salvar evidências por teste, versão do Editor e revisão/working tree em docs/sprints. Conferir stage e diff; commit seletivo `feat: add basic npc dialogue` somente com arquivos da tarefa e `.meta`. Preservar LocalWorkspace e alterações alheias. Sem push/merge.

## Verificações e limites

No Editor, usar Test Runner, EditMode/PlayMode e Run Selected na fixture indicada. Via CLI conectada fora do sandbox, habilitar auto-tick; recompilar e aguardar recompile_status=completed, failed=false e errors=[] antes de testar. Exemplo: `unity command run_tests --mode playmode --filter DialogueInputRoutingTests --async_tests true --caller plugin --skill unity-cli --format json`; aguardar test_status=completed, ler e arquivar relatório antes da próxima fixture. Para DialogueControllerTests usar mode editor; demais fixtures usam playmode. Regressão sem filtro, editor e playmode separadamente; a versão instalada não suporta all com async_tests.

Se abrir seletor de salvar, interromper novas tentativas e preservar a cena do usuário; o teste não conta como executado. Não inventar resultado GREEN se Editor/conexão estiver indisponível. Não alterar critérios para acomodar defeitos. Não atualizar configurações globais como efeito colateral dos testes; se o Editor reserializar arquivo inicialmente limpo, registrar e restaurar somente os bytes anteriores comprovados, preservando qualquer alteração do usuário.

Tarefa 5 consumirá os componentes para criar CaioFoundation.asset com as três falas já propostas, prefabs e cena. Nela serão validados texto sem clipping em 1920×1080/1280×720, referências finais, teclado físico, recarga e fluxo completo. Não declarar build standalone verificado sem executá-lo.

## Autorrevisão

- S01-DIA mapeado: dados/sequência/conteúdo vazio em 4A; NPC/nome/texto e view em 4B; E exclusivo, bloqueio, Escape e restauração em 4C. S01-INT/prompt coberto em 4C.
- View observa a sessão; controlador não conhece UI/player; roteador é o único consumidor de entrada. Getters de fala atual e IsValid foram explicitados para não duplicar estado/validação.
- Cinco focos de revisão têm testes; contagem exata evita a lacuna por alternância de cor encontrada na tarefa 3. Nenhum teste meramente estrutural de pasta, getter ou documento.
- Sem nova dependência, alteração de spec aprovada ou implementação nesta rodada. Documentos de execução só serão atualizados com resultados reais.
