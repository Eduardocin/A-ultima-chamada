# S2-FE-01 MemoryPickup Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Coletar o fragmento com MemoryPickup e descobrir Amizade sem recuperá-la antecipadamente.

**Architecture:** MemoryPickup encaminha interação ao estado de cena; InvestigationState separa descoberta de recuperação. Apresentação consome eventos; banco/fotografia continuam com ClueInteractable.

**Tech Stack:** Unity 6000.5.9f1, C#, física 2D, uGUI/TMP, Unity Test Framework existentes.

**Spec:** `docs/superpowers/specs/2026-10-27-s2-fe-01-memory-pickup-design.md`.

## Global Constraints

- Preservar arquivos locais não versionados; trabalhar em `codex/s2-fe-01-memory-pickup`, sem push/merge.
- Sem atualização de Editor, pacotes, renderização ou IDs; conteúdo imutável em runtime.
- Referências explícitas; assets/cenas/prefabs e seus metas gerados pelo Editor, preservando GUIDs.
- Execução proposta: nativa nesta sessão; plano aprovado pelo usuário em 2026-10-27.

## Review Focus

- Todas as pistas antes do fragmento não permitem recuperar memória.
- Dois pickups da mesma memória não duplicam eventos ou feedback.
- Diálogo aberto ou referência inválida não consome fragmento.
- Memória sem pistas exigidas ainda requer descoberta.
- Recarga da cena reinicia estado; reativação do pickup na mesma partida não permite coleta repetida.

---

### Task 1: Contrato de descoberta e coleta isolada

**Files:** criar `Assets/Scripts/Interaction/MemoryPickup.cs`, `Assets/Tests/PlayMode/MemoryPickupTests.cs`; modificar `Assets/Scripts/Investigation/InvestigationState.cs` e `Assets/Tests/EditMode/InvestigationStateTests.cs`; respectivos metas pelo Editor.

**Interfaces:** `bool DiscoverMemory(MemoryData memory)`, `bool IsDiscovered(MemoryData memory)`, `event Action<MemoryData> MemoryDiscovered`; pickup consome estas APIs e `DialogueController.TryOpen`.

- [x] Escrever testes S2-FE-01-A/B/C/E: descoberta retorna true/false em primeira/repetida, eventos = 1, pistas = 0, recuperação = false; memória inválida rejeitada; pistas sem descoberta não permitem reconstrução; memória sem pistas exige descoberta.
- [x] Escrever testes de pickup via PlayerInteraction: coleta única, sprite oculto, prompt removido, sem evento de recuperação; repetir por segundo pickup/reativação não altera contagens; diálogo ocupado ou referências faltantes deixam estado intacto.
- [x] Executar testes no Editor e registrar RED; identificar baseline e falha histórica da fonte separadamente.
- [x] Implementar contrato e pickup; CanReconstruct exige descoberta; não alterar assets de conteúdo em runtime.
- [x] Executar mesmos testes e registrar GREEN; revisar diff.

### Task 2: Feedback e apresentação

**Files:** modificar `Assets/Scripts/Investigation/NotificationView.cs`, `InvestigationHudView.cs`, `InvestigationObjective.cs`, `InvestigationNpc.cs`; testes `Assets/Tests/EditMode/Sprint4LogicTests.cs`, `InvestigationStateTests.cs`, `Assets/Tests/PlayMode/MemoryPickupTests.cs`.

**Interfaces:** notificação consome MemoryDiscovered; `FragmentMessage(MemoryData)` formata “Fragmento encontrado: <título>”; manter `SelectStage` puro; CurrentStage impede Ready antes de descoberta; objetivo recebe descoberta como parâmetro explícito e todos os chamadores são atualizados.

- [x] Escrever e executar RED para mensagem exata, HUD não descoberta/descoberta/pronta/recuperada e objetivo antes/depois; confirmar NPC sem Ready com pistas antes de descoberta e notificação real após pickup.
- [x] Implementar apresentação S2-FE-01-D/E sem alterar evento MemoryRecovered nem os consumidores de transformação.
- [x] Executar testes afetados e registrar GREEN.

### Task 3: Migração de conteúdo e integração

**Files:** modificar `AgentScripts/PlazaSetup.cs`; criar auxiliar `AgentScripts/MemoryPickupSetup.cs` para migração idempotente; modificar pelo Editor `Assets/Prefabs/Interactables/ClueLetter.prefab`, `Assets/Scenes/PracaTeste.unity`, `Assets/ScriptableObjects/Investigation/Memory_friendship.asset`; atualizar `Assets/Tests/PlayMode/InvestigationFlowTests.cs`.

**Interfaces:** autoria preserva prefab/GUID, troca ClueInteractable por MemoryPickup na carta, configura referências explícitas na instância e remove fragment da lista de pistas exigidas/HUD. Asset Clue_fragment pode permanecer sem uso para preservar referências externas. Não reexecutar BuildScene completo para evitar recriar arte ou fonte.

- [x] Atualizar teste de integração para um MemoryPickup e dois ClueInteractable; após carta IsDiscovered = true, pistas = 0; banco/foto levam a 2/2; apenas Caio recupera; coleta repetida indisponível; recarga limpa descoberta. Executar RED.
- [x] Atualizar autoria e migrar somente objetos necessários pelo Editor; remover overrides antigos da carta que referenciavam o componente removido e verificar ausência de scripts/referências quebrados.
- [x] Executar EditMode/PlayMode e fluxo integrado; verificar Console e feedback em Play Mode; registrar revisão, versão, resultados e limitações em `docs/sprints/sprint-02-fe-01-progress.md` e evidência estruturada.
- [x] Atualizar specs S02/S03/S04 e nova ADR descrevendo substituição da terceira pista por descoberta da memória; atualizar índice de decisões e README apenas no escopo validado. Não alterar relatórios históricos.
- [x] Revisar diff completo; entregar alterações locais e pendências sem push, merge ou marcação de aceite humano.

## Revisão do plano

Cobertura: Task 1 atende A/B/C e pré-requisitos E; Task 2 atende D e integração de E; Task 3 atende E/F e documentação. Os cinco casos de Review Focus têm testes previstos. Nenhuma implementação ou aprovação de teste é alegada neste plano.

## Execução

Plano executado; [evidências e limitações](../../sprints/sprint-02-fe-01-progress.md). Aceite manual informado pelo usuário em 2026-10-27; commit e abertura de PR autorizados em seguida. Integração por Marcos permanece pendente; sem autorização de merge.
