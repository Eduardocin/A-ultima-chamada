# Conciliação do PR #22 (`codex/torre` → `development`) — Design Curto

Data: 2026-11-24  
Status: **Aprovada pelo usuário em 2026-11-24**

## 1. Intenção e porquê

Integrar `origin/development` (`3d5b398`) na branch `codex/torre` (`0c3fe61`) resolvendo os 9 conflitos do PR #22 e conciliando a camada de UI com uma **única identidade visual pixel-art (`UI09 — Noite de Aurora`)**, acrescida da **reação narrativa Before → After** e mantendo o **Banner de Objetivo**, o **Quadro de Memórias `[M]`**, a **Torre** e as **animações After da Cafeteria**.

## 2. Objetivos, não-objetivos e anti-objetivos

- **Objetivos:**
  - Resolver os 9 arquivos em conflito sem editar YAML de cenas/prefabs manualmente.
  - Preservar integralmente o que entrou em `development` (fluxo `Title`/`Ending`/`CafeteriaEmBreve`, vídeos, `SceneFader`, portas `Door`, `SceneArrival`, `SceneTravelSession`, globo/baú examináveis, fala condicional da vitrola, áudio, sliders de volume na pausa e molduras pixel-art `UI_Panel`/`UI_Button`).
  - Preservar integralmente as entregas de `codex/torre` (`Tower.unity` + animações PixelLab, `CafeteriaAmbientPresentation`, `ObjectiveBannerView`, `MemoryJournalView` `[M]`, animadores de diálogo/prompt/toast e transição Before → After).
  - Unificar todos os painéis e botões na moldura pixel-art de `development`, com transição suave (`0.7s`) de **lilás (`Before`) → dourado (`After`)** ao recuperar a memória da área.
- **Não-objetivos:** criar novas cenas, novas pistas, novos áudios ou alterar regras de gameplay.
- **Anti-objetivos:** perder portas/sliders/interações da `development`, quebrar `Ui09StyleTests`/`Ui09SpriteTests`/`S4FeSceneAuthoringTests`, ou manter ADRs/testes com nomes colidentes.

## 3. Abordagens consideradas

1. **Opção A — Unificar no estilo pixel-art da `development` (`UI09`) + camada reativa Before/After + manter Banner e Quadro `[M]` (Escolhida pelo usuário):**
   - Base de todos os painéis usa `UI_Panel` (`Image.Type.Sliced`, `pixelsPerUnitMultiplier = 0.4f`) e todos os `Button` usam `UI_Button`; uma moldura filha `UI04_Border` na mesma grade pixel-art 16×16 (`UC_PixelBorder.png`) é tintada pelo `UiThemePaletteController` do lilás (`Before`) ao dourado (`After`). O fundo escuro do modal usa clique por `IPointerClickHandler` (sem `Button` sem sprite). `PauseMenu` permanece exatamente com o layout + sliders de volume da `development`, apenas vinculado ao `MemoryJournalView`.
   - *Trade-off:* requer ajustar `UltimaChamadaUiBuilder` (e testes de borda `UiThemeAndJournalLogicTests`) da borda arredondada `(15,15,15,15)` para a grade pixel-art `(5,5,5,5)` da `UI09`, mas entrega 100% de coesão visual no jogo inteiro.
2. **Opção B — Manter HUD arredondado `UC_Panel*` separado do menu pixel-art `UI09`:** descartada por dividir o jogo em duas linguagens visuais e colidir com `Ui09StyleTests`.
3. **Opção C — Descartar Banner e Quadro `[M]`:** descartada pelo usuário (escolha explícita pela Opção A).

## 4. Resolução detalhada dos conflitos e colisões semânticas

1. **`Assets/Art/UI.meta`:** manter o GUID de `development` (`538dc9922afa44dce8772f532f4e9ec9`).
2. **`Assets/Tests/EditMode/Ui04LogicTests.cs` (+ `.meta`):** manter o arquivo e `.meta` de `development` intactos; mover a suíte homônima da `codex/torre` para `Assets/Tests/EditMode/UiThemeAndJournalLogicTests.cs` (atualizando a asserção de sprite para `UI_Panel` + `UC_PixelBorder` na borda `5,5,5,5`).
3. **`docs/decisions/README.md` + colisão `ADR-012`:** manter `ADR-012-cafeteria-interacoes-passagens.md` (de `development`) e renumerar a decisão da Torre para `ADR-013-tower-visual-revision.md` (atualizando referências em docs).
4. **`InvestigationHudView.cs`:** conciliar `Entry[] memories` (UI05 de `development`) com `readyObjective` e `showObjectiveLine` (respeitado no `Refresh()` em instância, mantendo `Format(...)` estático com padrão `showObjectiveLine = true` para `Ui05HudTests`; na `Cafeteria`, `showChecklistObjectiveLine = true` mantém a frase final exigida por `CafeteriaJourneyTests`, igual ao preset da `PracaTeste`).
5. **`PauseMenu.cs`:** conciliar `GameFreeze` + `VideoInterlude` + `SceneFader` + retorno a `Title` (`development`) com a guarda `memoryJournal == null || !memoryJournal.IsOpen` (`codex/torre`).
6. **Cenas (`PlazaTerrainV2Prototype.unity`, `Cafeteria.unity`, `PracaTeste.unity`) e `Tower.unity`:**
   - Partir das 3 cenas de `development` (preservando portas `Door`, `SceneArrival`, globo/baú, vitrola condicional, vídeos, áudio e sliders).
   - Na `Cafeteria.unity`, reintegrar via script de Editor no Unity `6000.5.9f1` a hierarquia e ligações de `CafeteriaAmbientPresentation` (`f96f318`).
   - Reaplicar `UltimaChamadaUiBuilder` adaptado ao estilo pixel-art `UI09` + Before/After nas 4 cenas de gameplay (`PlazaTerrainV2Prototype`, `Cafeteria`, `Tower`, `PracaTeste`) e regenerar `UltimaChamadaHudCanvas.prefab`.
   - Em `EditorBuildSettings.asset`, manter as cenas de `development` (`Title`, `PlazaTerrainV2Prototype`, `Cafeteria`, `Ending`, `CafeteriaEmBreve`) e incluir `Tower.unity`.
7. **Conflito de requisito em `CafeteriaAmbientSceneTests.cs` (ADR-012 vs. `f96f318`):**
   - Na `ADR-012` (`development`), `EntranceDoor` na Cafeteria deixou de ter `MemoryGate` e passou a usar `PlazaReturnDoor` (`Door` prefab com `SceneExit`) para retorno livre à Praça. `CafeteriaAmbientSceneTests` (escrito antes desse merge) ainda procurava `All<MemoryGate>().Single()`. Com aprovação deste design, essa asserção passa a validar a presença da passagem `PlazaReturnDoor` (`SceneExit`) em vez do `MemoryGate` removido pela `ADR-012`.

## 5. Preservação do workspace e validação

- Alterações locais não commitadas no repositório serão preservadas sem comandos destrutivos.
- Validação obrigatória em Unity `6000.5.9f1` (EditMode + PlayMode cobrindo `Ui09SpriteTests`, `Ui09StyleTests`, `S4FeSceneAuthoringTests`, `Ui04LogicTests`, `UiThemeAndJournalLogicTests`, `Ui04SceneTests`, `Ui05SceneTests`, `Ui08VolumeTests`, `CafeteriaAmbientSceneTests`, `TowerVisualRevisionSceneTests`, `Ui04PresentationTests` e `MemoryJournalTests`), registrando evidências reais e o limite conhecido de `WaitForEndOfFrame` em batchmode.
