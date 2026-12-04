# Torre — salão retangular `32×24`, floreiras retas, canto NE, relógio de pêndulo e ajustes finais (`S6-ED-01` / `S6-ED-05`)

Data: 2026-11-27.
Branch: `codex/quinas-torre-cafeteria` (a partir de `origin/development` `2b88879`).
Decisão de escopo aprovada pelo usuário: migrar o perímetro da Torre (`Assets/Scenes/Tower.unity`) do contorno octogonal inclinado (`TOW-R01`) para o formato **retangular `32×24` (90°)**, alinhado ao `Tilemap` de 768 células e à parede norte/parapeito sul retos.

## Intenção

Eliminar as distorções de perspectiva, frestas nos cantos e cisalhamento de tijolos das paredes diagonais, adotando um perímetro retangular limpo em 90° (`x ∈ [-14.0, +14.0]`, `y ∈ [-8.9, +5.8]`), com floreiras horizontais retas nas 4 janelas góticas, rearranjo do canto nordeste sem a escada, adição do relógio de pêndulo como novo prop na parede norte, alinhamento de escala da Helena ao Elias e correção completa dos vínculos `Before`/`After`.

## Objetivos

1. **Perímetro retangular `32×24` fechado (90°):**
   - `Exterior.asset` reconstruído como máscara retangular (6 quads externos ao retângulo `[-14.2, +14.2] × [-8.9, +5.8]` preservando o recorte da entrada sul `[-1.4, +1.4] × [-11.1, -8.9]`).
   - Remoção dos 6 quads cisalhados (`Wall_1`, `Wall_2`, `Wall_3`, `Wall_5`, `Wall_6`, `Wall_7`) e limpeza de `materialTargets`.
   - Parede norte contínua (`StoneWallPanel_0..5`) cobrindo `x ∈ [-14.0, +14.0]`, com 4 janelas góticas (`GothicWindow_0..3`), pilares internos (`TimberPillar_1..2`), luzes e glicínias centralizados na parede norte.
   - Paredes laterais oeste e leste retas (`Assets/Art/Environment/Tower/{Before,After}/SideWallVertical.png`) sem distorção, espelhadas no eixo X e registradas em `PlazaNarrativePresentation`.
   - Parapeito sul contínuo (`ParapetWallSegment_1..6`) cobrindo `[-14.0, -1.4]` e `[+1.4, +14.0]` sem sobra, e **4 pilares de canto de 90°** (`Post_NW`, `Post_NE`, `Post_SW`, `Post_SE`).
   - `RoomBoundary` (`EdgeCollider2D`) atualizado para o perímetro retangular fechado.
2. **Floreiras horizontais retas (`WindowSillFlowerBox.png` `Before`/`After`):**
   - Substituir o par isométrico diagonal atual por arte **100% horizontal reta (0°)** encaixada nos peitoris das 4 janelas góticas (`WindowSillFlowerBox_0..3`), preservando `.meta`/GUID.
3. **Canto nordeste sem escada e novo `GrandfatherClock`:**
   - Remover `SpiralStaircase` e sua sombra de contato da cena e dos vínculos de `PlazaNarrativePresentation`.
   - Posicionar os móveis existentes no quadrante NE: `WideBookcaseWithLadder` em `(12.22, 2.80)` com escala `(0.80, 0.82, 1)`, `LowCornerBookcase` no vão entre as janelas 2 e 3 em `(7.55, 2.40)` com escala `(0.85, 0.85, 1)`, suas respectivas `ContactShadow_*`, e `TowerLantern_0` (+ `Flame_TowerLantern_0` e `WarmLight_TowerLantern_0`) em `(13.10, 1.50)` junto à parede leste.
   - Adicionar o prop `GrandfatherClock` (`Assets/Art/Environment/Tower/{Before,After}/GrandfatherClock.png`, `263×560`, `PPU = 148`, pivô `(0.5, 0.03)`) no vão simétrico da parede norte entre as janelas 0 e 1 em `(-7.55, 2.75)`, com `BoxCollider2D` na base, `WorldDepthOrder`, `ContactShadow_GrandfatherClock` e vínculo `Before`/`After` em `PlazaNarrativePresentation`.
4. **Proporção da Helena e cobertura `Before`/`After`:**
   - Ajustar `Assets/Art/Characters/Helena_Idle.png` de `PPU = 235` (`~1,83 u`) para `PPU = 325` (`~1,32 u`, alinhada ao Elias com `~1,29 u` em escala `1.35`) e atualizar o `BoxCollider2D` sólido em `Assets/Prefabs/Characters/Helena.prefab` para `size (0.60, 0.38)`, `offset (0, 0.16)` mantendo o gatilho de interação (`radius = 1.28`).
   - Vincular o segundo `CornerFlowerPlanterSW` (`pos = (-5.88, -7.25)`) ao `After/CornerFlowerPlanter.png` no `PlazaNarrativePresentation` (0 renderizadores ativos de `Tower/Before` sem vínculo).

## Não-objetivos

- Não alterar gameplay, 768 células do `Tilemap`, 3 pistas, animações PixelLab `After`, saída para `Ending` (PR #24), UI reativa ou `ProjectSettings`.
- Não alterar a Cafeteria nesta spec (será tratada em sequência).

## Anti-objetivos

- Nenhuma edição manual de YAML de `.unity` ou `.prefab`.
- Nenhuma parede inclinada cisalhada, fresta preta ou pilar duplicado nos cantos.
- Nenhuma floreira em perspectiva diagonal nem prop cobrindo as janelas góticas.

## Critérios de aceite e validação

- Capturas `Before`/`After` (`1920×1080`, canto NE, `GrandfatherClock`, vaso SW e comparativo `Elias × Helena`) apresentadas para aceite visual do usuário.
- Unity `6000.5.9f1`: EditMode (`Tower|S06EntrySceneAuthoringTests`) e PlayMode (`TowerVisualRevisionSceneTests|TowerEndingTests|S06EntryFlowTests`, com pontos de borda retangulares atualizados) 100% aprovados.
