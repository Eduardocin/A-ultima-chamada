# UI09 — Arte da interface em pixel art

Status: aprovada pelo Marcos em 2026-11-16 ("B, aprovo todas"): estilo B, Noite de Aurora, e as demais propostas da seção de decisões.
Fonte: tarefa S6-MA-01 ("Arte final da interface: caixa de diálogo, HUD, painel de memória e menus em pixel art"), da página da Sprint 6 no Notion, adiantada porque não depende de outros eixos. Base: [UI01](ui-01-memory-card.md) (paleta), [UI04](ui-04-fluxo-v2.md), [UI07](ui-07-ending.md), [UI08](ui-08-volume-musica-menu.md) e [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md) (HUD de checklist).

## Intenção e sucesso

Hoje toda a interface é feita de retângulos lisos, com a fonte padrão do TextMesh Pro. O mundo é pixel art, e a interface parece de outro jogo. A meta é a interface ter a mesma linguagem do mundo, com moldura em pixel, cantos e acento, sem competir com a cidade, que é quem conta o progresso (GDD, UI01).

Sucesso: o Marcos escolhe um estilo pelas propostas abaixo; todas as telas da interface usam as mesmas molduras; e trocar a arte depois (por uma desenhada à mão) é só substituir os PNGs.

## Propostas de estilo

As três mostram a mesma cena: HUD de pistas, aviso "E: Conversar" e a caixa de diálogo do Caio. Foram desenhadas em 320x180 e ampliadas 4x sem suavização. O texto usa uma fonte do sistema, só para a prévia.

| A — Madeira e latão | B — Noite de Aurora | C — Carta antiga |
| --- | --- | --- |
| ![A](ui-09-propostas/ui09-a-madeira-latao.png) | ![B](ui-09-propostas/ui09-b-noite-aurora.png) | ![C](ui-09-propostas/ui09-c-carta-antiga.png) |
| Moldura de madeira, cantos de latão, fundo marrom-escuro. Quente e aconchegante, combina com a Cafeteria e a vitrola | Moldura lilás, cantos dourados em losango, fundo violeta-escuro. Continua a paleta que o jogo já usa (pausa, cartão da UI01, tela de início) | Painel de papel claro, moldura de tinta marrom, etiqueta vermelha. Lembra cartas e fotografias, as pistas do jogo |

**Recomendação: B.** Ela mantém a paleta já aprovada na UI01 e usada no menu, na pausa e no Ending, e a noite em violeta e dourado conversa com a lamparina da Helena e com o sino. A C chama a atenção, mas é clara demais e compete com a cidade, o contrário do que pedem o GDD e a UI01.

## Fatos verificados (`development` em `0eb1ce4`, 2026-11-16)

- **Não há arte de interface no projeto:** nenhuma pasta `Assets/Art/UI` e nenhuma fonte própria. A fonte "Hearth" citada na UI01 nunca entrou no repositório.
- **Os painéis atuais são `Image` com cor sólida**, criados por scripts de autoria:
  - `PlazaNarrativeSetup`, do eixo Mundo: diálogo, HUD, aviso e notificação nas praças;
  - `Ui04Setup`, nosso: pausa, Opções, tela de início, vídeo, `CafeteriaEmBreve` e Ending.
- **As cenas com interface** são `Title`, V2, `Cafeteria`, `Ending`, `CafeteriaEmBreve` e `PracaTeste`. A Cafeteria do Eduardo tem a própria interface de diálogo e HUD.
- **O cartão de memória da UI01** não está em nenhuma cena (ADR-011). O "painel de memória" da S6-MA-01 hoje é o HUD de checklist.

## Requisitos e critérios de aceite

### UI09-SPRITES — Molduras em pixel art

- Um script determinístico, `AgentScripts/generate_ui_sprites.py`, gera os PNGs em `Assets/Art/UI/` no estilo escolhido:
  - painel (fundo, moldura e cantos);
  - etiqueta do nome;
  - botão normal e botão selecionado;
  - trilho e alça dos sliders.
- **Importação:** como Sprite com borda de 9-slice, filtro Point, sem compressão e com Pixels Per Unit coerente com o mundo. A moldura não estica e não fica borrada em nenhuma resolução.
- Trocar a arte depois é só substituir os PNGs com os mesmos nomes.

Aceite: **EditMode:** cada sprite existe, tem borda de 9-slice e filtro Point.

### UI09-APPLY — Mesma moldura em todas as telas

- Um ponto de entrada de autoria, `Ui09Setup.ApplyStyle`, troca **só a aparência**: ele aplica as molduras como `Image` do tipo Sliced e as cores do estilo.
  - Alcance: caixa de diálogo e etiqueta do nome, HUD, aviso de interação, notificação, pausa, Opções, botões da tela de início, da `CafeteriaEmBreve` e do Ending, e a dica "Pular: E" do vídeo.
  - Ele encontra os elementos pelos componentes (`DialogueView`, `InvestigationHudView`, `InteractionPromptView`, `NotificationView`, `PauseMenu`, `OptionsPanel` e `SceneButton`), não por nomes.
  - O `Ui04Setup` passa a criar as telas dele já no estilo.
- **Não muda:** posições, textos, comportamento nem os objetos do mundo. As cenas dos outros eixos só têm a aparência dos painéis alterada.
- *Precisões da implementação:*
  - **Nome de quem fala:** fica em dourado, em vez de ganhar uma etiqueta separada, para não criar objetos nas cenas dos outros eixos.
  - **Tamanho do pixel:** cada pixel da moldura vale 2,5 unidades de interface, em vez das 4 da prévia, para os textos que já existiam não encostarem na moldura.
  - **Fundo dos painéis:** passou a ser opaco.
  - **Contorno antigo:** o `Outline` dos painéis foi removido, porque desenharia por cima da moldura.
  - **Opções na tela de início:** o painel desceu para não cobrir o título do jogo.

Aceite:
- **PlayMode:** em cada cena da lista, todos os painéis da interface usam as molduras.
- **Capturas antes e depois** de cada tela, em `docs/sprints/evidence/ui-09/`.
- **Playtest:** o Marcos aprova o visual no build.

## Decisões para o Marcos

1. **Estilo.** Proposta: **B, Noite de Aurora**. Alternativas: A, Madeira e latão; C, Carta antiga.
2. **Escopo.** Proposta: as molduras e as cores de todas as telas listadas, sem trocar a fonte (decisão 3) e sem o cartão de memória da UI01, que não está em nenhuma cena.
3. **Fonte.** Proposta: manter a fonte atual por enquanto e decidir depois uma fonte em pixel de licença livre (OFL), como a "Pixelify Sans". Baixar e incluir uma fonte de terceiros pede a sua autorização. Alternativa: incluir a fonte já nesta tarefa.
4. **Cenas dos outros eixos.** Proposta: o `Ui09Setup` muda só a aparência dos painéis na V2, na Cafeteria e na `PracaTeste`, e a gente avisa o Eduardo e a Fernanda no PR.
5. **Arte gerada por script.** Proposta: molduras geradas por código, simples e consistentes, que podem ser trocadas por arte feita à mão mantendo os nomes. Alternativa: esperar arte desenhada por alguém do grupo.
6. **Branch.** Proposta: `feature/ui-s6-arte`, a partir da `development`.
