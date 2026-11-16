# Aurora Ground Hierarchy Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Dar ao chão da praça um caminho de entrada, um anel da fonte e canteiros encaixados, distinguindo periferia, caminho e anel apenas com os assets existentes.

**Architecture:** O terreno V2 continua sendo um Tilemap (`Plaza/Grid/TerrainV2Ground`) com os mesmos 3.072 tiles `Stone`/`Grass*`. A hierarquia vem de uma cor por célula (`Tilemap.SetColor` com `TileFlags.None`) escolhida por classe: periferia, caminho, pátio, anel. As geometrias vêm de um manifesto novo que reaproveita as linhas centrais das rotas LD01. Um auxiliar de Editor aplica e valida; testes PlayMode conferem a cena salva.

**Tech Stack:** Unity 6000.5.9f1 (URP 2D), Tilemap, Unity Test Framework (PlayMode), auxiliares Editor em `AgentScripts/` (Newtonsoft.Json, como `AuroraTerrainV2World.cs`).

**Spec:** [aurora-ground-hierarchy](../../specs/aurora-ground-hierarchy.md) (aprovada em 2026-10-23, D1–D5). Base: [aurora-terrain-v2-expansion](../../specs/aurora-terrain-v2-expansion.md), [plaza-level-design-revision](../../specs/plaza-level-design-revision.md).

## Global Constraints

- Cena editada: `Assets/Scenes/PlazaTerrainV2Prototype.unity`, no lugar, nesta branch (`codex/aurora-large-map`). Cenas `SampleScene`, `PlazaArtPrototype` e `PlazaExplorationPrototype` não mudam.
- Mapa 64×48, origem (-32,-24), célula de 1 unidade, câmera ortográfica 7,5, player a 5 unidades/s, física 2D, spawn (0,-18), aproximação do portão norte (0,21).
- Sem assets novos (D5). PNGs, `.meta`, prefabs, InputActions, ProjectSettings e pacotes não mudam. Sem derivados de importação sem nova aprovação do usuário.
- Posições, Transforms e colliders de objetos não mudam. O chão não ganha collider. Rotas LD01 mantêm caixa livre 2×2 amostrada a cada 0,5 unidade.
- Before e After usam as mesmas células e tiles; só as cores por classe diferem por estado.
- Não alterar PPU, filtro, mipmaps nem pixel perfect (fase 1).
- Cena só por auxiliares de Editor ou pelo Editor; nunca editar o YAML à mão. Se nenhum Editor puder ser acionado, parar e informar, sem declarar que funciona no Unity.
- Sem commit, push ou merge sem autorização explícita do usuário; os passos «Checkpoint» pedem essa autorização. Preservar o stage do usuário (vazio na entrada).
- Textos e documentação em português; C# e identificadores em inglês.

## Review Focus

1. Cor por célula ignorada porque o tile mantém `TileFlags.LockColor`: a cena salva parece sem mudança. Teste: `SavedSceneUsesBeforeTintsForEachClass` lê `GetColor` exato (Task 1).
2. Alternar `Paint("After")` → `Paint("Before")` deixa cores After na cena salva. Passo de Task 2 compara `GetColor` após o ciclo.
3. Aplicar duas vezes muda os bytes da cena. Passo de Task 2 compara o hash entre a 1ª e a 2ª aplicação.
4. Canteiro encostado no pátio ou no eixo vira célula verde solta ou fica dividido. Testes: `GreenCellsStayOutOfPavedFootprints` e o existente `FullMapHasSevenConnectedBedsAndPavedFountain` (Task 1).
5. As quatro classes ficam parecidas demais e o chão continua sem hierarquia. Teste: `SurfaceTiersAreVisuallyDistinct` (Task 1) e o portão visual da Task 3.

## File Structure

- Create `docs/aurora-ground-hierarchy-layout.json`: caminhos (id de rota LD01 + largura), pátio (centro, raio, largura do anel), cores por classe e estado. Fonte única dos parâmetros.
- Create `Assets/Tests/PlayMode/AuroraGroundHierarchyTests.cs`: testes da cena salva.
- Create `AgentScripts/AuroraGroundHierarchy.cs`: geometria, classificação, pintura de cores, validação, aplicação.
- `AgentScripts/AuroraTerrainV2World.cs` **não muda** (ajuste da execução: `run_script` compila um arquivo só, então o auxiliar novo é autocontido). `Paint(state)` limpa as cores por célula; depois de qualquer `Paint`, rodar `AuroraGroundHierarchy.Tint(state)`.
- Modify `Assets/Scenes/PlazaTerrainV2Prototype.unity`: só cores por célula do `TerrainV2Ground`, via auxiliar de Editor.
- Create `docs/aurora-ground-hierarchy-evidence.md`, `docs/aurora-ground-hierarchy-missing-assets.md`, `docs/decisions/ADR-005-hierarquia-do-chao.md`; modify a spec (raio medido, D3) e `docs/evidence/aurora-terrain-v2/world/` (capturas novas em subpasta `ground-hierarchy/`).

---

### Task 1: Manifesto e testes que falham

**Files:**
- Create: `docs/aurora-ground-hierarchy-layout.json`
- Create/Test: `Assets/Tests/PlayMode/AuroraGroundHierarchyTests.cs` (+ `.meta` pelo Editor)

**Interfaces:**
- Produces (manifesto): `court {center:[0,0], radius:6.5, ringWidth:1.0}`; `paths[] {route:string, width:float, fromPoint:int (padrão 0)}`; `tints {Before|After: {periphery|path|court|ring: [r,g,b]}}`. Rotas lidas de `docs/plaza-level-design-layout.json` pelo `id`.
- Consumes: `AuroraTerrainV2IntegrationTests.Routes`/`Route` (já existentes, JsonUtility).

- [ ] **Step 1: Escrever o manifesto**

`paths`: `Fonte` 5; `Saida` 5 com `fromPoint` 3 (só o trecho (0,6)→(0,21)); `Jardim` 3; `Comercio` 3; `Investigacao` 3; `Estar sudeste` 3; `Circuito do jardim` 3. Cores de blockout exageradas nos dois estados: periferia [0.55,0.55,0.70], caminho [1,1,1], pátio [1,0.90,0.70], anel [0.80,0.55,0.40]. Valores finais ficam para a Task 4.

- [ ] **Step 2: Escrever `AuroraGroundHierarchyTests`** (categoria `AuroraGround`, mesmo `LoadMap`/`Cleanup` de `AuroraTerrainV2IntegrationTests`, desabilitando input como lá). Testes e asserções:
  - `CourtIsACompleteSymmetricDiscWithOneCellRing`: para toda célula não verde, com `r` = distância do centro (x+.5, y+.5) a (0,0): `r<=6.5` ⇒ classe pátio ou anel, e anel ⇔ `r>5.5`; `r>6.5` ⇒ nem pátio nem anel; classes simétricas sob (x,y)→(-x-1,y) e (x,-y-1). A classe vem da cor mais próxima das 4 do manifesto (`tints.Before`).
  - `EntryAxisIsFourToSixCellsWideAndReachesCourt`: nas linhas y=-16, -12 e -8, as células contíguas de caminho/pátio em torno de x=0 somam 4 a 6; busca em largura de (0,-18) por células não periferia e não verdes alcança a célula (0,-6).
  - `EveryRegionConnectsToCourt`: a partir de (0,-6), a mesma busca alcança o último ponto das rotas `Jardim`, `Comercio`, `Investigacao` e `Estar sudeste`.
  - `GreenCellsStayOutOfPavedFootprints`: nenhuma célula verde (tile cujo nome não começa com `Stone_`) tem centro a distância `<= width/2` de uma polilinha de `paths` nem `<= 6.5` de (0,0); com bordas `GrassOnStoneCurbed_NN` onde `NN` é a máscara N=1 E=2 S=4 W=8 dos vizinhos verdes e `Grass_` só com os 4 vizinhos verdes.
  - `SurfaceTiersAreVisuallyDistinct`: cada classe tem ao menos uma célula e a distância euclidiana RGB entre as cores de quaisquer duas classes é `>= 0.08`.
  - `SavedSceneUsesBeforeTintsForEachClass`: `GetColor` exato do manifesto em (-28,-20) periferia, (0,-12) caminho, (0,-1) pátio, (5,0) anel; todos os tiles ainda em `/AuroraTerrainV2/Before/`; 3.072 células.

- [ ] **Step 3: Rodar e ver falhar**

Rodar PlayMode com filtro `Category=AuroraGround` (comando do Test Runner descrito na skill `unity:unity-cli`). Esperado: 6 falhas; as de cor leem a cor branca padrão.

- [ ] **Step 4: Checkpoint** (pedir autorização antes de commit)

---

### Task 2: Auxiliar de Editor e blockout aplicado

**Files:**
- Create: `AgentScripts/AuroraGroundHierarchy.cs`
- Modify: `Assets/Scenes/PlazaTerrainV2Prototype.unity` (pelo Editor, via `unity command run_script --file AgentScripts/AuroraGroundHierarchy.cs --entry AuroraGroundHierarchy.Apply`)

**Interfaces:**
- Produces:
  - `public static HashSet<Vector3Int> PavedCells()`: células de caminho e pátio dentro dos limites; centros com distância `<= width/2` da polilinha (da `fromPoint` em diante) ou `<= radius` de `center`.
  - `public static string Classify(Vector3Int cell)`: `"periphery" | "path" | "court" | "ring"`; anel quando `r > radius - ringWidth`; pátio vence caminho.
  - `public static void PaintTints(Tilemap ground, string state, HashSet<Vector3Int> green)`: para cada célula não verde, `SetTileFlags(p, TileFlags.None)` e `SetColor` com a cor da classe/estado; verdes ficam brancas.
  - `public static string Validate(string state)`, `public static string Apply()`.
- Consumes: nada de outro arquivo de AgentScripts. Também expõe `public static string Tint(string state)` (aplica as cores no estado indicado). Os testes PlayMode rodam com `unity test --mode PlayMode --filter AuroraGroundHierarchyTests` com o Editor residente parado (o runner de PlayMode não conclui num Editor batch residente).

- [ ] **Step 1: Implementar `PavedCells`, `Classify` e `PaintTints`** lendo o manifesto novo e `docs/plaza-level-design-layout.json` (pontos `x`/`y` podem vir como string; converter com `float.Parse` invariável).

- [ ] **Step 2 (ajustado): sem recorte automático de `Beds()`.** `GreenCellsStayOutOfPavedFootprints` já passa antes da implementação, porque os canteiros ficam a mais de 2 unidades das rotas. Se a revisão visual da Task 3 pedir recorte, ele entra no manifesto de canteiros em ajuste próprio.

- [ ] **Step 3 (ajustado): `Tint(state)` é chamado depois de qualquer `AuroraTerrainV2World.Paint(state)`;** `Apply()` descobre o estado pelo marcador `Presentation_*` e chama `Tint` e `Validate`.

- [ ] **Step 4: Implementar `Validate(state)`:** células pavimentadas dentro dos limites; cada célula não verde tem a cor da sua classe no estado; nenhuma célula verde pavimentada; 7 canteiros conexos. `Apply()`: `EditGuard`, guardar `Protected()`, `Paint("Before")`, `Validate`, comparar `Protected()` e geometria de colliders, marcar suja, salvar, reabrir. Ao falhar, reabrir a cena salva e relançar.

- [ ] **Step 5: Aplicar pelo Editor e rodar `Category=AuroraGround` e `Category=AuroraTerrainV2`**

Esperado: `AuroraGround` 6/6; `AuroraTerrainV2` sem falhas novas. Se `FullMapHasSevenConnectedBedsAndPavedFountain` falhar, ajustar as larguras do manifesto antes de tocar nos canteiros.

- [ ] **Step 6: Idempotência e estados.** Guardar o hash do `.unity`, rodar `Apply()` de novo e comparar (iguais). Rodar `Paint("After")`, `Validate`, `Paint("Before")` e conferir que `GetColor` voltou às cores Before nas quatro células do teste.

- [ ] **Step 7: Checkpoint** (pedir autorização antes de commit)

---

### Task 3: Portão do blockout (decisão do usuário)

**Files:**
- Create: `docs/evidence/aurora-terrain-v2/world/ground-hierarchy/blockout-overview.png`, `blockout-spawn.png`, `blockout-fountain.png`, `blockout-garden.png`, `blockout-commerce.png`

- [ ] **Step 1: Capturar** vista geral (câmera temporária, como `AuroraTerrainV2World.Capture`) e Game View 16:9 do spawn, da fonte, do jardim e do comércio (mesmo método de `AuroraTerrainV2VisualTests`).

- [ ] **Step 2: Mostrar as capturas ao usuário e parar.** Perguntar: leitura do eixo de entrada, do anel e dos canteiros; ajustes de larguras, de raio (D3, spec prevê 6–7) ou de envelopes de canteiro. Só seguir para a Task 4 com «ok». Ajustes pedidos entram no manifesto e repetem o Step 5 da Task 2; mudança de raio atualiza a spec.

---

### Task 4: Cores finais e lista de assets faltantes

**Files:**
- Modify: `docs/aurora-ground-hierarchy-layout.json` (`tints`)
- Create: `docs/aurora-ground-hierarchy-missing-assets.md`

- [ ] **Step 1: Escolher cores finais** em mosaico real (Game View) para os dois estados, com a periferia levemente escurecida, caminho sem tint e pátio/anel discretos. Critério: `SurfaceTiersAreVisuallyDistinct` passa e as quatro classes são distinguíveis sem rótulos na Game View. Reaplicar pelo `Apply()`.

- [ ] **Step 2: Avaliar bordas existentes** (`PathBorders`, `CircleBorder`, `CircleInnerBorder`, `PathStone`, `CircleCourt` em `Assets/Art/Environment/Plaza/LevelDesign`) sobre claro/escuro no tamanho real. Nenhuma entra na cena sem emenda limpa; o resultado de cada uma vai para a lista.

- [ ] **Step 3: Escrever `aurora-ground-hierarchy-missing-assets.md`:** para cada peça que faltar (caminho, anel curvo, borda caminho↔periferia, pedra mais clara/escura) tamanho de célula, estados Before/After e a razão pela qual o tint não resolve. Se o tint não distinguir as classes, parar e perguntar ao usuário antes de qualquer derivado (D1).

- [ ] **Step 4: Rodar `Category=AuroraGround`.** Esperado: 6/6. Checkpoint (pedir autorização antes de commit).

---

### Task 5: Regressão, evidências e registro

**Files:**
- Create: `docs/aurora-ground-hierarchy-evidence.md`, `docs/decisions/ADR-005-hierarquia-do-chao.md`
- Modify: `docs/specs/aurora-ground-hierarchy.md` (status e raio medido), `docs/decisions/README.md`
- Create: capturas finais em `docs/evidence/aurora-terrain-v2/world/ground-hierarchy/`

- [ ] **Step 1: Regressão completa** (EditMode e PlayMode, todas as categorias). Esperado: 17 EditMode e todas as PlayMode anteriores (50) mais 6 novos, zero falhas; Console sem erros.

- [ ] **Step 2: Estados e restauração.** `CheckStates()` com capturas Before/After; reabrir a cena em Before e sem sujeira; opções temporárias do Editor restauradas.

- [ ] **Step 3: Preservação.** `git diff --stat` mostra só os arquivos do File Structure; nenhum PNG, `.meta`, prefab, InputActions, ProjectSettings ou pacote alterado; `Protected()` igual ao baseline `protected-components.json`.

- [ ] **Step 4: Percurso nas regiões** na Game View 16:9 (spawn → fonte → jardim → comércio → recanto SO → estar SE) e capturas finais.

- [ ] **Step 5: Escrever evidências e ADR-005** (decisão: cor por célula em vez de nova camada ou arte; consequências; lista de faltantes), atualizar a spec e o índice de decisões. Registrar limites: teclado físico pendente, fase 1/3/4 fora do escopo, sem aceite visual até o usuário aprovar a Game View.

- [ ] **Step 6: Checkpoint final** (pedir autorização antes de commit; sem push nem merge).
