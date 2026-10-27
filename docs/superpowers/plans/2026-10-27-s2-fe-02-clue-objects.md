# S2-FE-02 Clue Objects Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Fazer `ClueObject` e `InspectableObject` registrarem pistas pelo `ClueManager`, mantendo o estado único e o fluxo da Praça.

**Architecture:** `ClueManager` é a entrada fina para `InvestigationState.DiscoverClue`; o estado continua a deduplicar e publicar eventos. `ClueObject` assume a lógica de pista em banco/fotografia, `ClueInteractable` permanece legado para cenas não migradas, e `InspectableObject` acrescenta modo de pista opcional. Banco/foto são migrados pelo Editor para `ClueObject`.

**Tech Stack:** Unity 6000.5.9f1, C#, física 2D, Input System, uGUI/TMP e Unity Test Framework já instalados.

**Spec:** `docs/superpowers/specs/2026-10-27-s2-fe-02-clue-objects-design.md`.

## Global Constraints

- Branch `codex/s2-fe-02-clue-objects` criada sobre FE-01 porque PR #4 ainda está aberto; eventual PR da FE-02 terá base na branch FE-01 até sua integração.
- Preservar arquivos locais do usuário, inclusive stage; só adicionar arquivos desta task aos commits locais. Sem push, merge ou atualização de `development` nesta execução.
- Preservar `IInteractable`, IDs, eventos e dados existentes. Sem novas dependências, atualização do Editor/pacotes ou mudança global de renderização.
- Código e identificadores em inglês no namespace `UltimaChamada`; conteúdo e documentação em português. Prefabs, cena e metas editados pelo Editor, mantendo GUIDs.
- Testes RED/GREEN por unidade; PlayMode para interação e integração. Não declarar aceite visual sem inspeção no Editor.

## Review Focus

- `ClueData` inválido ou `ClueManager` sem estado: não registrar pista nem emitir evento (Task 1/2/3).
- Diálogo ausente, inválido, ocupado ou controlador desativado: não registrar nem mudar visual (Task 2/3).
- A mesma pista em dois objetos: uma descoberta e uma notificação, embora cada objeto possa ser examinado (Task 1/2).
- Reexame de `InspectableObject` com pista: repetir texto, conservar cor de examinado, não duplicar registro; sem pista manter alternância antiga (Task 3).
- Prefab antigo `ClueInteractable`, overrides da Praça e `MemoryPickup` após migração: nenhuma referência/script quebrado e loop ainda completo (Task 4).

---

### Task 1: Entrada única de pistas

**Files:** criar `Assets/Scripts/Investigation/ClueManager.cs` e `.meta`, `Assets/Tests/EditMode/ClueManagerTests.cs` e `.meta`.

**Interfaces:** `ClueManager : MonoBehaviour` com `[SerializeField] InvestigationState state`, `bool CanRegister { get; }`, `bool RegisterClue(ClueData clue)` e `bool HasClue(ClueData clue)`. `RegisterClue` delega a `state.DiscoverClue`; `HasClue` delega a `state.HasClue`. Sem coleção/evento próprios.

- [x] Escrever `ClueManagerTests` para primeiro registro, repetição/segundo objeto, eventos exatamente uma vez, dado nulo/ID vazio, estado ausente/desativado e consulta.
- [x] Executar `unity command run_tests --mode editor --filter ClueManagerTests --result-only` e registrar RED.
- [x] Implementar o gerente e gerar metas pelo Editor; rodar o mesmo filtro e confirmar GREEN.
- [x] Revisar contrato público e mudanças locais; guardar evidência do resultado.

### Task 2: Componente `ClueObject`

**Files:** criar `Assets/Scripts/Investigation/ClueObject.cs` e `.meta`, `Assets/Tests/PlayMode/ClueObjectTests.cs` e `.meta`; preservar `Assets/Scripts/Investigation/ClueInteractable.cs` para cenas legadas (decisão da execução).

**Interfaces:** `ClueObject : MonoBehaviour, IInteractable` preserva campos `clue`, `examineDialogue`, `dialogueController`, `spriteRenderer`, `examinedSprite`, `collectOnExamine`; substitui `state` por `ClueManager clueManager`. `ClueInteractable` conserva sua implementação legada para cenas ainda não migradas (decisão registrada no ledger da execução). `CanInteract` exige dados, gerente, controlador e diálogo válidos; `Interact` chama `TryOpen` antes de `RegisterClue`.

- [x] Escrever testes PlayMode isolados que interagem via `PlayerInteraction`: pista não coletável com diálogo/visual/reexame; pista coletável que some; duplicata entre dois objetos/eventos uma vez; diálogo ocupado/inválido/referências faltantes sem efeito.
- [x] Executar o filtro `ClueObjectTests` em PlayMode assíncrono (`--async_tests`, depois `test_status`) e registrar RED.
- [x] Implementar a lógica em `ClueObject`, preservar o componente legado funcional e gerar metas pelo Editor; confirmar GREEN no mesmo filtro.
- [x] Revisar comportamento quando outro objeto já registrou a pista: texto e apresentação locais funcionam sem novo evento.

### Task 3: Inspeção opcional com pista

**Files:** modificar `Assets/Scripts/Interaction/InspectableObject.cs`, `Assets/Tests/PlayMode/InteractionPresentationTests.cs`; criar `Assets/Tests/PlayMode/InspectableObjectClueTests.cs` e `.meta`.

**Interfaces:** campos opcionais `ClueData clue`, `DialogueData examineDialogue`, `ClueManager clueManager`, `DialogueController dialogueController`; sem `clue`, preservar alternância. Com `clue`, usar `clueManager.RegisterClue` após `TryOpen` e fixar cor de examinado após sucesso.

- [x] Escrever testes do modo pista via `PlayerInteraction`: descoberta/diálogo/cor, reexame sem duplicação, dado inválido, gerente/controlador/diálogo ausentes ou ocupados sem mutação.
- [x] Executar filtro `InspectableObjectClueTests` e o teste Foundation `InspectableObjectAlternatesColor` para registrar RED do novo modo e baseline do antigo.
- [x] Implementar modo opcional; confirmar ambos os filtros GREEN e prefab Foundation sem necessidade de nova configuração.
- [x] Verificar que `InspectableObject` não altera `ClueData` ou cor/material de outro renderer.

### Task 4: Migração da Praça, autoria e evidência

**Files:** modificar `Assets/Prefabs/Interactables/ClueBench.prefab`, `CluePhoto.prefab`, `Assets/Scenes/PracaTeste.unity` exclusivamente pelo Editor; modificar `AgentScripts/InvestigationSetup.cs`, `AgentScripts/MemoryPickupSetup.cs`, `Assets/Tests/PlayMode/InvestigationFlowTests.cs`; criar `AgentScripts/ClueObjectMigration.cs`; atualizar `docs/specs/sprint-02-memories-clues.md`, `docs/decisions/ADR-003-sprint-02-03-investigation.md` com nota de supersessão, nova ADR, índice, README e relatório de evidências específico da FE-02.

**Interfaces:** `ClueManager` no objeto de cena `InvestigationState`; instâncias de banco/foto referenciam gerente, diálogos e dados existentes; prefabs guardam somente referências internas e configuração visual. Auxiliar idempotente usa `PrefabUtility.LoadPrefabContents`/`SaveAsPrefabAsset` e `EditorSceneManager`/`SerializedObject`, preserva GUIDs e rejeita cena suja; não reconstrói a Praça inteira. `InvestigationSetup` cria o novo arranjo se usado no futuro; `MemoryPickupSetup` reconhece o componente antigo/novo na carta.

- [x] Atualizar teste de integração para exigir um gerente, dois `ClueObject`, uma carta `MemoryPickup`, duas pistas e referências sem `null`; registrar RED na cena atual.
- [x] Migrar os dois prefabs e a cena pelo Editor, somente nos objetos afetados; restaurar overrides explícitos e atualizar auxiliares de autoria.
- [x] Executar `InvestigationFlowTests`, `FoundationPrefabTests`, EditMode e PlayMode completos; verificar Console sem novos erros, scripts/referências presentes, HUD/notificação, Caio, transformação e portão.
- [x] Inspecionar no GameView a interação com banco/fotografia e comparar antes/depois; registrar versão do Editor, comandos, contagens, capturas e limites em `docs/sprints/sprint-02-fe-02-progress.md` e evidência estruturada.
- [x] Atualizar spec e ADR com a mudança aprovada, sem reescrever relatórios históricos; revisar `git diff` e arquivos staged, preservando alterações locais alheias.
- [x] Fazer revisão independente prevista pela skill de execução; corrigir problemas bloqueantes, repetir validação afetada e entregar a FE-02 para revisão sem push/merge.

## Auto-revisão

Task 1 cobre A; Task 2 cobre B; Task 3 cobre C; Task 4 cobre D/E. Os cinco pontos de Review Focus têm testes ou inspeção designados. Interfaces `RegisterClue`, `HasClue` e `CanRegister` são as mesmas em todos os consumidores. O plano preserva o fluxo de duas pistas e não cria um segundo estado.

## Execução

Plano aprovado e executado nesta sessão. Testes, inspeção visual e revisão independente estão registrados em `docs/sprints/sprint-02-fe-02-progress.md`; commit local `6fdee1d` iniciou o versionamento da FE-02. Push, PR dependente e integração serão tratados separadamente.
