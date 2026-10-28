# S2-FE-04 — Execução e evidências

Início: 2026-10-27; registro atualizado em 2026-10-28. Branch: `codex/s2-fe-04-interaction-highlight`, derivada de `codex/s2-fe-03-player-control-states`. Unity Editor `6000.5.9f1`. [Spec aprovada](../superpowers/specs/2026-10-27-s2-fe-04-interaction-highlight-design.md) e [plano aprovado](../superpowers/plans/2026-10-27-s2-fe-04-interaction-highlight.md).

## Resultado por requisito

| Requisito | Evidência |
| --- | --- |
| FE04-01 | `InteractionHighlightPresenter` acompanha `PlayerInteraction.TargetChanged` sem mudar a seleção. Testes PlayMode cobrem alvo mais próximo, troca, empate estável e despacho da interação para o mesmo alvo. |
| FE04-02 | Presenter limpa o alvo anterior; o componente oculta a camada quando fica indisponível ou quando o sprite é ocultado. PlayMode cobre perda de disponibilidade, desativação, destruição, trava externa e diálogo. |
| FE04-03 | `TargetHighlight` controla um `SpriteRenderer` filho, espelha sprite, flip, modo de desenho, tamanho e ordem de renderização. Um `SortingGroup` mantém fonte e brilho juntos na ordem externa do objeto, sem sobrepor o Player por uma ordem global maior. Testes verificam que cor, sprite e material da fonte não são alterados. |
| FE04-04 | O Unity Editor configurou o Player e cinco prefabs visuais (`Caio`, `InspectableObject`, `ClueBench`, `CluePhoto`, `ClueLetter`) com referências explícitas. `PracaTeste` recebeu a configuração do interativo local; `Foundation` herda a configuração dos prefabs. Os testes de cena verificaram ambas. |
| FE04-05 | Teste de integração de cena: 3/3. Suíte completa no Editor após o ajuste de ordenação: **58/58 EditMode** e **172/172 PlayMode**, sem falhas, skips ou inconclusivos. Inspeção manual da `PracaTeste` confirmada pelo usuário com [captura do fragmento](evidence/s2-fe-04/praca-highlight.png); na `Foundation`, as capturas mostram [sem alvo](evidence/s2-fe-04/foundation-no-target.png), [Caio selecionado](evidence/s2-fe-04/foundation-caio.png) e [objeto selecionado](evidence/s2-fe-04/foundation-object.png). |

## Validação

- TDD: o componente visual e o presenter foram introduzidos após testes RED de compilação; a integração das cenas começou com três falhas por referências ausentes e terminou com 3/3 GREEN.
- Os testes foram executados pelo Unity Test Framework no Editor, via Pipeline. A suíte PlayMode completa inclui as cenas reais e os testes anteriores de movimento, diálogo, memória e pistas.
- A configuração serializada foi feita pelo Unity Editor com `PrefabUtility` e `EditorSceneManager`, preservando GUIDs e os `.meta` existentes.
- A revisão independente encontrou uma sobreposição potencial do brilho sobre o Player. Um novo teste de cena falhou 2/3 sem `SortingGroup`; após configurar os grupos no Editor, passou 3/3. As suítes completas foram repetidas após esse ajuste.
- Em Play Mode na `PracaTeste`, o usuário confirmou o brilho discreto acompanhando o fragmento selecionado; a captura mostra o prompt “E — Coletar fragmento” no mesmo estado. Após as suítes finais, `console_status` informou `compilationFailed=false`, **0 erros** e **0 avisos** no Console atual. O buffer histórico do Pipeline ainda inclui duas falhas RED esperadas dos testes.
- Em Play Mode na `Foundation`, o usuário confirmou que o brilho acompanha o alvo. As três capturas mostram os estados sem alvo, Caio com prompt “E — Conversar” e objeto com prompt “E — Examinar objeto”; não há sobreposição indevida visível no Player nesses quadros.

## Limites

- O Pipeline se desconecta de forma intermitente após o Test Runner ou ao entrar em Play Mode. A composição foi avaliada pelas capturas e pelo teste manual do usuário, não por captura automatizada da `Foundation` pela CLI. Não houve build standalone nem integração na branch de desenvolvimento nesta etapa.
- Não houve push, PR nem integração na branch de desenvolvimento nesta etapa.
