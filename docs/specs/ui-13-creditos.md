# UI13 — Tela de créditos no estilo do jogo

Status: **aprovada pelo Marcos em 2026-12-01** ("B, aprovo todas"): estilo B, Letreiro sobre a cidade, e as demais propostas da seção de decisões.
Fonte: áudio da Fernanda de 2026-12-01 ("tem um crédito subindo lá, mas tá bem feinho"), pedido do Marcos ("Sim, escreve"). Base: [UI07](ui-07-ending.md) (sequência do Ending) e [UI09](ui-09-arte-interface.md) (estilo "Noite de Aurora").

## Intenção e sucesso

Hoje o Ending é um fundo escuro com um degradê provisório da UI07 e uma lista de nomes em texto simples. Ele não parece com o resto do jogo e fecha a história sem mostrar Aurora. A meta é fechar com a cidade acesa ao fundo e créditos legíveis, no mesmo estilo da tela de início, da pausa e do HUD.

Sucesso: o Marcos escolhe um estilo pelas prévias; a cena final usa a arte e as cores do jogo; trocar o texto dos créditos depois não pede código.

## Propostas de estilo

As três usam a ilustração da tela de início (`TitlePauseBackground`, do Eduardo, PR 25), as cores e as molduras da UI09. O texto das prévias usa uma fonte do sistema; o jogo usa a fonte TMP atual (decisão 3).

| A — Painel sobre a cidade | B — Letreiro sobre a cidade | C — Lado a lado |
| --- | --- | --- |
| ![A](ui-13-propostas/ui13-a-painel.png) | ![B](ui-13-propostas/ui13-b-letreiro.png) | ![C](ui-13-propostas/ui13-c-lado-a-lado.png) |
| Cidade escurecida e desfocada; créditos num painel com a moldura da UI09 | Cidade escurecida, com uma faixa mais escura no meio; créditos soltos, com sombra | Cidade nítida à esquerda; painel alto à direita |

**Recomendação: B.** É a que mais mostra Aurora acesa, que é o recado do final, e combina com os créditos subindo, como a UI07 já faz. A A é mais segura para ler, mas esconde a cidade atrás do painel. A C mostra a cidade nítida, mas os créditos ficam espremidos num canto e não sobem bem.

## Fatos verificados (`development` em `f39c6cf`, 2026-12-01)

- **Cena:** `Ending.unity` é criada pelo `Ui04Setup.CreateEnding` e recebe o estilo do `Ui09Setup.ApplyStyle`. Só nós a alteramos (UI07 e UI09).
- **Visual atual:** fundo escuro com 8 faixas douradas e, sobre ele, `Créditos` em texto simples (título em dourado, "Nome — eixo" em branco). O botão "Voltar ao início" já tem o estilo da UI09.
- **Sequência (`EndingScreen`):** toca `MUS_final`, um vídeo opcional (`VID_ending`), o texto de fechamento por 6 s, os créditos subindo por 14 s, e então o botão. E, Enter ou Esc pulam para o fim. Os textos ficam em campos do componente.
- **Arte disponível:** `Assets/Art/UI/Generated/TitlePauseBackground.png` (1920x1080, a cidade à noite com o sino iluminado), usada na tela de início e na pausa. A visão panorâmica do Eduardo para o Ending (S5-ED-04) não existe.
- **Testes:** `Ui07EndingTests`, `Ui09StyleTests` e `TowerEndingTests` usam a cena.
- **Vídeo final:** a Fernanda disse que o vídeo da memória da Torre "é o vídeo final do jogo", e o Theo vai fazê-lo amanhã (2026-12-02). O jogo tem dois lugares para ele: ao recuperar a memória da Torre (`VID_memory_final`) e no começo do Ending (`VID_ending`). Nos dois, ele tocaria duas vezes seguidas.

## Requisitos e critérios de aceite

### UI13-BG — A cidade ao fundo

- O fundo do Ending passa a ser a `TitlePauseBackground`, escurecida conforme o estilo escolhido, no lugar das faixas douradas.
- Quando houver uma arte própria para o final, basta trocar o sprite.

### UI13-CREDITS — Créditos legíveis e no estilo

- Título "Última Chamada" em dourado, três losangos (`UC_IconDiamond`), e cada pessoa em duas linhas: o eixo em lilás, menor e em maiúsculas, e o nome em branco, maior. No fim, "Obrigado por jogar" em dourado.
- Sombra no texto, legível sobre qualquer parte da ilustração.
- Os créditos continuam subindo e podem ser pulados como hoje. O conteúdo continua num campo do `EndingScreen`, então mudar nomes ou acrescentar linhas (disciplina, professor, ferramentas, músicas) não pede código.
- O texto de fechamento ("O sino tocou na hora certa. Aurora lembrou.") ganha a mesma sombra.

### UI13-SETUP — Pelo script

- `Ui04Setup.CreateEnding` cria a cena no estilo novo, e o `Ui09Setup.ApplyStyle` roda depois, como hoje. Nenhuma edição manual de YAML.

Aceite:
- **PlayMode:** o fundo usa a `TitlePauseBackground`; as 8 faixas não existem mais; os créditos têm as cinco pessoas, cada uma com o eixo; o texto tem sombra. Os testes do Ending continuam passando.
- **Capturas** antes e depois, em `docs/sprints/evidence/ui-13/`.
- **Playtest:** o Marcos aprova no build.

## Fora do escopo

- O texto final dos créditos, que o grupo e o Theo fecham. A UI13 entra com o texto de hoje, reorganizado.
- Uma fonte nova, que pediria autorização para baixar uma fonte de terceiros (UI09, decisão 3).
- Os vídeos do Theo e onde o vídeo final toca (decisão 4).

## Decisões para o Marcos

1. **Estilo.** Proposta: **B, Letreiro sobre a cidade**. Alternativas: A, Painel; C, Lado a lado.
2. **Fundo.** Proposta: reusar a ilustração da tela de início. Alternativa: esperar uma arte própria do Eduardo.
3. **Fonte.** Proposta: manter a fonte atual.
4. **Vídeo final.** Proposta: tocar só ao recuperar a memória da Torre (`VID_memory_final`) e deixar o Ending sem vídeo, já que logo depois vem o sino. Alternativa: só no começo do Ending. A decisão vale para quando o vídeo do Theo chegar.
5. **Créditos extras.** Proposta: perguntar ao grupo até 02/12, 18h, se entram disciplina, professor e ferramentas. Sem resposta, fica como está.
6. **Branch.** Proposta: `feature/ui-s7-creditos`, a partir da `development` em `f39c6cf`.
