# UI04 — Identidade Visual 9-Slice, Tema Before/After, Micro-Animações e Quadro de Memórias

Data: 2026-11-19. Status: **aprovada pelo usuário em 2026-11-19** (após revisão independente de construtibilidade).

---

## 1. Intenção e porquê

Elevar a interface atual de *Última Chamada* — hoje composta por retângulos pretos lisos (`#06090E`) — para uma interface coesa, poética e legível baseada na proposta do pacote `UltimaChamada_Canvas_uGUI_Unity`, adaptada à arquitetura desacoplada do projeto, à [ADR-011](../../decisions/ADR-011-pr8-conflict-resolution.md) e ao arco visual de Aurora (**Before** melancólico roxo/lavanda → **After** restaurado dourado).

O jogador ganha:
- leitura imediata da hierarquia de informação (Objetivo + Área/Controles, Toast de descoberta, Botão/Quadro de Memórias, Checklist compacto da área, Prompt `E`, Diálogo com typewriter);
- micro-animações calmas e responsivas sem poluição visual e sem dependências externas;
- bordas e acentos do HUD que acompanham a restauração da área (**roxo/lavanda** no Before → **dourado quente** no After);
- acesso por teclado (`M` / `Esc`) ao Quadro de Memórias sem conflitar com diálogo, movimento, interação ou menu de pausa.

---

## 2. Fatos verificados no repositório

- **Base técnica:** Unity `6000.5.9f1`, URP 2D, Input System, uGUI, TextMeshPro e Unity Test Framework. Sem bibliotecas externas de tweening.
- **Assembly e convenções:** runtime em `Assets/Scripts/` sob `UltimaChamada.Runtime.asmdef` (`rootNamespace: "UltimaChamada"`); ferramentas de Editor em `Assets/Editor/` (`UltimaChamada.EditorTools`).
- **Views existentes e testadas:**
  - `DialogueView` (`Assets/Scripts/UI/DialogueView.cs`): assina `DialogueController`, possui typewriter (`DialogueReveal`) com `TryCompletePresentation`; `DialoguePresentationTests` exige `contentRoot.activeSelf == true` imediatamente ao abrir e `false` imediatamente ao fechar.
  - `InteractionPromptView` (`Assets/Scripts/UI/InteractionPromptView.cs`): chamado por `PlayerInteraction`; `InteractionPresentationTests` exige `label.text == "E — {text}"` e `contentRoot.activeSelf` imediato ao exibir/ocultar.
  - `InvestigationHudView` (`Assets/Scripts/Investigation/InvestigationHudView.cs`): assina `InvestigationState.Changed`; hoje tem `"Objetivo: mostre as pistas ao Caio."` fixo em código no estágio `Ready` (bug conhecido na Cafeteria e na Torre).
  - `NotificationView` (`Assets/Scripts/Investigation/NotificationView.cs`): fila `NotificationQueue` para pista, fragmento e memória recuperada.
  - `PauseMenu` (`Assets/Scripts/UI/PauseMenu.cs`): ouve `Cancel` (`Esc`), pausa quando diálogo não está aberto, usa `InputSystem.onAfterUpdate` ao retomar para não vazar `E`.
- **Fonte TMP atual:** `LiberationSans SDF.asset` e `LiberationSans SDF - Fallback.asset` **não possuem** os glifos Unicode `◇` (U+25C7), `✦` (U+2726), `▼` (U+25BC) nem `✓` (U+2713); usá-los como texto renderizaria caixas `□`.
- **Contratos de testes existentes verificados:**
  - `TowerVisualRevisionSceneTests` percorre **todos** os campos `SerializedPropertyType.ObjectReference` visíveis de `DialogueView`, `InteractionPromptView`, `InvestigationHudView` e `NotificationView` em `Tower.unity` e exige `Is.Not.Null`.
  - `InvestigationFlowTests` busca o único `TMP_Text` filho direto de `"InvestigationHud"` (e exige textos de objetivo na `PracaTeste`) e o único `TMP_Text` filho direto de `"Notification"`.
  - `MemoryCardViewTests.ObjectiveViewHasNoDigits` exige que `ObjectiveView` e `InvestigationObjective.Text` permaneçam sem dígitos.
- **Estado de memórias:** `InvestigationState` é local por cena (1 memória por cena até a sessão entre áreas ser implementada). A [ADR-011](../../decisions/ADR-011-pr8-conflict-resolution.md) preserva o checklist das 3 pistas visível nas cenas da Praça.
- **Ambiente de execução:** a CLI `unity` não está no PATH neste ambiente; portanto, nenhuma cena `.unity` ou `.prefab` será editada em YAML manual. A aplicação nas cenas ocorre via ferramenta de Editor idempotente (`Ferramentas > Ultima Chamada > ...`) com suporte a `Undo`.

---

## 3. Abordagens consideradas

1. **Opção A — Híbrida adaptada + tema dinâmico Before/After + micro-animações (Escolhida pelo usuário):**
   - Mantém todas as views desacopladas existentes (`DialogueView`, `InteractionPromptView`, `InvestigationHudView`, `NotificationView`, `PauseMenu`), adiciona o revestimento 9-slice em camadas separadas (preenchimento + borda tintável), ícones em sprite, tema reativo Before/After, micro-animações em `Time.unscaledDeltaTime`, `MemoryJournalView` (mouse + `[M]` + `Esc`) e ferramenta de Editor para aplicar nas cenas sem quebrar referências nem testes.
   - *Trade-off:* um pouco mais de componentes pequenos e bem focados em vez de um script único, mas garante zero regressão nos testes da fundação/UI02/UI03 e respeita a ADR-011.
2. **Opção B — Apenas revestimento visual (skin 9-slice) sem Quadro de Memórias:**
   - Menor escopo imediato, porém não entrega o botão/modal de 3 memórias nem o atalho `[M]`.
3. **Opção C — Layout minimalista fiel ao pacote (removendo o checklist da tela):**
   - Tela mais limpa, porém revogaria a ADR-011 aprovada e quebraria asserções existentes do checklist na tela.

---

## 4. Decisões aprovadas pelo usuário vs. propostas do agente

### Decisões aprovadas nesta sessão
- Adotar a **Opção A** com as micro-animações e melhorias propostas.
- **Bordas acompanhando Before/After:** roxo/lavanda no estado Before e dourado quente no estado After (quando a memória da área é recuperada).

### Escolhas técnicas propostas pelo agente (para confirmação na aprovação deste doc)
- **Componentes companheiros de animação (zero novos `ObjectReference` nas views existentes):** em vez de adicionar campos `ObjectReference` opcionais diretamente em `DialogueView`, `InteractionPromptView`, `InvestigationHudView` ou `NotificationView` (o que quebraria `TowerVisualRevisionSceneTests` enquanto `Tower.unity` não for regenerada ou se o retrato ficar nulo), as referências de animação/estilo/retrato/borda ficam em componentes companheiros dedicados (`InteractionPromptAnimator`, `DialoguePanelAnimator`, `NotificationAnimator`, `UiThemePaletteController`). As views existentes ganham apenas eventos/propriedades/strings não-referência leves quando necessário.
- **Separação de sprites 9-slice (`UC_PanelFill.png` + `UC_PanelBorder.png`):** em vez de gravar a cor da borda na mesma textura do fundo, gerar um sprite 9-slice de preenchimento arredondado branco (tintado com `#251E31` / `#1D1929`) e um sprite 9-slice somente da borda de 3 px em branco (como `Image` filho esticado, `raycastTarget = false`). Assim o tema tintará **apenas a borda** entre roxo/lavanda e dourado sem alterar a cor escura do fundo.
- **Atalho `[M]` sem alterar `FoundationControls.inputactions`:** `MemoryJournalView` aceita um `InputActionReference` opcional para alternar o quadro e, quando nulo, cria um `InputAction` local vinculado a `<Keyboard>/m` (ativo somente enquanto o componente está habilitado). Evita alterar o asset de controles usado por testes de fundação.
- **Compatibilidade retroativa de hierarquia, `activeSelf` e textos em testes existentes:**
  - `InteractionPromptView` expõe `bool StripKeyPrefix` (padrão `false`, preservando `"E — {text}"` nos testes existentes; `InteractionPromptAnimator` liga `StripKeyPrefix = true` quando exibe o badge `[E]` separado).
  - `DialogueView` e `InteractionPromptView` mantêm `contentRoot.SetActive(true/false)` imediato em `Show`/`Hide` (animando entrada via `CanvasGroup` + deslocamento de `RectTransform` nos animadores companheiros).
  - Dentro de `"InvestigationHud"` e `"Notification"`, preserva-se **exatamente um** filho `TMP_Text` direto (bordas/ícones usam `Image`), e o preset da `PracaTeste` mantém `showObjectiveLine = true` no `InvestigationHudView` para manter `InvestigationFlowTests` 100% verde sem editar o teste; em `PlazaTerrainV2Prototype`, `Cafeteria` e `Tower`, `showObjectiveLine = false` evita duplicar o objetivo nos dois cantos.
  - No `MemoryJournalView`, pistas descobertas usam `[x] Título` / `[ ] ???` (100% ASCII presente no `LiberationSans SDF`, sem `✓` ausente).
  - `ObjectiveView` e `InvestigationObjective.Text` permanecem inalterados (sem dígitos, preservando `MemoryCardViewTests`); o banner superior esquerdo é um componente próprio `ObjectiveBannerView` com overrides configuráveis por área (`undiscoveredObjective`, `readyObjective`, `recoveredObjective`) e contagem parcial `(found/required)` no estilo da ADR-011.
- **Estado das 3 memórias antes da sessão multi-área:** `MemoryJournalView` aceita uma lista serializada de slots (`MemoryData[]`, padrão 3: Amizade, Música, Final) e consulta o `InvestigationState` da cena (mais rótulo de área por slot). A memória da cena atual mostra estado real + lista das pistas da área (ou `ReconstructedText` quando recuperada); memórias não presentes no estado local aparecem como "Não descoberta" / "Bloqueada" até que a sessão multi-área (`AREA-03`) seja integrada.

---

## 5. Objetivos, não-objetivos e anti-objetivos

### Objetivos
- Estética coesa em 9-slice + ícones em sprite (sem glifos quebrados `□`).
- Transição visual suave de bordas e acentos do HUD entre Before (roxo/lavanda) e After (dourado).
- Micro-animações sutis e independentes de `Time.timeScale` (`Time.unscaledDeltaTime`), determinísticas e testáveis por método `Tick(float)`.
- Quadro de Memórias funcional (clique + `[M]` + `Esc` + clique fora), com travamento de movimento/interação e prioridade sobre o `PauseMenu`.
- Correção do texto de objetivo fixo `"Caio"` na Cafeteria e na Torre.
- Ferramenta de Editor idempotente (Unity `6000.5.9f1`) aplicável às cenas de gameplay sem editar YAML manualmente.

### Não-objetivos (fora deste escopo)
- Persistência de estado ou transição entre cenas (escopo da spec `2026-11-13-area-transitions-design.md`).
- Substituição da fonte TMP (`LiberationSans SDF`) por fonte definitiva (Sprint 6).
- Arte definitiva de retratos dos NPCs (aqui entra apenas o slot opcional `portraitImage`, oculto quando vazio).
- Áudio de UI novo (cliques de abertura do quadro, etc.) ou alterações em `AudioManager`.
- Remoção do `MemoryCardView` (continua no projeto como opt-in, conforme ADR-011).

### Anti-objetivos
- Quebrar qualquer teste existente (EditMode/PlayMode) ou exigir alteração em `Foundation.unity` para passar.
- Abrir `PauseMenu` no mesmo `Esc` que fecha o Quadro de Memórias ou vazar `E` no fechamento.
- Deixar o jogador andar ou interagir com o mundo enquanto o Quadro de Memórias está aberto.
- Renderizar quadrados `□` por glifos ausentes na fonte TMP.

---

## 6. Requisitos e critérios de aceite

### UI04-SKIN — Sprites 9-slice e ícones procedurais
- Gerados pelo Editor em `Assets/Art/UI/Generated/`:
  - `UC_PanelFill.png` (64×64, borda 9-slice `15,15,15,15`, filtro `Point`, sem compressão, branco com cantos arredondados raio 12 px).
  - `UC_PanelBorder.png` (64×64, borda 9-slice `15,15,15,15`, anel externo de 3 px branco puro, interior e exterior transparentes).
  - `UC_IconDiamond.png`, `UC_IconStar.png`, `UC_IconArrowDown.png` (32×32, brancos sobre fundo transparente, prontos para tint dinâmico).
- Paleta base:
  - Fundo de painel: `#251E31` α241 (`0.945`); fundo de prompt/toast/slot: `#1D1929` α244 (`0.957`).
  - Texto primário: `#EDE7F2`; texto secundário: `#BEACC9`.
  - **Before:** borda de painel `#735B86`, borda de destaque/prompt `#A37EB1`, acento `#C7A0DC`.
  - **After:** borda de painel `#A6844E`, borda de destaque/prompt `#E0B45A`, acento `#E0B45A`.

*Aceite:* sprites gerados com `TextureImporterType.Sprite`, `spriteBorder = (15,15,15,15)` nos 9-slice; nenhum texto usa `◇`, `✦`, `▼` ou `✓`.

### UI04-THEME — Tema reativo Before → After nas bordas e acentos
- Novo componente `UiThemePaletteController` em `Assets/Scripts/UI/` (namespace `UltimaChamada.UI`) + lógica pura `UiMotion` / `UiThemePalette` para interpolação.
- Assina `InvestigationState.MemoryRecovered` (e `Changed`) observando o `MemoryData` da área.
- Mantém listas explícitas (serializadas no Inspector) de:
  - `panelBorders` (`Graphic[]`): interpolam `#735B86` ↔ `#A6844E`;
  - `highlightBorders` (`Graphic[]`): interpolam `#A37EB1` ↔ `#E0B45A`;
  - `accentGraphics` (`Graphic[]` — ícones, nome do falante, índices dos slots): interpolam `#C7A0DC` ↔ `#E0B45A`.
- Duração configurável (`transitionSeconds`, padrão `0.7f`, tempo não escalado; `0` aplica instantaneamente).
- Ao habilitar (`OnEnable`), aplica imediatamente o estado atual (`After` se já recuperada, `Before` caso contrário) sem flicker.

*Aceite:* EditMode valida interpolação (t=0, t=0.5, t=1, duração 0) e cores exatas Before/After; PlayMode confirma estado inicial Before, transição suave ao recuperar memória, e inicialização imediata em After quando já recuperada.

### UI04-PROMPT — Prompt `E` adaptativo e animado
- `InteractionPromptView` recebe apenas membros não-referência: `public bool StripKeyPrefix { get; set; }` (padrão `false`) e eventos `event Action<string> Shown` / `event Action Hidden` — **nenhum** novo campo `ObjectReference` serializado.
- Novo componente companheiro `InteractionPromptAnimator` em `Assets/Scripts/UI/` referencia `InteractionPromptView`, `CanvasGroup`, `RectTransform` de entrada, `GameObject keyBadgeRoot`, `RectTransform keyBadgeRect` e parâmetros de animação (entrada `0.14f`, deslocamento `-8f`, escala `0.95f → 1f`, pulsação suave em repouso).
- Sem `InteractionPromptAnimator` (ou sem `keyBadgeRoot`): `InteractionPromptView` preserva `"E — {text}"`. Com `InteractionPromptAnimator` + `keyBadgeRoot`: `StripKeyPrefix = true`, exibindo texto limpo ao lado da keycap `[E]` em layout adaptativo (`HorizontalLayoutGroup` + `ContentSizeFitter`).
- Método público `PulseConfirm()` no `InteractionPromptAnimator` (acionável ao interagir) faz micro-escala `0.85 → 1.0` na keycap.
- `contentRoot.SetActive(true/false)` permanece imediato em `Show`/`Hide`.

*Aceite:* testes existentes de `InteractionPresentationTests` e `TowerVisualRevisionSceneTests` seguem verdes; novos testes verificam modo `keyBadgeRoot`, avanço da animação de entrada em `Tick(unscaledDelta)` e segurança com referências opcionais nulas.

### UI04-DIALOGUE — Diálogo com entrada suave, seta condicional e retrato opcional
- `DialogueView` mantém sua superfície serializada intacta (**nenhum** novo campo `ObjectReference`).
- Novo componente companheiro `DialoguePanelAnimator` em `Assets/Scripts/UI/` referencia `DialogueController`, `DialogueView`, `CanvasGroup`, `RectTransform` de entrada (fade `0 → 1` + slide `+18 px → 0` em `0.18f` não escalados apenas ao abrir a sessão, sem repetir slide na troca de linhas), `GameObject continueIndicator` / `RectTransform` da seta `▼` em sprite (**oculto enquanto `DialogueView.IsRevealing == true`**, visível com *bobbing* vertical suave de `3 px` após terminar a revelação), e `UnityEngine.UI.Image portraitImage` + `GameObject portraitContainer` (oculto automaticamente quando `portraitImage.sprite == null`).
- Preserva integralmente `DialogueReveal`, `TryCompletePresentation` e `contentRoot.SetActive(true/false)` imediato.

*Aceite:* `DialoguePresentationTests`, `DialogueRevealPresentationTests` e `TowerVisualRevisionSceneTests` seguem verdes; novos testes verificam seta oculta durante revelação e visível após `CompleteReveal()`, slide apenas na abertura da sessão, e retrato oculto quando sem sprite.

### UI04-TOAST — Notificação animada e destaque dourado na recuperação
- `NotificationView` expõe propriedade/evento somente-leitura (`NotificationKind CurrentKind` e `event Action<NotificationKind, string> MessageChanged`, onde `NotificationKind` é `None`, `Clue`, `Fragment`, `MemoryRecovered`) — **nenhum** novo campo `ObjectReference` serializado.
- Novo componente companheiro `NotificationAnimator` em `Assets/Scripts/UI/` referencia `NotificationView`, `CanvasGroup`, `RectTransform` de entrada (slide `-14 px → 0` + fade-in `0.2f`, fade-out `0.25f` ao final da mensagem) e `UnityEngine.UI.Image borderImage` / `TMPro.TMP_Text` para aplicar destaque dourado (`#E0B45A`) quando `CurrentKind == MemoryRecovered` (retornando à cor padrão nas mensagens de pista/fragmento).
- Layout com `HorizontalLayoutGroup` + `ContentSizeFitter` preservando apenas um filho `TMP_Text` direto sob `"Notification"`.

*Aceite:* EditMode/PlayMode verificam `NotificationKind` (pista vs. fragmento vs. memória recuperada), aplicação da cor dourada somente na recuperação, compatibilidade com `TowerVisualRevisionSceneTests` e `InvestigationFlowTests`, e comportamento seguro sem referências opcionais.

### UI04-HUD — Objetivo por área, controles discretos e checklist compacto
- **Correção em `InvestigationHudView`:** adicionar campos não-referência `[SerializeField] private string readyObjective;` (padrão vazio preserva `"Objetivo: mostre as pistas ao Caio."` na Praça; Cafeteria configura `"Objetivo: mostre as pistas à Dona Marta."` e Torre `"Objetivo: mostre as pistas à Helena."`) e `[SerializeField] private bool showObjectiveLine = true;`.
- **Novo `ObjectiveBannerView` em `Assets/Scripts/UI/`:** exibe o objetivo atual no canto superior esquerdo sem alterar `ObjectiveView` nem `InvestigationObjective.Text` (preservando `MemoryCardViewTests`). Aceita overrides configuráveis por área: `undiscoveredObjective` (ex.: `"Explore a cafeteria e procure fragmentos."`, `"Explore a torre e procure fragmentos."`), `readyObjective` e `recoveredObjective`, mantendo contagem parcial `(found/required)` no estágio `Partial` (alinhado à ADR-011), subtítulo estático de área/controles (`"Praça de Aurora · WASD mover · Esc pausa"`), e animação de crossfade (`0.15f`) + pulso no `RectTransform` do ícone `◇` sempre que o texto mudar.
- **Checklist compacto (ADR-011):** `InvestigationHudView` continua no canto superior direito (logo abaixo do botão `Memórias 0/3`), estilizado no novo painel 9-slice, preservando um único filho `TMP_Text` direto sob `"InvestigationHud"`. O preset da `PracaTeste` mantém `showObjectiveLine = true` (compatível com `InvestigationFlowTests`); `PlazaTerrainV2Prototype`, `Cafeteria` e `Tower` usam `showObjectiveLine = false`.

*Aceite:* EditMode valida `InvestigationHudView.Format(...)` com e sem `readyObjective` e `showObjectiveLine`, e `ObjectiveBannerView.FormatObjective(...)` para Praça/Cafeteria/Torre; PlayMode valida crossfade/pulso ao mudar objetivo.

### UI04-JOURNAL — Botão e Quadro de Memórias (mouse + `[M]` + `Esc` + bloqueio)
- Novo componente `MemoryJournalView` em `Assets/Scripts/UI/`:
  - **Botão no HUD (`MemoryCounterButton`):** ícone estrela `✦` (sprite) + texto `"Memórias X/Y"` + badge `[M]`. Faz *pop* sutil (`1.0 → 1.1 → 1.0`, `0.32f`) ao recuperar memória.
  - **Modal (`MemoryOverlay` + `MemoryJournal`):** abre ao clicar no botão ou apertar `M` (quando diálogo e pausa **não** estão abertos); fecha ao clicar no `X`, clicar no fundo escurecido (`dim`), apertar `M` ou apertar `Esc`.
  - **Animação:** fade do fundo (`0.16f`) + card subindo `10 px` com escala `0.95 → 1.0` (`0.18f`), usando `Time.unscaledDeltaTime`.
  - **Bloqueio de gameplay:** enquanto `IsOpen == true`, desabilita os `Behaviour[] disabledWhileOpen` (ex.: `FoundationInputRouter` e `PlayerInteraction`, restaurando exatamente o estado anterior ao fechar — mesmo padrão seguro do `PauseMenu`), impede abertura durante diálogo ou pausa, e usa `InputSystem.onAfterUpdate` ao fechar via `Esc`/`M` para não vazar `E` nem abrir `PauseMenu` no mesmo frame.
  - **Integração com `PauseMenu`:** `PauseMenu` recebe campo serializado opcional `MemoryJournalView memoryJournal`; se `memoryJournal != null && memoryJournal.IsOpen`, `Esc` não abre a pausa.
  - **Conteúdo dos slots:** lista configurável de 3 entradas (`MemoryData memory`, `string fallbackTitle`, `string areaLabel`). Para a memória da cena atual (ou qualquer memória rastreada no `InvestigationState`), exibe status (`Não descoberta` / `Em investigação` / `Pronta para entregar` / `Recuperada`) e linha de detalhe com as pistas em ASCII seguro (`[x] Título` / `[ ] ???`) ou `ReconstructedText` quando recuperada.
  - Desabilitar `MemoryJournalView` enquanto aberto fecha o modal e libera os controles imediatamente.

*Aceite:* PlayMode com `InputTestFixture` testa: abrir/fechar com `M` e clique; `Esc` fecha o quadro sem pausar o jogo; `M` ignorado com diálogo ou pausa abertos; movimento e `E` bloqueados enquanto aberto; `E` + `Esc` no mesmo update não interage; desabilitar restaura controles; contador e texto do slot atualizam ao descobrir pistas e recuperar memória.

### UI04-EDITOR — Ferramenta de Editor idempotente (Unity 6000.5.9f1)
- Novo script em `Assets/Editor/UI/UltimaChamadaUiBuilder.cs` (namespace `UltimaChamada.EditorTools`), substituindo/adaptando o gerador baixado sem APIs obsoletas (`textWrappingMode`, `FindFirstObjectByType`).
- Menus em `Ferramentas > Ultima Chamada`:
  - **`Gerar Sprites e Prefab UI`**: gera/atualiza os 5 sprites em `Assets/Art/UI/Generated/` e salva `Assets/Prefabs/UI/UltimaChamadaHudCanvas.prefab` (reutilizável, sem referências de cena presas no prefab).
  - **`Aplicar UI Estilizada na Cena Ativa`**: valida a cena ativa (`PlazaTerrainV2Prototype`, `Cafeteria`, `Tower` ou `PracaTeste`), preserva/religa explicitamente `InvestigationState`, `DialogueController`, `PlayerInteraction`, `FoundationInputRouter`, `PauseMenu` (se existir) e `MemoryData`/`ClueData` da cena, gera `EventSystem` com `InputSystemUIInputModule` se ausente, estiliza também o `PauseCanvas` quando presente, registra tudo em um único grupo de `Undo` e marca a cena dirty (sem sobrescrever cenas silenciosamente).
  - Não exige destruir scripts de gameplay; idempotente ao rodar mais de uma vez.

*Aceite:* compila sem warnings de APIs obsoletas em Unity `6000.5.9f1`; não usa `GameObject.Find` em runtime; mantém todas as referências de cena explícitas e válidas.

---

## 7. Validação prevista e limites

- **EditMode (`Assets/Tests/EditMode/`):** regras puras de `UiMotion` (curvas, fade, slide, pop, bobbing), `UiThemePalette` (Before/After lerp), `InvestigationHudView.Format` (com `readyObjective` e `showObjectiveLine`), formatação de slots do `MemoryJournalView`.
- **PlayMode (`Assets/Tests/PlayMode/`):**
  - `UiThemePaletteControllerTests` (Before → After suave e inicialização já recuperada);
  - `UiAnimationPresentationTests` (`InteractionPromptView` modo keycap + animação, `DialogueView` seta condicional + slide só na abertura + retrato opcional, `NotificationView` destaque dourado);
  - `MemoryJournalTests` (com `InputTestFixture`: `M`, `Esc`, bloqueio de movimento/`E`, coexistência com `PauseMenu` e `DialogueController`, atualização de slots/contador);
  - regressão dos testes existentes de UI/Entrada/Diálogo.
- **Limitação explícita do ambiente:** sem `unity` CLI no PATH, os testes e a execução do menu `Ferramentas > Ultima Chamada > Aplicar UI Estilizada na Cena Ativa` precisarão ser executados no Unity Editor pelo usuário (e reportaremos exatamente o que foi verificado estaticamente vs. o que aguarda execução no Editor, conforme `AGENTS.md`).

---

## 8. Responsabilidades deixadas ao implementador (plano técnico)

- Nomes internos de helpers matemáticos/easing em `Assets/Scripts/UI/` (ex.: `UiMotion.cs`, `UiThemePalette.cs`).
- Organização interna dos filhos do prefab `UltimaChamadaHudCanvas.prefab` dentro dos limites visuais definidos em `UI04-SKIN` a `UI04-JOURNAL`.
- Presets por cena (Praça V2, Cafeteria, Torre, PracaTeste) no `UltimaChamadaUiBuilder.cs` (título da área, `readyObjective`, `recoveredObjective` e assets `MemoryData` padrão encontrados via `AssetDatabase`).
