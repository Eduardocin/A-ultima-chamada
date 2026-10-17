# UI01 — Cartão de memória: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** trocar o HUD de checklist ("Pistas x/y") da `PracaTeste` por um cartão de memória compacto. A frase do cartão cresce a cada pista, o progresso aparece em pedaços desenhados, o cartão se expande ao descobrir uma pista, doura quando a memória é reconstruída e se recolhe depois da entrega.

**Arquitetura:**
- Lógica de texto pura e estática (`MemoryCardText`), coberta por testes EditMode.
- Uma view MonoBehaviour (`MemoryCardView`) que ouve os eventos de `InvestigationState` e do `DialogueController` e controla o modo do cartão (oculto, compacto, expandido, recolhendo). Os timers usam `Tick(float)`, que também é chamado pelos testes.
- O estágio vem de `InvestigationNpc.SelectStage`.
- A cena é alterada pelo Editor, com um script de autoria em `AgentScripts/`.

**Stack:** Unity 6000.5.9f1, URP 2D, uGUI, TextMeshPro, Unity Test Framework (EditMode/PlayMode), C#.

**Spec:** [docs/specs/ui-01-memory-card.md](../../specs/ui-01-memory-card.md) e [ADR-005](../../decisions/ADR-005-ui-01-memory-card.md).

## Restrições globais

- Namespace `UltimaChamada.UI` para o código novo, em `Assets/Scripts/UI/`, que já entra no assembly `UltimaChamada.Runtime`.
- Identificadores em inglês; textos de interface em português.
- Nenhum dígito nem "???" gerado pela lógica do cartão ou do objetivo.
- Timers em tempo não escalado: `expandSeconds` com padrão 4 e `recoverSeconds` com padrão 3, ambos serializados.
- Canvas de referência 1920×1080 (`match` 0,5). O cartão tem no máximo 480 de largura, que é 25% da referência.
- Tamanhos de fonte mínimos, para dar ao menos 16 px de altura de linha a 720p: frase 28 e rótulo 24, em unidades de referência.
- Cores: dourado `#E0B45A`, lilás `#9D8FC4`, fundo `#181328` com alfa 0,92 e borda em repouso `#6D5F8A`.
- Limites de texto nos tooltips: fragmento com até 30 caracteres; frase reconstruída com até 100.
- Cenas e assets só mudam pelo Editor (`-executeMethod`). Nada de YAML editado à mão. Todo asset vai versionado com o `.meta`.
- Não alterar `NotificationView` nem `NotificationQueue`: o requisito S04-FEED fica intacto.
- Commits ficam só locais, na `feature/ui-memory-panel`. Nada de push sem pedido do Marcos.

## Como rodar os testes

```bash
U="/Applications/Unity/Hub/Editor/6000.5.9f1/Unity.app/Contents/MacOS/Unity"
```

**EditMode** (pode ser em batch):
```bash
"$U" -batchmode -projectPath ~/dev/jogos-digitais -runTests -testPlatform EditMode -testResults /tmp/ui01-edit.xml -logFile /tmp/ui01-edit.log
```

**PlayMode** (precisa do Editor visível, porque os testes usam `WaitForEndOfFrame`, que não roda em batch):
```bash
"$U" -projectPath ~/dev/jogos-digitais -runTests -testPlatform PlayMode -testResults /tmp/ui01-play.xml -logFile /tmp/ui01-play.log
```

**Filtro opcional:** `-testFilter <NomeDaClasse>`.

**Resultado:** a primeira linha `<test-run … result="Passed" … failed="0">` do XML.

**Depois de qualquer execução:**
- desfazer as alterações automáticas do Editor com `git restore ProjectSettings/EditorBuildSettings.asset ProjectSettings/ProjectSettings.asset` e `rm -f ProjectSettings/SceneTemplateSettings.json`;
- se `git status` mostrar mudanças em `ProjectSettings/` que não são da tarefa, desfazer também.

## Foco de revisão

1. **Pista descoberta com o cartão expandido e o diálogo aberto ao mesmo tempo.** A expansão reinicia e o destaque passa para o fragmento novo. Coberto na tarefa 3.
2. **Memória já recuperada quando a cena carrega ou o componente é reativado.** O cartão nasce oculto e não pisca. Coberto na tarefa 3.
3. **`DialogueController` não atribuído na view.** O recolhimento conta a partir do próprio evento, sem exceção. Coberto na tarefa 3.
4. **Fragmento vazio ou com espaços nas pontas.** A lógica usa o `Title` e faz trim. Coberto na tarefa 2.
5. **Pista que não pertence à memória do cartão descoberta.** Nada muda: nem expansão nem pedaços. Coberto na tarefa 3.

---

### Tarefa 1: Campos de conteúdo e objetivo sem contagem

**Arquivos:**
- Modificar: `Assets/Scripts/Investigation/ClueData.cs`, `Assets/Scripts/Investigation/MemoryData.cs`, `Assets/Scripts/Investigation/InvestigationObjective.cs`
- Teste: `Assets/Tests/EditMode/Sprint4LogicTests.cs`

**Interfaces:**
- Produz:
  - `ClueData.MemoryFragment` (string, sem trim).
  - `ClueData.Initialize(string id, string title, string description, string memoryFragment = "")`.
  - `MemoryData.ReconstructedText` (string).
  - `MemoryData.Initialize(string id, string title, string associatedNpcId, ClueData[] requiredClues, string reconstructedText = "")`.
  - `InvestigationObjective.Text(int found, int required, bool recovered)`, com a mesma assinatura e textos novos.

- [ ] **Passo 1: Atualizar os casos de teste do objetivo em `Sprint4LogicTests.ObjectiveFollowsProgress`**

```csharp
[TestCase(0, 3, false, "Objetivo: explore a praça e procure fragmentos.")]
[TestCase(2, 3, false, "Objetivo: continue procurando pistas.")]
[TestCase(3, 3, false, "Objetivo: descubra a quem pertence esta memória.")]
[TestCase(3, 3, true, "Objetivo: atravesse o portão ao sul, rumo à Cafeteria.")]
public void ObjectiveFollowsProgress(int found, int required, bool recovered, string expected)
{
    var text = InvestigationObjective.Text(found, required, recovered);
    Assert.That(text, Is.EqualTo(expected));
    Assert.That(text, Does.Not.Match(@"\d"));
    Assert.That(text, Does.Not.Contain("Caio"));
}
```

- [ ] **Passo 2: Rodar EditMode e confirmar a falha** dos casos 2 e 3.

- [ ] **Passo 3: Implementar**
  - Trocar os textos de `Partial` e `Ready` em `InvestigationObjective.Text` exatamente pelos da spec.
  - Em `ClueData`, adicionar `[SerializeField, TextArea(1, 2), Tooltip("Trecho que a pista acrescenta à frase da memória, sem pontuação final. Até 30 caracteres.")] private string memoryFragment;`.
  - Em `MemoryData`, adicionar `[SerializeField, TextArea(2, 3), Tooltip("Frase completa exibida com todas as pistas. Até 100 caracteres. Não cite o dono.")] private string reconstructedText;`.
  - Estender os dois `Initialize` com o parâmetro opcional no fim. As chamadas atuais continuam compilando.

- [ ] **Passo 4: Rodar EditMode e confirmar que passa**, com a regressão inteira verde.

- [ ] **Passo 5: Commit local**

```bash
git add Assets/Scripts/Investigation Assets/Tests/EditMode/Sprint4LogicTests.cs
git commit -m "feat(ui01): add memory text fields and drop counts from objective"
```

---

### Tarefa 2: Lógica pura do cartão (`MemoryCardText`)

**Arquivos:**
- Criar: `Assets/Scripts/UI/MemoryCardText.cs`
- Teste: `Assets/Tests/EditMode/MemoryCardTextTests.cs`

**Interfaces:**
- Consome: os campos da tarefa 1 e `InvestigationNpc.Stage`.
- Produz (classe `public static class MemoryCardText` no namespace `UltimaChamada.UI`):
  - `const string Gold = "#E0B45A";`
  - `string Fragment(ClueData clue)`: o fragmento com trim ou, se vazio, `clue.Title` com trim.
  - `string Reconstructed(MemoryData memory)`: o `ReconstructedText` com trim ou, se vazio, os fragmentos de todas as pistas exigidas juntados com `", "` e terminados em `"."`.
  - `string Phrase(InvestigationNpc.Stage stage, MemoryData memory, Func<ClueData, bool> isFound, ClueData highlight = null)`:
    - `NoClues` dá `""`;
    - `Partial` dá os fragmentos encontrados na ordem de `RequiredClues`, cada um seguido de `"…"` e separados por `" "`; o fragmento igual a `highlight` vem envolvido em `<color=#E0B45A>…</color>`;
    - `Ready` e `Recovered` dão `Reconstructed(memory)`.
  - `string Kicker(InvestigationNpc.Stage stage, MemoryData memory)`:
    - `Partial`: `"Memória fragmentada"`;
    - `Ready`: `"Memória reconstruída"`;
    - `Recovered`: `"Memória recuperada · " + memory.Title`;
    - `NoClues`: `""`.

- [ ] **Passo 1: Escrever os testes que falham** em `MemoryCardTextTests`. A memória de teste tem as pistas `a`, `b` e `c`, com os fragmentos "Uma praça", "duas pessoas" e "alguém esperando".
  - `PartialJoinsFoundFragmentsInRequiredOrder`: descobrindo c e depois a, o resultado é `"Uma praça… alguém esperando…"`.
  - `NoCluesIsEmpty`: o resultado é `""`.
  - `ReadyAndRecoveredUseReconstructedText`: com `reconstructedText = "Uma praça. Duas pessoas."`, os dois estágios devolvem esse texto.
  - `EmptyFragmentFallsBackToTitle`: um fragmento `"  "` com título "Fotografia" vira `"Fotografia"`.
  - `EmptyReconstructedJoinsAllFragments`: o resultado é `"Uma praça, duas pessoas, alguém esperando."`.
  - `HighlightWrapsOnlyTheNewFragment`: com a e b encontradas e `highlight = b`, o resultado é `"Uma praça… <color=#E0B45A>duas pessoas…</color>"`.
  - `NeverEmitsDigitsOrQuestionMarks`: em todos os estágios, com conteúdo sem números, o resultado `Does.Not.Match(@"\d|\?\?\?")`.
  - `KickerRevealsTitleOnlyAfterRecovery`: em `Ready`, o rótulo não contém `"Amizade"`; em `Recovered`, é `"Memória recuperada · Amizade"`.

- [ ] **Passo 2: Rodar EditMode** com `-testFilter MemoryCardTextTests`. Esperado: falha de compilação ou nos testes.

- [ ] **Passo 3: Implementar `MemoryCardText`.**
  - **Contribuição do Marcos:** o corpo de `Phrase`, umas 8 a 10 linhas. Ele decide como montar o texto a partir dos fragmentos encontrados, o separador e onde entra a tag de cor.
  - O implementador cria o arquivo com as outras funções prontas e um `// TODO(Marcos)` em `Phrase`, e entrega a função ao Marcos antes de seguir.

- [ ] **Passo 4: Rodar EditMode e confirmar que passa.**

- [ ] **Passo 5: Commit local**

```bash
git add Assets/Scripts/UI/MemoryCardText.cs* Assets/Tests/EditMode/MemoryCardTextTests.cs*
git commit -m "feat(ui01): add pure memory card text composition"
```

---

### Tarefa 3: View do cartão e do objetivo

**Arquivos:**
- Criar: `Assets/Scripts/UI/MemoryCardView.cs`, `Assets/Scripts/UI/ObjectiveView.cs`
- Teste: `Assets/Tests/PlayMode/MemoryCardViewTests.cs`, que monta em código um Canvas temporário com `InvestigationState`, `DialogueController` e a view, sem depender da `PracaTeste`.

**Interfaces:**
- Consome: `MemoryCardText` (tarefa 2), `InvestigationState.ClueDiscovered`/`MemoryRecovered`/`Changed`, `DialogueController.OpenChanged` e `IsOpen`.
- Produz `public sealed class MemoryCardView : MonoBehaviour`, com campos serializados:
  - `state`, `memory`, `dialogueController` (opcional);
  - `contentRoot` (GameObject), `frame` (Image), `kickerLabel`, `phraseLabel` (TMP_Text);
  - `pieces` (`Image[]`), `expandSeconds = 4f`, `recoverSeconds = 3f`.

  API para testes e setup:
  - `public enum Mode { Hidden, Compact, Expanded, Recovering }`;
  - `public Mode CurrentMode`, `public string Phrase` (texto atual do `phraseLabel`), `public int FilledPieces`, `public bool IsGolden`;
  - `public void Tick(float unscaledDelta)`, chamado por `Update` com `Time.unscaledDeltaTime`;
  - `public void Configure(InvestigationState state, MemoryData memory, DialogueController dialogue, GameObject contentRoot, Image frame, TMP_Text kicker, TMP_Text phrase, Image[] pieces)`, usado pelos testes e pelo setup, para não precisar de reflection.
- Produz `public sealed class ObjectiveView : MonoBehaviour`, com campos `state`, `memory` e `label`. Atualiza `label.text = InvestigationObjective.Text(...)` em `OnEnable` e em `Changed`. Também tem `Configure(state, memory, label)`.

**Comportamento que os testes fixam:**
- **Compacto:** frase em uma linha, com `textWrappingMode = NoWrap` e `overflowMode = Ellipsis`.
- **Expandido:** quebra de linha normal, até 3 linhas (`maxVisibleLines = 3`).
- **`IsGolden`:** borda e pedaços dourados nos estágios Ready e Recovering.
- **Pedaços:** pistas encontradas em lilás preenchido; as demais com alfa 0,25.

- [ ] **Passo 1: Escrever os testes PlayMode que falham.** Cada teste chama `Tick` manualmente, sem esperar segundos reais.
  - `HiddenUntilFirstRequiredClue`: o modo é `Hidden` e `FilledPieces == 0`.
  - `FirstClueExpandsThenCollapses`: depois de `DiscoverClue(a)`, o modo é `Expanded` e a frase contém `<color=#E0B45A>`; depois de `Tick(4.01f)`, o modo é `Compact`.
  - `SecondClueRestartsExpansionAndMovesHighlight`: depois de a e de `Tick(3f)`, descobrir b deixa o modo `Expanded`, com o destaque em "duas pessoas"; depois de `Tick(3f)`, continua `Expanded`.
  - `UnrelatedClueChangesNothing`: uma pista fora de `RequiredClues` mantém o modo `Hidden` e os pedaços zerados.
  - `CompletingTheMemoryExpandsGoldenWithoutHighlight`: com as 3 pistas, o modo é `Expanded`, `IsGolden` é verdadeiro, a frase é igual a `Reconstructed(memory)` e não contém `<color`.
  - `RecoveryWaitsForDialogueToClose`: com o diálogo aberto, `TryReconstruct` leva ao modo `Recovering`; `Tick(10f)` mantém `Recovering`; fechar o diálogo e chamar `Tick(3.01f)` leva a `Hidden`.
  - `RecoveryWithoutDialogueCountsFromEvent`: com `dialogue = null`, depois de recuperar, `Tick(3.01f)` leva a `Hidden`.
  - `AlreadyRecoveredStartsHidden`: recuperar e depois ativar a view mantém o modo `Hidden`, inclusive depois de `Tick(5f)`.
  - `ObjectiveViewHasNoDigits`: em cada etapa, o texto não contém dígitos.

- [ ] **Passo 2: Rodar PlayMode** com `-testFilter MemoryCardViewTests`. Esperado: falha.

- [ ] **Passo 3: Implementar `MemoryCardView` e `ObjectiveView`.**
  - **Estágio:** `InvestigationNpc.SelectStage(state.CountFound(memory), memory.RequiredClues.Count, state.IsRecovered(memory))`.
  - **Em `ClueDiscovered`:** ignorar pistas fora de `RequiredClues`; expandir com `highlight` igual à pista; reiniciar o timer.
  - **Em `MemoryRecovered`:** ignorar se for outra memória; ir para `Recovering`. A contagem começa no evento quando `dialogueController` é nulo ou o diálogo está fechado; caso contrário, começa em `OpenChanged(false)`.
  - **`OnEnable`:** se já recuperada, `Hidden`; se `NoClues`, `Hidden`; senão `Compact`.
  - **`OnDisable`:** cancelar as inscrições nos eventos.

- [ ] **Passo 4: Rodar PlayMode e confirmar que passa.**

- [ ] **Passo 5: Commit local**

```bash
git add Assets/Scripts/UI/MemoryCardView.cs* Assets/Scripts/UI/ObjectiveView.cs* Assets/Tests/PlayMode/MemoryCardViewTests.cs*
git commit -m "feat(ui01): add memory card and objective views"
```

---

### Tarefa 4: Conteúdo provisório, cena e remoção do HUD antigo

**Arquivos:**
- Criar: `AgentScripts/MemoryCardSetup.cs`, com dois métodos estáticos `void`:
  - `CreateContent()`, para os textos provisórios;
  - `BuildScene()`, que abre a `PracaTeste`, remove `FoundationUI/InvestigationHud`, cria `FoundationUI/MemoryCard` e `FoundationUI/Objective`, liga as referências por `Configure` e salva a cena.
- Modificar:
  - `AgentScripts/PlazaSetup.cs` (`BuildUi`) e `AgentScripts/InvestigationSetup.cs` (`BuildHud`): deixam de criar `InvestigationHudView` e passam a chamar `MemoryCardSetup.BuildCardUi(...)`;
  - os assets `Clue_fragment`, `Clue_note`, `Clue_photo` e `Memory_friendship`;
  - `Assets/Scenes/PracaTeste.unity`.
- Apagar: `Assets/Scripts/Investigation/InvestigationHudView.cs` e o `.meta`.
- Testes:
  - `Assets/Tests/EditMode/InvestigationStateTests.cs`: remover `HudShowsOnlyDiscoveredTitles`, já coberto pela tarefa 2;
  - `Assets/Tests/PlayMode/InvestigationFlowTests.cs`: trocar `Hud()` por `Card()` e `Objective()`.

**Layout (referência 1920×1080):**
- **`MemoryCard`:** âncora no canto superior direito, posição (-24, -24), largura 480.
  - Altura 96 no modo compacto e 200 no expandido. A view ajusta `sizeDelta.y` no modo.
  - Fundo `#181328` com alfa 0,92.
- **`Objective`:** âncora no canto superior esquerdo, posição (24, -24), tamanho 640×56, fonte 28.
- **`Notification`:** continua centralizada, sem sobrepor os outros dois elementos.

**Textos provisórios:** os da spec UI01-DATA. Fragmentos: carta "Uma praça", bilhete "duas pessoas", foto "alguém esperando". Reconstruída: "Uma praça. Duas pessoas. Alguém que sempre esperava pelo outro."

**Pedaços:** um `Image` de 28×20 por pista exigida, lado a lado, à esquerda do rótulo.

**Como executar o setup:** o assembly do Unity não compila `AgentScripts/`. Então:
1. Copiar `AgentScripts/MemoryCardSetup.cs` para `Assets/Editor/_AgentTemp/`.
2. Rodar em batch, uma vez para cada método:
   ```bash
   "$U" -batchmode -projectPath ~/dev/jogos-digitais -executeMethod MemoryCardSetup.CreateContent -quit -logFile /tmp/ui01-setup.log
   ```
   e o mesmo com `BuildScene`.
3. Apagar `Assets/Editor/_AgentTemp` e o `.meta` dela.
4. Confirmar no log que não há `error`.

- [ ] **Passo 1: Reescrever as asserções do `InvestigationFlowTests` (falham).**
  - Helpers:
    - `Card()` devolve o único `MemoryCardView` da cena;
    - `Objective()` devolve o texto do `TMP_Text` filho de `Objective`.
  - Asserções:
    - **Início:** modo `Hidden`; objetivo "explore a praça".
    - **Depois da carta:** modo `Expanded` e `FilledPieces == 1`.
    - **Depois do banco:** `FilledPieces == 2`; o objetivo é exatamente "Objetivo: continue procurando pistas.".
    - **Depois da foto:** `IsGolden`; o objetivo é "Objetivo: descubra a quem pertence esta memória.".
    - **Depois de fechar o diálogo com o Caio** e chamar `Card().Tick(3.01f)`: modo `Hidden`; objetivo "portão ao sul".
    - **Em todas as etapas:** nenhum texto de UI da cena casa com `@"Pistas \d"` ou `"???"`.

- [ ] **Passo 2: Rodar PlayMode** com `-testFilter InvestigationFlowTests`. Esperado: falha, porque `MemoryCard` ainda não existe na cena.

- [ ] **Passo 3: Escrever `MemoryCardSetup`, atualizar os dois setups, rodar o setup** pelo procedimento acima e apagar `InvestigationHudView` e o teste de HUD.

- [ ] **Passo 4: Rodar a regressão completa,** EditMode e PlayMode, sem filtro. Esperado: tudo verde; `git status` sem mudanças inesperadas.

- [ ] **Passo 5: Commit local**

```bash
git add AgentScripts Assets/ScriptableObjects/Investigation Assets/Scenes/PracaTeste.unity Assets/Scripts/Investigation Assets/Tests
git commit -m "feat(ui01): replace checklist HUD with memory card in PracaTeste"
```

---

### Tarefa 5: Evidências e validação do Marcos

**Arquivos:**
- Criar: `docs/sprints/ui-01-progress.md` (tabela requisito → entrega → verificação, no formato de `sprint-04-progress.md`) e capturas em `docs/sprints/evidence/ui-01/`.
- Modificar: `README.md`, na seção "Cena de teste PracaTeste", trocando a menção ao HUD pelo cartão.

- [ ] **Passo 1:** gerar capturas a 1280×720 e 1920×1080 dos quatro momentos: compacto, expandido, reconstruído e depois da entrega.
  - Usar o Game View com resolução fixa, ou `ScreenCapture.CaptureScreenshot` num teste PlayMode marcado `[Explicit]`.
  - Conferir que o cartão compacto tem no máximo 25% da largura e que o texto fica legível.
- [ ] **Passo 2:** o Marcos joga a `PracaTeste` no Editor: carta, banco, foto e Caio. Ele confere cada estágio e anota o que ajustar.
- [ ] **Passo 3:** registrar no `ui-01-progress.md`:
  - os resultados (X/X EditMode e Y/Y PlayMode);
  - as limitações: arte provisória, fonte padrão do TMP, textos provisórios para o Theo.
- [ ] **Passo 4: Commit local**

```bash
git add docs README.md
git commit -m "docs(ui01): record memory card evidence"
```

O PR só é aberto quando o Marcos pedir. O texto do PR deve avisar a Iasmin sobre `ClueData`, `MemoryData` e `InvestigationObjective`, e o Theo sobre os textos provisórios nos assets.
