# Aurora Buildings 3a Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Substituir as fachadas cinza e as árvores cobertas por 11 prédios recortados da prancha de estruturas: 5 lojas no nordeste e 6 prédios no norte, com a Cafeteria colada à saída.

**Architecture:** Dois auxiliares de Editor autocontidos (o `run_script` compila um arquivo por vez). `PlazaBuildingAssets.cs` propõe recortes por ilhas de alpha, gera a prancha de contato, extrai, trata franjas e importa. `PlazaBuildings.cs` cria prefabs por variante, posiciona instâncias na cena, troca Before/After e valida. Dois manifestos JSON guardam recortes e layout. Testes EditMode cobrem assets; testes PlayMode cobrem a cena salva.

**Tech Stack:** Unity 6000.5.9f1 (URP 2D), `TextureImporter`, `PrefabUtility`, `WorldDepthOrder` existente, Unity Test Framework, Newtonsoft.Json nos auxiliares.

**Spec:** [aurora-buildings-3a](../../specs/aurora-buildings-3a.md) (aprovada em 2026-10-23). Base: [aurora-ground-hierarchy](../../specs/aurora-ground-hierarchy.md).

## Global Constraints

- Cena: `Assets/Scenes/PlazaTerrainV2Prototype.unity`, editada só por auxiliar de Editor via `unity command run_script --file AgentScripts/<Arquivo>.cs --entry <Classe>.<Método> --args '<json>'`, com o Editor residente em batch no worktree (`--project-path` apontando para o worktree; nunca o PID do checkout principal).
- Testes PlayMode: `unity test --mode PlayMode --filter <Classes>` com o Editor residente parado. EditMode: `unity test --mode EditMode`. Suítes `*VisualTests` só num Editor com janela.
- Depois de cada sessão do Editor, restaurar do HEAD `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/EditorBuildSettings.asset`, `.vscode/settings.json` e apagar `ProjectSettings/SceneTemplateSettings.json` (efeito colateral do Editor).
- Fonte única das peças: `Assets/Art/Environment/Plaza/Source/ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png`; nenhum PNG de origem ou derivado existente muda. Sem geração de imagem e sem pack externo.
- Importação de toda peça nova: 48,5 PPU, Point, sem mipmaps, sem compressão, pivô (0,5; 0).
- Franja: zerar alpha só nos derivados, limiar ≤ 64 medido e registrado por peça.
- Preservar player, câmera, perímetro, HUD, spawn (0; −18), `ClosedGate`, `Fence_±2.1`, chão da fase 2 (cores por célula), rotas LD01 com caixa 2×2 livre a cada 0,5 unidade. Depois de qualquer `AuroraTerrainV2World.Paint(state)`: `AuroraGroundHierarchy.Tint(state)` e `PlazaBuildings.Present(state)`.
- Sem PPU nova em outros assets, pixel perfect, câmera, pacotes ou ProjectSettings. Sem commit, push ou merge sem autorização. Cena salva em Before.
- Documentação em português; código e identificadores em inglês.

## Review Focus

1. Par Before/After com larguras de mundo diferentes faz o prédio "pular" ao trocar de estado. Teste `PairsShareWidthAndPivot` (Task 2).
2. Tratamento de franja apaga pixels de contorno legítimos (alpha baixo de antialiasing). Teste `FringeThresholdIsRecordedAndRespected` mais revisão das capturas antes/depois (Task 2).
3. Telhado ou complemento com collider, prendendo o player "atrás" do prédio. Teste `OnlyBaseCollides` (Task 4).
4. Objeto removido continua na cena (collider órfão de fachada antiga). Teste `ReplacedObjectsAreGone` (Task 4).
5. `Paint(state)` do terreno sem `Present(state)` deixa prédios no estado errado. `Validate(state)` falha quando há sprite do outro estado (Task 4, passo de ciclo).

## File Structure

- Create `AgentScripts/PlazaBuildingAssets.cs`: `Propose`, `ContactSheet`, `Extract`, `Validate` dos recortes.
- Create `docs/plaza-buildings-slices.json`: propostas e decisões dos recortes, pares, limiar de franja.
- Create `Assets/Art/Environment/Plaza/Buildings/{Before,After}/*.png` (+ `.meta` pelo Editor): derivados aceitos.
- Create `AgentScripts/PlazaBuildings.cs`: `BuildPrefabs`, `Place`, `Present`, `Validate`, `Capture`.
- Create `docs/plaza-buildings-layout.json`: variantes (loja, telhado, complemento) e instâncias (id, variante, x, y, cafeteria).
- Create `Assets/Prefabs/Buildings/*.prefab`: uma por variante.
- Create `Assets/Tests/EditMode/PlazaBuildingAssetsTests.cs`, `Assets/Tests/PlayMode/PlazaBuildingsTests.cs`.
- Modify `Assets/Scenes/PlazaTerrainV2Prototype.unity` (pelo auxiliar).
- Create `docs/aurora-buildings-3a-evidence.md`, `docs/decisions/ADR-006-predios-bordas.md`; modify `docs/decisions/README.md`, registro de execução na spec. Capturas em `docs/evidence/buildings-3a/`.

---

### Task 1: Propostas de recorte e prancha de contato (portão do usuário)

**Files:**
- Create: `AgentScripts/PlazaBuildingAssets.cs`, `docs/plaza-buildings-slices.json`
- Create: `docs/evidence/buildings-3a/contact-storefronts.png`, `contact-roofs.png`, `contact-extras.png`

**Interfaces:**
- Produces: `public static string Propose()` lê regiões fixas da prancha e grava propostas no manifesto com `decision: "pending"`; `public static string ContactSheet()` desenha cada proposta (id, retângulo, par) sobre branco, preto e cinza do chão.
- Manifesto, por peça: `id`, `role` (`storefront|roof|chimney|sign|lantern|banner`), `state` (`Before|After`), `pair` (id do par), `source`, `sourceSha256`, `x`, `top`, `width`, `height`, `decision`, `fringeThreshold`, `fringePixelsCleared`, `destination`, `derivedSha256`, `review`.

- [x] **Step 1: Implementar `Propose()`.** Regiões (coordenadas de imagem, origem no topo): lojas `y 860–1086`; telhados e chaminés `y 0–200`; extras (placa, lanterna, estandarte) `y 680–850`. Metade Before `x < 724`, After `x ≥ 724`. Ilhas 8-conexas com alpha ≥ 64 (mesmo critério de `PlazaLevelDesignAssets.KeepLargest`), área mínima 400 px, caixa com margem de 2 px. Par: i-ésima ilha Before ↔ i-ésima After da mesma região, ordenadas por x. Guardar `sourceSha256` e recusar se a prancha mudar.
- [x] **Step 2: Implementar `ContactSheet()`** reaproveitando o desenho de painel de `PlazaLevelDesignAssets.Panel` (branco, preto, cinza `.36/.40/.38`), uma prancha por região, com id escrito ao lado.
- [x] **Step 3: Rodar `Propose` e `ContactSheet` no Editor.** Esperado: 5 pares de loja; telhados e chaminés em pares; extras em pares. Se a contagem divergir, ajustar regiões e repetir, registrando a regra no ledger.
- [x] **Step 4: Portão.** Mostrar as três pranchas ao usuário e parar. Registrar no manifesto `accepted` ou `rejected` por peça conforme a resposta.

---

### Task 2: Extração, franja e importação

**Files:**
- Modify: `AgentScripts/PlazaBuildingAssets.cs`, `docs/plaza-buildings-slices.json`
- Create: derivados em `Assets/Art/Environment/Plaza/Buildings/`, revisões em `docs/evidence/buildings-3a/review-*.png`
- Test: `Assets/Tests/EditMode/PlazaBuildingAssetsTests.cs`

**Interfaces:**
- Produces: `public static string Extract()` (copia pixels dos aceitos, mede e aplica franja, grava PNG, configura importação); `public static string Validate()`.
- Tests consomem o manifesto e `AssetDatabase`.

- [x] **Step 1: Escrever `PlazaBuildingAssetsTests`** (EditMode, categoria `BuildingAssets`):
  - `AcceptedSlicesExistWithImportSettings`: para cada `accepted`, `destination` existe; `TextureImporter.spritePixelsPerUnit == 48.5f`, `filterMode == Point`, `mipmapEnabled == false`, `textureCompression == Uncompressed`, pivô do sprite normalizado (0,5; 0) com tolerância 0,001.
  - `PairsShareWidthAndPivot`: para cada par aceito, `|before.bounds.size.x - after.bounds.size.x| < 0.0001` e pivôs normalizados iguais.
  - `FringeThresholdIsRecordedAndRespected`: `fringeThreshold` entre 0 e 64; nenhum pixel do derivado com `0 < alpha ≤ fringeThreshold`; `derivedSha256` igual ao arquivo.
  - `SourceSheetIsUnchanged`: SHA-256 da prancha igual a `sourceSha256`.
- [x] **Step 2: Rodar e ver falhar.** `unity test --mode EditMode` filtrando `PlazaBuildingAssetsTests`. Esperado: falha por destinos ausentes.
- [x] **Step 3: Implementar `Extract()`.** Recorte retangular dos pixels de origem (como `ExtractCandidates`); para pares, usar a largura comum: o par menor recebe margem transparente simétrica até a largura do maior (sem esticar). Limiar de franja: o menor valor em {16, 32, 48, 64} que zera os pixels avermelhados de alpha baixo da peça, medido no próprio recorte; registrar valor e contagem. Importar com as configurações globais e pivô (0,5; 0) via `TextureImporterSettings` (como `AuroraTerrainV2World.DeriveImport`). Gerar `review-<id>.png` antes/depois.
- [x] **Step 4: Rodar e ver passar.** Esperado: 4/4. Conferir as revisões; peça com halo visível vira `rejected` com motivo e é listada como faltante.

---

### Task 3: Prefabs por variante

**Files:**
- Create: `AgentScripts/PlazaBuildings.cs`, `docs/plaza-buildings-layout.json`, `Assets/Prefabs/Buildings/*.prefab`

**Interfaces:**
- Produces: `public static string BuildPrefabs()`; layout: `variants[] {id, storefront, roof[], extra}`, `instances[] {id, variant, x, y, cafeteria}`.
- Prefab: raiz `Building_<variant>` com `BoxCollider2D` (tamanho `(largura−0,2; 1)`, offset `(0; 0,5)`); filhos `Storefront`, `Roof`, `Extra` com `SpriteRenderer` e `WorldDepthOrder` (`feetAnchor` = raiz, `targetRenderer` = o próprio, `tiePriority` 0/1/2), ordem inicial `WorldDepthOrder.CalculateOrder(y, tie)` como em `AuroraTerrainV2World.AddShrub`.

- [x] **Step 1: Definir variantes no layout:** pelo menos 5 (uma por loja aceita), cada uma com telhado e extra distintos dos vizinhos planejados; a variante da Cafeteria usa a placa de loja.
- [x] **Step 2: Implementar `BuildPrefabs()`** com `PrefabUtility.SaveAsPrefabAsset`, sprites Before, telhado assentado no topo da loja pela altura real do sprite; recusar sobrescrever prefab existente com conteúdo diferente.
- [x] **Step 3: Rodar e conferir** pelo Editor: prefabs sem referência ausente, um collider na raiz, nenhum collider nos filhos.

---

### Task 4: Posicionamento na cena

**Files:**
- Modify: `AgentScripts/PlazaBuildings.cs`, `docs/plaza-buildings-layout.json`, cena
- Test: `Assets/Tests/PlayMode/PlazaBuildingsTests.cs`

**Interfaces:**
- Produces: `public static string Place()` (remove objetos substituídos, instancia prefabs em `Plaza/Environment/Buildings`, salva); `public static string Present(string state)`; `public static string Validate(string state)`.

- [x] **Step 1: Escrever `PlazaBuildingsTests`** (PlayMode, categoria `Buildings`, mesmo `LoadMap` de `AuroraGroundHierarchyTests`):
  - `ElevenBuildingsInApprovedBands`: 11 filhos em `Environment/Buildings`; 5 com base em y∈[10,75; 11,25] e x∈[12; 29,5] nas bordas; 6 com base em y∈[16,55; 17,05]; exatamente um com nome contendo `Cafeteria`, a leste do portão; vizinhos na mesma fileira com prefabs (variantes) diferentes.
  - `NoOverlapAndInsideMap`: bounds dos renderers de prédios vizinhos com vão ≥ 0,1; topo ≤ 24; laterais dentro de x∈[−32; 32]; borda interna dos dois prédios junto ao portão com |x| ≥ 3.
  - `OnlyBaseCollides`: cada prédio tem exatamente um `Collider2D`, na raiz; `OverlapPoint` em `(x, base+2,5)` não acerta collider de prédio.
  - `ReplacedObjectsAreGone`: ausentes `Dressing/Commerce/WestStorefront`, `EastStorefront`, `Landscape/EastTree41`, `EastTree43`, `NorthTree8/10/12/14`, `Dressing/Exit/Fence_±4.2…±12.6`; presentes `ClosedGate`, `Fence_-2.1`, `Fence_2.1`.
  - `CommercePathReachesMiddleShop`: distância de (20; 8) à base da loja do meio ≤ 3,5.
  - `SavedSceneUsesBeforeBuildingSprites`: todo sprite de prédio vem de `/Buildings/Before/`.
- [x] **Step 2: Rodar e ver falhar.** Esperado: 6 falhas por ausência de `Environment/Buildings`.
- [x] **Step 3: Calcular x finais** a partir das larguras reais (vão 0,1; norte com borda interna ≥ 3 e centros próximos de ±4,9/±8,4/±11,9 conforme larguras; NE de x≥12 a ≤29,5 com centro do meio em 20,5 quando couber) e gravar no layout.
- [x] **Step 4: Implementar `Place()`, `Present(state)` e `Validate(state)`.** `Place` usa o mesmo padrão de guarda de `AuroraGroundHierarchy.Apply` (sem cena suja, snapshot do que não é removido nem prédio). `Present` troca sprites pelos pares do manifesto de recortes. `Validate` falha com sprite do outro estado, collider fora da raiz ou prédio fora das faixas.
- [x] **Step 5: Aplicar e rodar** `PlazaBuildingsTests;AuroraGroundHierarchyTests;AuroraTerrainV2IntegrationTests`. Esperado: tudo passa (inclui rotas 2×2).
- [x] **Step 6: Ciclo de estados.** `AuroraTerrainV2World.Paint("After")`, `AuroraGroundHierarchy.Tint("After")`, `PlazaBuildings.Present("After")`, `Validate("After")`; reabrir a cena e `Validate("Before")`. Confirmar que `Validate("Before")` falha logo após `Present("After")` sem salvar.

---

### Task 5: Capturas e portão visual

**Files:**
- Create: `docs/evidence/buildings-3a/{before,after}-{overview,north,commerce}.png`

- [x] **Step 1: Implementar `Capture`** em `PlazaBuildings.cs` como o de `AuroraGroundHierarchy` (câmera temporária, 1920×1080, overview 1600×1200), sem sujar a cena.
- [x] **Step 2: Capturar** Before; trocar para After (ciclo da Task 4, Step 6) e capturar; reabrir em Before.
- [x] **Step 3: Portão.** Mostrar ao usuário e parar. Ajustes pedidos voltam à Task 3 ou 4.

---

### Task 6: Regressão, evidências e registro

**Files:**
- Create: `docs/aurora-buildings-3a-evidence.md`, `docs/decisions/ADR-006-predios-bordas.md`
- Modify: `docs/decisions/README.md`, `docs/specs/aurora-buildings-3a.md` (registro de execução)

- [ ] **Step 1: Regressão** EditMode completa e PlayMode completa (sem as `*VisualTests`, que pedem Editor com janela). Esperado: tudo passa.
- [x] **Step 2: Preservação.** `git diff --stat` só com os arquivos do File Structure; nenhum PNG ou `.meta` existente alterado; `AuroraTerrainV2World.Validate` e `AuroraGroundHierarchy.Validate` passam em Before.
- [x] **Step 3: Escrever evidências e ADR-006** (prédios por lojas inteiras, PPU única por prancha, tratamento de franja, comércio voltado para o sul), registro na spec e índice de decisões; listar peças rejeitadas e faltantes.
- [x] **Step 4: Revisão final** por revisor independente e passe único de correções dos achados importantes, com teste falhando antes.

## Atualização aprovada — 2026-10-26

BLD-05: base da fileira norte alterada de y≈19,5 para y≈16,8 pelo usuário após prévia dimensional. Usar essa altura na Task 4; escala, topo y≤24 e demais restrições preservados.
