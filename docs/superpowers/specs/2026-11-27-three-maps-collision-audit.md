# Revisão e correção de colisão nos 3 mapas (`Plaza`, `Cafeteria`, `Tower`)

Data: 2026-11-27.
Branch: `codex/quinas-torre-cafeteria`.
Escopo: auditoria visual e estrutural de todos os `Collider2D` sólidos vs sprites e perímetros nas cenas [PlazaTerrainV2Prototype.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/PlazaTerrainV2Prototype.unity), [Cafeteria.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/Cafeteria.unity) e [Tower.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/Tower.unity), mantendo pistas, portas e rotas navegáveis livres.

## Defeitos verificados e correções aplicadas

### 1. Mapa 1 — Praça ([PlazaTerrainV2Prototype.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/PlazaTerrainV2Prototype.unity))
1. **Fonte central (`CentralFountainFootprint`):** o `PolygonCollider2D` cobria apenas a borda frontal inferior (`x ∈ [-1,43, 1,43]`, `y ∈ [0,00, 1,10]`), deixando o jogador atravessar toda a bacia de pedra/água (`4,00 × 3,77`). Corrigido para elipse de 20 pontos centrada na bacia `(0, 1.38)` com raios `rx = 1.88`, `ry = 1.28`.
2. **Árvore Hero (`GardenTree-23_12Footprint`):** o `PolygonCollider2D` flutuava ~1 u abaixo do canteiro circular de pedra (`y ∈ [0,03, 0,67]`). Corrigido para elipse centrada no anel de pedra `(0, 1.42)` com raios `rx = 0.95`, `ry = 0.52`.
3. **Duplicatas exatas em `Plaza/Grid/`:** removidos 4 `GameObject`s em posição idêntica (distância `0,00` de objetos já existentes): `Grid/GardenTree-23_12`, `Grid/TerraceBenchB (2)`, `Grid/TerraceBenchB (1)` e `Grid/Lamp3_-10 (1)`.
4. **Bancos desproporcionais (`CourtBench9`, `CourtBench10`, `CourtBench11`):** padronizados de `size (2.00, 0.70)`, `offset (0, 0.35)` para o padrão dos demais bancos `size (1.62, 0.40)`, `offset (0, 0.20)`.
5. **Fachadas dos prédios (`ShopA..E`, `HouseG`, `Cafeteria`):** `size.y` expandido de `1.00` para `2.20` mantendo `min.y = 0` (`offset.y = 1.10`) para impedir que o jogador atravesse o corpo das lojas por trás, preservando calçadas frontais, gatilhos de porta e todas as `493` amostras de `clearRouteSamples` em [village-dressing-layout.json](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/docs/village-dressing-layout.json) (`originalColliderCount = 178`).

### 2. Mapa 2 — Cafeteria ([Cafeteria.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/Cafeteria.unity))
1. **Mesas redondas (`TableSet_1..4/RoundTable`):** `CircleCollider2D` corrigido de `r = 1.05, offset (0, 0.85)` (que descia sobre a cadeira frontal) para `r = 1.08, offset (0, 1.35)` alinhado ao tampo/pedestal.
2. **12 cadeiras das mesas (`TableSet_1..4/{ChairFront,ChairLeft,ChairRight}`):** adicionados `BoxCollider2D` sólidos compactos na base (`ChairFront`: `0.70 × 0.42 @ (0, 0.28)`; `ChairLeft/ChairRight`: `0.58 × 0.50 @ (0, 0.34)`).
3. **Balcão (`CounterCollider`):** ajustado para `localPosition (-5.35, 4.25, 0)` com `size (9.80, 1.55)` cobrindo `CounterLeft..CounterRight` sem invadir `BarStool_0..2` nem bloquear a Dona Marta.
4. **Samambaia NO (`TopLeftFern`) e mesa direita (`RightSideDesk`):** adicionado `BoxCollider2D` sólido em `TopLeftFern` (`0.95 × 0.55 @ (0, 0.30)`) e refinado `RightSideDesk` para `size (2.25, 1.15)`, `offset (0, 0.90)` mantendo o acesso a `ClueSheetMusic`.

### 3. Mapa 3 — Torre ([Tower.unity](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Scenes/Tower.unity))
1. **Perímetro interno (`RoomBoundary`):** `EdgeCollider2D` apertado para a borda real do piso (`x ∈ [-13.55, 13.55]`, `y ∈ [-8.35, 3.95]` com recorte de entrada `[-1.40, 1.40] × [-11.10, -8.35]`), impedindo o jogador de subir sobre a parede de pedra norte e as floreiras; atualizado o teste `Perimeter_HasClosedSidesAndCornerColliders` em [TowerVisualRevisionSceneTests.cs](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/Assets/Tests/PlayMode/TowerVisualRevisionSceneTests.cs).
2. **Estante NE com rotação 3D (`WideBookcaseWithLadder`):** zerado `localRotation = Quaternion.identity` (estava inclinada `~41°` em Y, entortando seu `BoxCollider2D`), ajustada escala para `(0.72, 0.82, 1)` e `BoxCollider2D` `size (3.40, 1.15)`, `offset (0, 0.58)`.
3. **Props sólidos ausentes:** adicionados `BoxCollider2D` sólidos em `TomeStackWest` (`0.95 × 0.65 @ (0, 0.35)`), `TomeStackEast` (`1.10 × 0.70 @ (0, 0.38)`), `TowerLantern_0` (`0.62 × 0.48 @ (0, 0.25)`) e `RoundWoodenStool` (`0.70 × 0.45 @ (0, 0.25)`).
4. **Móveis refinados:** ajustados os `BoxCollider2D` de `GreatBellAltar` (`4.80 × 1.90 @ (0, 0.95)`), `PhotoMemoryChestTable` (`2.50 × 1.25 @ (0, 0.80)`), `CartographyTable` (`3.75 × 1.45 @ (0, 0.90)`), `StarryScrollCase` (`1.20 × 0.85 @ (0, 0.45)`) e `GrandfatherClock` (`1.20 × 0.70 @ (0, 0.38)`).

## Critérios de aceite e validação
- Comparativo visual `Before`/`After` em [docs/evidence/collision-audit-2026-11-27/](file:///c:/Users/Eduar/OneDrive/Documentos/GitHub/A%20ultima%20chamada/docs/evidence/collision-audit-2026-11-27/) confirmando alinhamento dos colisores em todas as áreas.
- Todas as suítes EditMode e PlayMode dos 3 mapas aprovadas sem falhas (`0` falhas).
