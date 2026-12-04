# Sprint 6 — Idle da Helena, Animações da Torre e Cena `Tower.unity` (`32 × 24`) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Configurar o idle animado de 4 quadros da Helena (`Assets/Prefabs/Characters/Helena.prefab`), implementar os efeitos de animação da Torre (`Before` congelado; `After` com sino horizontal e brilhos suaves) e construir a cena jogável `Assets/Scenes/Tower.unity` no mesmo tamanho `32 × 24` tiles da Cafeteria.

**Architecture:** As camadas do Grande Sino (`GreatBellAltarFrame.png` e `GreatBellBody.png`) e o halo radial (`SoftGlowCircle.png`) são gerados em Python e controlados em runtime pelos novos componentes `TowerBellEffect` e `TowerAfterGlowEffect` (namespace `UltimaChamada.World`), garantindo estado `Before` estático e estado `After` vivo ao reconstruir `Memory_tower`. `Assets/Editor/Aurora/TowerSceneBuilder.cs` (e o espelho `AgentScripts/TowerSceneSetup.cs`) importa todos os sprites/tiles, fatia `Helena_Idle.png`, cria `Helena.prefab` e os 12 `ScriptableObjects` narrativos, monta `Assets/Scenes/Tower.unity` (`32 × 24` = `768` células) e captura evidências `Before`/`After`.

**Tech Stack:** Unity `6000.5.9f1`, URP 2D `17.6.0`, Input System `1.20.0`, uGUI `2.5.0` / TextMeshPro, NUnit (EditMode Tests), Python/Pillow.

**Spec:** [`docs/specs/sprint-06-tower.md`](../../specs/sprint-06-tower.md)

## Global Constraints

- Mapa de `32 × 24` tiles em `Grid` + `Tilemap` (`1 × 1` unidade por célula, `x ∈ [-16, 15]`, `y ∈ [-12, 11]`, `PPU = 712` para `StoneFloor.png` de `712 × 712 px`, `mapBounds = Rect(-16, -10, 32, 19.5)`), igual à Cafeteria.
- C# e identificadores em inglês (`namespace UltimaChamada`); documentação e textos narrativos em português.
- Editar cenas, prefabs e assets serializados exclusivamente pelo Unity Editor / `TowerSceneSetup`; nunca inventar YAML manualmente.
- Estado `Before` 100% congelado no tempo; flores/glicínias, estandarte e engrenagem permanecem sem animação no `After`; sino oscila exclusivamente na horizontal (`y == 0`); flor e chamas variam apenas brilho sem movimentar recipientes.

## Review Focus

- **Furo branco no arco do `GreatBellAltar`:** remover os triângulos brancos internos em `Before/After` e preencher o vão de `GreatBellAltarFrame.png` com sombra escura quente para evitar fundo branco ou duplicação quando o sino oscilar.
- **Oscilação do Sino ou recipiente desviando no eixo Y/rotação:** testar explicitamente que `TowerBellEffect.EvaluateAt(t)` mantém `localPosition.y == 0` e `TowerAfterGlowEffect.EvaluateAt(t)` nunca altera `localPosition`/`localRotation` do `sourceRenderer`.
- **Reexame do Mural de Investigação (`Clue_investigation_board`) escondendo o objeto:** manter `collectOnExamine = false` no `ClueInteractable`.
- **Bloqueio de passagem antes da reconstrução:** `EntranceThreshold` usa `MemoryGate` com `TowerDoorLocked` e só libera após `Memory_tower` ser recuperada com `"helena"`.
- **Prefabs e referências nulas em `Tower.unity`:** validar `missingScripts == 0`, `tileCellsPainted == 768` e `helenaIdleFrames == 4` no relatório automatizado do Editor.

---

### Task 1: Preparação das Camadas do Sino e Textura de Brilho (`S06-ANIM`)

**Files:**
- Modify: `Assets/Art/Environment/Tower/Before/GreatBellAltar.png`
- Modify: `Assets/Art/Environment/Tower/After/GreatBellAltar.png`
- Create: `Assets/Art/Environment/Tower/After/GreatBellAltarFrame.png`
- Create: `Assets/Art/Environment/Tower/After/GreatBellBody.png`
- Create: `Assets/Art/Environment/Tower/After/SoftGlowCircle.png`

- [ ] **Step 1: Escrever e executar script Python para limpar os triângulos brancos internos ao arco do Sino e extrair `GreatBellAltarFrame.png`, `GreatBellBody.png` e `SoftGlowCircle.png` em `RGBA`.**
- [ ] **Step 2: Inspecionar visualmente `GreatBellAltarFrame.png` e `GreatBellBody.png` via `read_file` garantindo recorte limpo e alinhamento exato (`724 × 741`).**

---

### Task 2: Componentes Runtime de Animação da Torre e Testes EditMode (`S06-ANIM`, `S06-TRANS`)

**Files:**
- Create: `Assets/Scripts/World/TowerBellEffect.cs`
- Create: `Assets/Scripts/World/TowerAfterGlowEffect.cs`
- Create: `Assets/Tests/EditMode/TowerAnimationEffectsTests.cs`

**Interfaces:**
- Produces:
  - `UltimaChamada.World.TowerBellEffect`: `public void RefreshPresentation()`, `public void EvaluateAt(float timeSeconds)`
  - `UltimaChamada.World.TowerAfterGlowEffect`: `public void RefreshPresentation()`, `public void EvaluateAt(float timeSeconds)`

- [ ] **Step 1: Escrever `Assets/Tests/EditMode/TowerAnimationEffectsTests.cs` cobrindo estado `Before` congelado e estado `After` (oscilação horizontal pura do sino e pulso de alfa sem mover recipiente).**
- [ ] **Step 2: Implementar `TowerBellEffect.cs` e `TowerAfterGlowEffect.cs` em `Assets/Scripts/World/`.**
- [ ] **Step 3: Executar EditMode Test Runner (ou validar compilação + execução de testes na Task 4 no Unity `6000.5.9f1`).**

---

### Task 3: Builder de Cena `TowerSceneBuilder` + Prefab `Helena.prefab` + Conteúdo Narrativo (`S06-ENV`, `S06-NPC`, `S06-CLUES`, `S06-EXIT`)

**Files:**
- Create: `Assets/Editor/Aurora/TowerSceneBuilder.cs`
- Create: `AgentScripts/TowerSceneSetup.cs`

**Interfaces:**
- Consumes: `TowerBellEffect`, `TowerAfterGlowEffect`, `CaioIdleAnimator`, `PlazaNarrativePresentation`, `InvestigationState`, `MemoryPickup`, `ClueInteractable`, `InvestigationNpc`, `MemoryGate`, `WorldDepthOrder`.
- Produces:
  - `Assets/Prefabs/Characters/Helena.prefab`
  - `Assets/Tiles/Tower/{Before,After}/StoneFloor.asset`
  - `Assets/ScriptableObjects/Investigation/Tower/*.asset` (12 assets)
  - `Assets/Scenes/Tower.unity` (`32 × 24` tiles)

- [ ] **Step 1: Implementar `TowerSceneSetup` em `Assets/Editor/Aurora/TowerSceneBuilder.cs` e espelhar em `AgentScripts/TowerSceneSetup.cs`.**

---

### Task 4: Build no Unity `6000.5.9f1`, Captura Visual, Testes EditMode e Validação (`S06-INTG`)

**Files:**
- Create: `docs/evidence/tower-scene-2026-11-15/tower-before-overview-1920x1080.png`
- Create: `docs/evidence/tower-scene-2026-11-15/tower-after-overview-1920x1080.png`
- Create: `docs/evidence/tower-scene-2026-11-15/tower-before-gameplay-1920x1080.png`
- Create: `docs/evidence/tower-scene-2026-11-15/tower-after-gameplay-1920x1080.png`
- Create: `docs/evidence/tower-scene-2026-11-15/validation.json`

- [ ] **Step 1: Executar `TowerSceneSetup.BuildAllMenu` em batchmode no Unity `6000.5.9f1` e confirmar saída sem erros em `Logs/tower-build.log`.**
- [ ] **Step 2: Executar os testes EditMode via Unity `-runTests -testPlatform EditMode` e confirmar aprovação de `TowerAnimationEffectsTests`.**
- [ ] **Step 3: Ler `validation.json` e inspecionar visualmente `tower-before-overview-1920x1080.png` e `tower-after-overview-1920x1080.png` via `read_file`.**
