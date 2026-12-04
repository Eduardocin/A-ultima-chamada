# Cafeteria Visual Corrections Implementation Plan

> **For agentic workers:** Implement tasks in order, checking each result before proceeding.

**Goal:** Corrigir quatro problemas visuais observados na Cafeteria sem alterar pistas, falas ou a progressão.

**Architecture:** Ajustes locais em cena/importação de sprite; o feedback de inspeção ganha uma opção explícita com padrão atual preservado. A arte Before/After é reparada mantendo arquivos, dimensões e GUIDs. Não mudar a regra global de ordenação.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, C#, Unity Test Framework.

**Spec:** `docs/superpowers/specs/2026-11-30-cafeteria-visual-corrections.md` (aprovada pela usuária em 2026-11-30).

## Global Constraints

- Preservar alterações locais e stage da usuária; não alterar pacotes, configurações globais ou cenas alheias.
- Editar cena e importação por API do Editor, nunca YAML serializado manualmente.
- Manter arte Before/After e GUIDs; globo e baú continuam reexamináveis sem registrar pistas.
- A usuária executará os testes e compartilhará os resultados antes do aceite de Play Mode.

## Review Focus

- Atrás e à frente de ambas as samambaias: oclusão compatível com a posição dos pés.
- Interação repetida com globo e baú: cor original e mesmo diálogo, sem nova pista.
- Sprites claros em Before e After contra piso escuro: sem pixels brancos de fundo e sem apagar detalhes.
- Marta e Elias lado a lado: altura próxima, pés no chão e gatilho de interação acessível.
- Recarga da cena após salvar: referências de cena, troca Before/After e Console sem erros.

---

### Task 1: CAF-VIS-02 — inspeção sem amarelo

**Files:**
- Modify: `Assets/Scripts/Interaction/InspectableObject.cs`
- Modify: `Assets/Scenes/Cafeteria.unity` via Unity Editor
- Test: `Assets/Tests/PlayMode/CafeteriaAmbientSceneTests.cs` ou teste de cena existente mais pertinente

- [ ] Acrescentar teste que interage e reexamina globo e baú; observar falha na cor atual sem alterar o texto ou número de pistas.
- [ ] Adicionar opção serializada `tintOnInspect` com padrão `true` aos outros usos de `InspectableObject`, preservando o comportamento legado; desligá-la somente nos dois objetos da cena.
- [ ] Verificar teste e fluxo de diálogo no Editor.

### Task 2: CAF-VIS-01 — oclusão das plantas

**Files:**
- Modify: `Assets/Scenes/Cafeteria.unity` via Unity Editor
- Test: verificação de cena em Play Mode com registro das posições e ordens de renderização

- [ ] Reproduzir o cruzamento atrás e à frente da `LowerLeftFern` e da `TopLeftFern`; registrar posições dos pés e sortingOrder.
- [ ] Ajustar apenas as âncoras locais e, se a aproximação física for a causa, o colisor da base; comparar os dois lados da planta.
- [ ] Confirmar que os caminhos entre balcão, pistas e porta continuam livres.

### Task 3: CAF-VIS-04 — Dona Marta

**Files:**
- Modify: `Assets/Scenes/Cafeteria.unity` ou `Assets/Art/Characters/DonaMarta_Idle.png.meta` via Unity Editor conforme uso do sprite em outras cenas
- Test: comparação visual e interação em Play Mode

- [ ] Medir altura percebida de Elias e Marta na mesma posição e testar ajuste de escala sem alterar os quatro quadros.
- [ ] Ajustar instância ou PPU conforme referências do asset e corrigir colisor se a base não acompanhar.
- [ ] Comparar personagens lado a lado e testar diálogo.

### Task 4: CAF-VIS-03 — recortes de arte

**Files:**
- Modify: `Assets/Art/Environment/Cafeteria/{Before,After}/{AntiqueGlobe,StackedBoxes,SideCabinet,SideDesk}.png` apenas nas variantes com resíduos confirmados
- Preserve: os respectivos `.meta` e GUIDs
- Test: comparação visual em Unity Before/After

- [ ] Inspecionar cada imagem contra fundo escuro e identificar as áreas brancas residuais.
- [ ] Editar só os resíduos de fundo, mantendo geometria, transparência e detalhes intencionais; conferir pares Before/After.
- [ ] Reimportar e confirmar trocas de estado e ausência de regressões.

### Task 5: evidência e entrega

**Files:**
- Update: `docs/superpowers/specs/2026-11-30-cafeteria-visual-corrections.md` com decisões efetivas se divergirem da proposta
- Create: `docs/evidence/cafeteria-visual-corrections-2026-11-30/README.md` para resultados e limitações

- [ ] Conferir diff restrito e referências, registrar capturas e verificações manuais.
- [ ] Solicitar à usuária execução de EditMode/PlayMode pertinentes à Cafeteria; registrar os resultados recebidos.
- [ ] Não declarar aceite em Play Mode sem resultado do Editor; commit, push e merge seguem autorização correspondente.

## Complemento CAF-VIS-05/06

- Identificar `UpholsteredStool` e `ShelfCamera` na cena, e comparar os PNGs Before/After sobre fundo escuro.
- Aplicar uma única limpeza de pixels claros neutros adjacentes à transparência original, preservando RGB, dimensões e `.meta`.
- Reimportar no Editor, medir dimensões/PPU e registrar capturas no Play Mode.
- Verificar diff e Console; solicitar aceite visual da usuária.

## Complemento CAF-VIS-07/08

- Conferir em Play Mode ordens de `WorldDepthOrder` e o binding da mesinha na apresentação da Cafeteria.
- Pelo Unity Editor, adicionar o binding Before/After de `LeftSideCabinet (1)` e ancorar o globo na mesinha com prioridade local acima do tampo.
- Acrescentar teste dirigido de troca do sprite e de ordenação em Play Mode, inclusive recarga Before.
- Capturar a composição em Before/After, revisar Console e diff; solicitar aceite visual.
