# Tarefa 3 — Interação comum e prompt Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Implementar seleção de alvo próximo, interação única por pressionamento de E, objeto demonstrativo e prompt, correspondentes a S01-03 / S01-INT.

**Architecture:** `PlayerInteraction` consulta colliders 2D, resolve um componente `IInteractable`, seleciona por distância e despacha uma chamada. `FoundationInputRouter` conecta o evento press-only existente ao despachante; `InteractionPromptView` apresenta o estado por referência explícita. O bloqueio da interação já terá API para o diálogo, cuja implementação permanece na tarefa 4.

**Tech Stack:** Unity 6000.5.9f1; URP 2D 17.6.0; Input System 1.20.0; uGUI 2.5.0 com TextMeshPro já incluído; Unity Test Framework 1.7.0; C#.

**Spec:** [S01-INT](../../specs/sprint-01-foundation.md#s01-int--interação), aprovada em 2026-10-15. Origem: tarefa 3 do [plano da sprint](2026-10-15-sprint-01-foundation.md). Ler `AGENTS.md` na raiz antes da execução.

Status: execução nativa autorizada pelo usuário em 2026-10-15; componentes implementados e testados. Evidências em `docs/sprints/sprint-01-task-03-progress.md`. Política de triggers aprovada durante a execução em ADR-002; métodos de identidade adaptados à API GetEntityId do Editor. Integração com diálogo e Foundation permanece nas tarefas 4/5. Caminhos são relativos à raiz do repositório.

## Global Constraints

- “E aciona um alvo disponível dentro do alcance configurado.”
- “Um contrato `IInteractable` permite usar o mesmo fluxo para o NPC e um objeto de teste.”
- “Havendo vários alvos, selecionar o mais próximo do ponto de interação; empates devem manter uma escolha estável enquanto os candidatos não mudarem.”
- “Cada pressionamento gera no máximo uma interação. Fora do alcance, E não produz efeito nem erro.”
- “Um prompt mostra a tecla de interação quando há alvo válido; desaparece ao sair do alcance e durante diálogos.”
- Objeto demonstrativo com resposta observável simples; sem cadastrar pistas, memórias, inventário ou progresso narrativo.
- Manter Editor, pacotes e configurações globais. Usar `Collider2D`/`Physics2D`, namespace raiz `UltimaChamada` e texto em português.
- Referências explícitas; sem singleton, GameManager global, busca global de alvos ou polling da tecla E em outro componente.
- Cenas, prefabs, assets e `.meta` pelo Editor/ferramentas suportadas; não inventar YAML. Preservar SampleScene e arquivos alheios, inclusive o stage.
- Não implementar NPC/diálogo (tarefa 4) nem montar Foundation/prefabs finais (tarefa 5). O bloqueio durante conversa será validado em integração na tarefa 4.

## Base verificada e dependências

- HEAD `54033bb`: player e câmera implementados. Última regressão registrada: 3 EditMode + 35 PlayMode, sem falhas; não é resultado desta tarefa.
- `PlayerInputReader.InteractPressed` já emite press-only e ignora perda de foco. Não modificar esse componente nem `FoundationControls.inputactions`.
- `FoundationInputRouter` encaminha movimento, mas `HandleInteractPressed()` está vazio e ainda não há assinatura do evento de interação. Seu `OnDisable` tem retorno antecipado quando `movement` é null; a remoção das assinaturas novas precisa ocorrer antes desse retorno.
- Não existem componentes de Interaction/UI ou recursos TMP em Assets. `Unity.TextMeshPro` já está no pacote uGUI; adicionar referências de assembly não exige instalar pacote.
- Alterações locais observadas em `.vscode`, Packages e ProjectSettings ficam preservadas fora da entrega. Conferir novamente ao executar.
- Controle do Editor: a CLI funcionou fora do sandbox na tarefa 2. Usar chamadas escaladas da CLI desde a primeira descoberta para evitar a falha de descoberta de PID observada naquela execução. Não fabricar o arquivo de conexão nem abrir outro Editor sobre o projeto.

## Review Focus

1. Colliders filhos ou múltiplos colliders do mesmo alvo: deduplicar pelo componente interativo e usar a menor distância; coberto em 3A.
2. Empate e candidatos muito próximos: estabilidade no empate sem escolher alvo mais distante por uma tolerância artificial; coberto em 3A.
3. Alvo destruído, desabilitado ou indisponível entre seleção e E: revalidar e ocultar prompt sem chamada inválida; coberto em 3A/3B.
4. Muitos colliders, triggers e layer mask: nenhuma truncagem silenciosa e nenhuma mudança em configuração global de física; coberto em 3A.
5. Roteador desativado/reativado ou sem movimento: uma chamada por evento, sem assinatura residual; bloqueio de interação deve ocultar prompt e impedir chamadas; coberto em 3B/3C.

## Arquivos e responsabilidades

| Ação | Arquivo/pasta | Responsabilidade |
| --- | --- | --- |
| Criar | `Assets/Scripts/Interaction/IInteractable.cs` | Contrato comum |
| Criar | `Assets/Scripts/Interaction/PlayerInteraction.cs` | Detecção, seleção, disponibilidade e despacho |
| Criar | `Assets/Scripts/Interaction/InspectableObject.cs` | Alternar cor do SpriteRenderer configurado |
| Criar | `Assets/Scripts/UI/InteractionPromptView.cs` | Mostrar/ocultar prompt uGUI/TMP |
| Modificar | `Assets/Scripts/Player/FoundationInputRouter.cs` | Assinar/desassinar evento E e chamar interação |
| Modificar | `Assets/Scripts/UltimaChamada.Runtime.asmdef` | Adicionar referência `Unity.TextMeshPro`, preservando referências existentes |
| Modificar | `Assets/Tests/PlayMode/UltimaChamada.PlayMode.Tests.asmdef` | Adicionar `Unity.ugui` e `Unity.TextMeshPro` para os testes reais de UI |
| Criar | `Assets/Tests/PlayMode/PlayerInteractionTests.cs` | Seleção e validade com física real |
| Criar | `Assets/Tests/PlayMode/InteractionTestTarget.cs` | Componente de teste com disponibilidade, prompt e contador de chamadas |
| Criar | `Assets/Tests/PlayMode/InteractionPresentationTests.cs` | Prompt e resposta do objeto real |
| Modificar | `Assets/Tests/PlayMode/FoundationInputTests.cs` | Integração teclado → roteador → objeto |
| Criar | `AgentScripts/InteractionUiSetup.cs` | Preparar TMP Essentials pelo Editor, somente se ausentes |
| Importar se ausentes | `Assets/TextMesh Pro/` e `.meta` gerados | Recursos essenciais oficiais do TMP, sem Examples & Extras |
| Atualizar na execução | README, plano da sprint e `docs/sprints/sprint-01.md` | Instruções e estado comprovado |
| Criar na execução | `docs/sprints/sprint-01-task-03-progress.md` e `sprint-01-task-03-evidence.json` na mesma pasta | RED/GREEN, decisões, resultados e limitações |

Todos os arquivos/pastas novos em Assets incluem `.meta` gerados pelo Unity. Não colocar `AgentScripts/InteractionUiSetup.cs` em Assets; seguir o padrão do auxiliar FoundationSetup existente.

## Contratos propostos

### 3A — Interação

- `UltimaChamada.Interaction.IInteractable`: `bool CanInteract { get; }`, `string Prompt { get; }`, `void Interact()`.
- Implementações desta sprint são componentes MonoBehaviour. Resolver o componente interativo mais próximo na hierarquia, começando no GameObject do collider e subindo pelos pais. Montagem válida usa um único componente interativo por GameObject. Deduplicar por esse componente, sem confundir a identidade Unity com null de interface após destruição.
- `PlayerInteraction : MonoBehaviour`, montado na raiz do player: `IInteractable CurrentTarget { get; }`, `void RefreshTarget()`, `bool TryInteract()`, `void SetInteractionEnabled(bool enabled)`, evento `Action<IInteractable> TargetChanged`. Campos serializados: `Transform interactionPoint`, `float range = 1.25f` com mínimo zero, `LayerMask interactionLayers = ~0`; em 3B acrescentar `InteractionPromptView promptView`. Bloqueio runtime começa liberado e não altera o bool `enabled` do componente.
- `RefreshTarget()` consulta `Physics2D.OverlapCircle(Vector2, float, ContactFilter2D, List<Collider2D>)` com lista reutilizável, máscara explícita e `useTriggers=true`. Sem filtro de Z. Decisão aprovada durante a execução: triggers seguem `Physics2D.queriesHitTriggers`; não alterar essa configuração. Ver ADR-002. Filtrar collider desabilitado/objeto inativo, componente destruído/inativo/desabilitado, `CanInteract=false` e colliders da própria hierarquia do player.
- Distância é do ponto a `Collider2D.ClosestPoint`, inclusive o limite. Para múltiplos colliders do mesmo componente, conservar a menor distância ao quadrado. Escolher a menor distância; em igualdade exata manter o alvo atual válido, depois usar o menor `GetEntityId()` do componente. Não acrescentar margem de empate que transforme distância desigual em empate.
- `Update()` chama `RefreshTarget()` para atualizar detecção/prompt. `TryInteract()` também atualiza a seleção imediatamente antes de chamar o alvo atual uma única vez; retorna true se despachou a chamada e false se não houver alvo válido. Um alvo novo válido pode ser selecionado nessa atualização, inclusive se o anterior desapareceu; nunca chamar uma referência inválida.
- Ponto ausente, componente desabilitado ou bloqueio por `SetInteractionEnabled(false)` produzem alvo null e false no despacho. Bloquear limpa alvo e prompt imediatamente. `OnDisable` faz a mesma limpeza; reativação preserva bloqueio externo ainda vigente. Desbloquear/reativar refaz seleção no próximo refresh. `TargetChanged` só dispara quando a identidade muda; limpar alvo emite null uma única vez.

### 3B — Apresentação e objeto

- `UltimaChamada.UI.InteractionPromptView : MonoBehaviour`: `void Show(string text)`, `void Hide()`. Campos serializados `GameObject contentRoot` e `TMPro.TMP_Text label`; contentRoot é um filho separado, nunca o GameObject do PlayerInteraction ou do controlador da view. `Show("Examinar objeto")` apresenta exatamente `E — Examinar objeto`; `Hide()` desativa contentRoot. `Awake` e `OnDisable` ocultam; referências ausentes não lançam exceção.
- PlayerInteraction mantém ligação explícita à view e atualiza sua apresentação ao terminar RefreshTarget e ao limpar/bloquear. Sem alvo: Hide; com alvo: Show(CurrentTarget.Prompt). View ausente não impede interação; mudança de Prompt no mesmo alvo deve aparecer no refresh mesmo sem TargetChanged.
- `UltimaChamada.Interaction.InspectableObject : MonoBehaviour, IInteractable`: referência serializada `SpriteRenderer spriteRenderer` e `Color inspectedColor = Color.yellow`. Capturar cor inicial em Awake; cada Interact alterna entre cor inspecionada e cor inicial, sem alterar material compartilhado. `Prompt` é `Examinar objeto`; disponível quando ativo/habilitado e com renderer configurado. Chamada indisponível é inofensiva; reativação não reinicia o estado transitório. Recarga da cena reinstanciará o estado na tarefa 5.
- `InteractionUiSetup` expõe `public static void EnsureTmpResources()`. Se `Assets/TextMesh Pro/Resources/TMP Settings.asset` estiver ausente, executar `TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false)` no Editor. Aguardar conclusão da importação e conferir settings/font antes dos testes de UI. Não abrir menu de importação interativo, não chamar AssetDatabase.ImportPackage diretamente, não importar exemplos nem modificar recursos de terceiros. Nos testes, atribuir `TMPro.TMP_Settings.defaultFontAsset` ao label e exigir referência não nula antes das assertions de apresentação.

### 3C — Entrada e consumidores futuros

- Adicionar campo serializado `PlayerInteraction interaction` ao roteador. `OnEnable` assina `PlayerInputReader.InteractPressed`; remover assinatura simetricamente no OnDisable antes de qualquer retorno antecipado. Guardar a referência usada na assinatura para removê-la do mesmo leitor.
- `HandleInteractPressed()` só chama `interaction.TryInteract()` quando o roteador estiver ativo/habilitado e tiver referência válida. Nenhum laço, leitura direta de teclado ou segundo destino. Preservar Update e comportamento de parada do movimento. `HandleCancelPressed()` continua sem ação nesta tarefa.
- Referências são atribuídas antes de habilitar o objeto, como nos testes de entrada existentes. A tarefa 4 substituirá o despacho por escolha exclusiva entre mundo e diálogo e usará `SetInteractionEnabled(false/true)`; não referenciar tipos de diálogo inexistentes agora.

## Execução 3A — Seleção e despacho verificáveis

**Consome:** colliders 2D e ponto explícito. **Produz:** IInteractable e PlayerInteraction com contratos acima, sem ligação de UI ainda.

- [x] Ler skills TDD, Unity CLI e física 2D aplicáveis. Conferir Git/stage, baseline no Editor conectado e versões. Registrar falhas preexistentes antes de atribuí-las à tarefa. Usar assemblies existentes.
- [x] Criar fixture isolada: objetos temporários em região de teste sem sobreposição com a cena aberta, layer dedicada localmente via máscara sem renomear layers globais; destruir objetos no teardown. As coordenadas da tabela são relativas à origem dessa região, com escala 1. Após mover objetos por Transform, usar `Physics2D.SyncTransforms()` nos testes antes da consulta, sem modificar autoSyncTransforms. `InteractionTestTarget` permite configurar disponibilidade/prompt e contar chamadas, sem substituir a física por mocks.
- [x] Escrever testes com ponto `(0,0)` e alcance `1.25`. Assertions e dados literais:

| Teste | Preparação e resultado exigido |
| --- | --- |
| `SelectsClosestInRange` | Boxes tamanho 1, centros `(1,0)` e `(1.5,0)`: selecionar primeiro e chamar só ele uma vez. Mover o ponto para `(3,0)` e o primeiro collider para `(10,0)`: seleção muda para o segundo. |
| `IncludesRangeBoundary` | Box tamanho 1, centro `(1.75,0)`: selecionar/interagir. Mover centro a `(1.76,0)`: alvo null e TryInteract false. |
| `UsesColliderDistanceInsteadOfPivot` | Alvo A centro `(2,0)`, box largura 3; B centro `(1,0)`, box largura 0.2: escolher A (borda a 0.5 contra 0.9). |
| `NoTargetDoesNothing` | Zero candidatos: false, alvo null, zero chamadas; collider sem IInteractable também não é alvo. |
| `EqualDistanceKeepsCurrentTarget` | A e B boxes iguais em `(-1,0)` e `(1,0)`: escolha inicial pelo menor EntityId. Selecionar B sozinho, reintroduzir A no empate: conservar B em dez refreshes. Sem B válido, escolher A. |
| `CloserTargetOverridesPreviousSelection` | Após selecionar A, introduzir B com borda 0.49 em vez de 0.5: escolher B, mesmo com A ainda válido. |
| `MultipleCollidersInteractOnce` | Dois colliders filhos sob A, um mais próximo que B: CurrentTarget=A e somente uma chamada de A por TryInteract. Desabilitar collider próximo e mover o outro para fora: escolher B. |
| `DestroyedOrDisabledTargetIsIgnored` | Casos separados: Destroy do componente; component.enabled=false; GameObject inativo; collider.enabled=false; CanInteract=false. Após seleção, invalidar único alvo e acionar: false, zero chamadas novas, alvo null e nenhuma exceção. Reativação, quando aplicável, permite nova seleção. |
| `LayerAndTriggerFiltering` | Layer fora da máscara é ignorada; trigger e collider sólido na máscara são elegíveis. Repetir com queriesHitTriggers=false: trigger ignorado, collider sólido ainda elegível. Restaurar estado no teardown; implementação não altera configuração global (ADR-002). |
| `DenseCandidatesAreNotTruncated` | Criar 80 alvos na área de consulta, todos com collider ativo. Para cada alvo, marcar somente seu CanInteract como true e exigir que seja selecionado/chamado; os outros 79 continuam ocupando resultados físicos. Cada um deve receber exatamente uma chamada ao fim dos 80 casos. |
| `MissingPointAndOwnCollidersAreIgnored` | Ponto null: false sem exceção. Após configurar ponto, collider interativo na hierarquia do próprio player não é candidato; alvo externo continua selecionável. |
| `TargetChangedReportsIdentityTransitionsOnce` | Refresh repetido com A não duplica evento; transição A→B→null gera um evento por mudança. Destruir B depois de selecioná-lo também deve emitir null uma única vez. A indisponível não é emitido como alvo válido. |

- [x] Criar declarações mínimas compiláveis necessárias, executar a fixture e observar RED por assertions do comportamento ausente. Falhas de infraestrutura/compilação não contam como RED; testes defensivos podem já passar.
- [x] Implementar contratos de 3A; executar a fixture até GREEN e registrar resultado real por teste. Não adicionar UI, roteamento ou diálogo antes dessa entrega verificável.

## Execução 3B — Prompt e resposta observável

**Consome:** CurrentTarget, RefreshTarget e IInteractable de 3A. **Produz:** prompt ligado explicitamente e objeto real reutilizável em runtime; prefab/cena final na tarefa 5.

- [x] Preparar TMP Essentials pelo auxiliar e referências dos asmdefs, conforme contratos. Registrar assets efetivamente importados e `.meta`; não contar importação bem-sucedida como teste de comportamento.
- [x] Escrever `InteractionPresentationTests`, com Canvas Screen Space Overlay, view/contentRoot/label TMP e SpriteRenderer temporários. Testes reais de apresentação e bloqueio:

| Teste | Assertions |
| --- | --- |
| `PromptTracksAvailability` | Root começa inativo; alvo válido exibe `E — Examinar objeto`; sair de alcance, destruir/desabilitar alvo ou bloquear interação oculta root. Reaproximar/desbloquear e atualizar exibe novamente. |
| `PromptUpdatesForSameTarget` | Alterar Prompt do componente selecionado para `Conversar` sem mudar identidade; após refresh label contém `E — Conversar`, sem novo TargetChanged. Isso não implementa NPC. |
| `BlockedOrDisabledInteractionCannotDispatch` | Selecionar alvo, bloquear: null, false, prompt oculto e zero chamadas. Desabilitar/reativar o componente com bloqueio vigente não o libera. Desbloquear restaura seleção; repetir bloqueio não duplica evento de limpeza. |
| `MissingPresentationReferencesAreSafe` | View sem root/label: Show/Hide seguros; PlayerInteraction sem view ainda chama alvo válido. |
| `InspectableObjectAlternatesColor` | Renderer branco: primeiro Interact amarelo, segundo branco; outro SpriteRenderer com material compartilhado permanece branco. Renderer ausente ou objeto desabilitado: indisponível e chamada sem exceção. |

- [x] Executar RED antes da apresentação/objeto; implementar os contratos de 3B e ligação no PlayerInteraction. Reexecutar fixtures de 3A e 3B até GREEN; verificar Console. Não concluir legibilidade/enquadramento de Foundation com esses testes temporários.

## Execução 3C — E press-only, regressão e entrega

**Consome:** InteractPressed existente e TryInteract da tarefa 3A. **Produz:** fluxo teclado → roteador → IInteractable, preservado para extensão na tarefa 4.

- [x] Estender FoundationInputTests com objeto real, renderer inicialmente branco, collider e PlayerInteraction, atribuídos antes de habilitar o player. Preservar teclado virtual, asset clonado e restauração de InputTestFixture existentes. Acrescentar testes antes do roteamento:

| Teste | Assertions |
| --- | --- |
| `HeldInteractChangesObjectOnlyOnce` | Press E: amarelo; quatro InputSystem.Update com E mantido: amarelo; Release+Press: branco. Refresh e ticks sem novo acionamento não alternam cor. |
| `OutOfRangeInteractDoesNothing` | Objeto fora do alcance: E não muda branco. Aproximar objeto, soltar e pressionar E: amarelo. |
| `RouterReenableDoesNotDuplicateInteraction` | Desabilitar/reativar roteador duas vezes; exigir contador 1 após E e 2 após soltar/pressionar de novo. A cor sozinha não distingue uma chamada de três; cobertura reforçada na revisão. |
| `RouterWithoutMovementStillUnsubscribes` | Campo movement=null; desabilitar roteador e pressionar E: zero chamadas; reabilitar e pressionar novamente: uma. Campo interaction ou inputReader ausente também não causa exceção nem prejudica movimento quando configurado. |
| `BlockedWorldAndCancelDoNotInteract` | SetInteractionEnabled(false), E: zero chamadas e prompt oculto. Desbloquear, Escape: zero chamadas; E novo: uma. |
| `FocusLossDoesNotInteractWithWorld` | Perda de foco seguida de E: objeto branco; recuperar foco, liberar/pressionar E: amarelo. |

- [x] Executar os testes novos e observar RED; implementar assinatura simétrica e despacho do roteador, sem modificar PlayerInputReader ou asset de input. Executar FoundationInputTests, PlayerInteractionTests e InteractionPresentationTests até GREEN.
- [x] Executar suíte completa EditMode e PlayMode uma vez após as alterações. Exigir zero falhas e zero ignorados/inconclusivos inesperados; consultar Console e compilação, registrar avisos preexistentes separadamente. Não repetir suíte sem nova mudança/falha que justifique.
- [x] Salvar resultados reais, RED/GREEN, ambiente, revisão/working tree, limitações e rulings nos arquivos de evidência. Revisar contra S01-INT; usar revisão independente final no fluxo nativo ou gates por tarefa se escolhido fluxo com subagentes.
- [x] Atualizar documentação/backlog conforme evidências: implementação automatizada pode estar concluída, integração com NPC/diálogo e aceite visual permanecem nas tarefas 4/5. Conferir assets/`.meta`, referências da UI e diff; commit seletivo `feat: add shared world interaction`, incluindo somente arquivos desta entrega e recursos TMP necessários. Sem push/merge.

## Como executar e interpretar as verificações

No Editor: `Window > General > Test Runner`, PlayMode, selecionar fixture e `Run Selected`. Para regressão, executar EditMode e PlayMode completos. Sucesso exige conclusão efetiva, não apenas início do teste.

Via CLI conectada e fora do sandbox: `unity command set_autotick --enable true --caller plugin --skill unity-cli --format json`; recompilar e consultar recompile_status até completed sem erros. Para cada fixture, `unity command run_tests --mode playmode --filter PlayerInteractionTests --async_tests true --caller plugin --skill unity-cli --format json`, substituindo o filtro pela fixture correspondente. Aguardar `unity command test_status --caller plugin --skill unity-cli --format json` retornar completed, ler contagens e resultados, arquivar relatório antes do próximo run.

Regressão: mesmos comandos sem filtro, com `--mode editor` e depois `--mode playmode`. Consultar `console_status` ao terminar. Não presumir contagens futuras nem usar testes da tarefa 2 como prova desta tarefa. Se conexão/Editor estiver indisponível, registrar o bloqueio; não avançar do RED não executado para implementação nem declarar GREEN.

## Referências verificadas e integração pendente

Consulta circular com lista expansível: [Physics2D.OverlapCircle](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Physics2D.OverlapCircle.html), também confirmada no XML do Editor 6000.5.9f1 instalado. Distância: [Collider2D.ClosestPoint](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Collider2D.ClosestPoint.html); colliders desabilitados devem ser eliminados antes desse cálculo. Triggers por filtro local: [ContactFilter2D.useTriggers](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/ContactFilter2D-useTriggers.html).

TMP: assinaturas e comportamento conferidos no pacote local `com.unity.ugui@241bd5dd93e7`, arquivos `TMP_Settings.cs`, `TextMeshProUGUI.cs` e `TMP_PackageResourceImporter.cs`. ImportResources recebe os três bools descritos acima; falta de settings pode abrir importador, razão para preparar recursos antes de instanciar TMP nos testes. Essas referências técnicas não concedem autorização de alteração.

Tarefa 4: NPC implementa IInteractable, abre sessão de diálogo e bloqueia interação/prompt com a API entregue; testar E inicial sem avanço, fechamento e restauração. Tarefa 5: ligar referências em prefabs/Foundation, configurar layer mask e ponto/alcance, validar prompt legível em português, dois alvos, borda de alcance e mudança de cor com teclado físico. A demonstração completa depende dessas tarefas.

## Autorrevisão do plano

- S01-INT mapeado: alcance/seleção/contrato em 3A, prompt/resposta em 3B, uma chamada por E em 3C; diálogo e aceite integrado explicitamente ligados às tarefas 4/5.
- Nenhuma API de diálogo antecipada; métodos/eventos coincidem com os contratos previstos na sprint.
- Cinco condições de Review Focus têm testes próprios; expectativas derivadas de dados literais, sem testar somente estrutura ou getters.
- Recursos TMP, referências de assembly e assinatura ausente do roteador foram incluídos na entrega que precisa deles. Sem novos pacotes.
- Na preparação original deste plano não houve implementação nem testes. Execução posterior autorizada e adaptações estão registradas nas evidências; critérios da spec foram preservados.
