# UI06 — Música provisória da Torre e do final

Status: aprovada pelo Marcos em 2026-11-06 ("Aprovo todas"), com as oito propostas da seção de decisões.
Fonte: tarefa S5-MA-02 ("Música provisória da Torre e do final"), da página da Sprint 5 no Notion. Base: [UI03](ui-03-s3.md) (silêncio até a memória, crossfade no lugar), [UI05](ui-05-memorias-cafeteria.md) (a vitrola reaproveitando o `PlazaMusic`, `ConfigureCafeteria`) e o documento do Theo "Última Chamada: Tasks da Sprint 3".

## Intenção e sucesso

Cada área do jogo começa em silêncio e ganha a sua música quando a memória volta: a praça com o arpejo de sinos, a Cafeteria com a vitrola. A Torre fecha essa ideia. Ela é a última área e a memória final liga as outras duas, então a música dela é a primeira que **junta** o que o jogador já ouviu. O mesmo tema acompanha a tela de encerramento.

Sucesso: os áudios provisórios existem e passam no mesmo tipo de teste da vitrola, e a Torre fica pronta para ser ligada por script quando a cena do Eduardo existir. A arte sonora definitiva continua na Sprint 6.

## Fatos verificados (branch `feature/ui-s4-memorias`, PR #12 aberto, 2026-11-06)

- **Não existe cena da Torre nem do final.**
  - A Torre é do Eduardo: o mapa fica na S5-ED-01, os estados "escura, sem energia" antes e "iluminada, cidade ao fundo" depois ficam na S5-ED-02, e a cena Ending com a visão panorâmica da cidade fica na S5-ED-04.
  - As transições Cafeteria → Torre → Ending são da Fernanda (S5-FE-04).
- **Não existe memória final.**
  - A memória final é da Iasmin (S5-IA-01): ela "só libera quando Praça e Cafeteria estiverem recuperadas".
  - O fim de jogo também é dela, com a flag `final_memory_recovered` (S5-IA-02).
  - O ID da memória não está definido.
- **O que já se sabe do conteúdo, pelo documento do Theo:**
  - Helena acende uma lamparina no alto da Torre toda noite.
  - A Dona Marta conta que, na hora da última chamada, "o sino tocou diferente" e a música parou ali.
  - Os textos da Torre e a revelação final são do Theo (S5-TH-01 e S5-TH-02).
- **Componentes que já servem:**
  - O `PlazaMusic` faz uma área começar só com o ambiente e trocar, ao recuperar a memória, para a faixa e o ambiente recuperados. Se houver `MemoryPresentation`, a troca espera o vídeo.
  - Sem memória configurada, ele toca a faixa base desde o início. É isso que uma tela de encerramento precisa.
  - O `InvestigationSfx` já toca a badalada (`SFX_bell_toll`) ao recuperar qualquer memória.
- **Material musical que já existe:**
  - O arpejo de sinos da praça: lá menor, 72 BPM, 4/4, progressão Am–F–C–G–Am–F–Dm–E.
  - A valsa da vitrola: Dó maior, 96 BPM, 3/4, a melodia que "sobe, sobe" e, na versão da vitrola, termina.
  - Lá menor e Dó maior são tons relativos, então dá para juntar os dois materiais sem conflito.

## Requisitos e critérios de aceite

### UI06-TOWER — A Torre antes e depois da memória final

- **Antes da memória:** não há música. O ambiente é `AMB_tower.wav`: vento forte no alto e um zumbido grave de estrutura sem energia, em loop de 12 s.
- **Ao recuperar a memória final:** o sino toca, como em toda recuperação. Depois o tema final (`MUS_final.wav`) entra em fade de 4 s, e o ambiente vira `AMB_tower_recovered.wav`.
  - `AMB_tower_recovered.wav` é o mesmo vento amostra por amostra, com a cidade viva ao fundo (murmúrio distante e um sino longe). Assim ele entra por crossfade no lugar, como a fonte da praça.
- **Com vídeo da memória final:** tudo isso espera o vídeo acabar, como na UI04.
- **Sem componente novo:** a Torre usa o `PlazaMusic`, igual à Cafeteria.

Aceite:
- **PlayMode:** a Torre começa sem música e com `AMB_tower`. Recuperar a memória final faz entrar `MUS_final` e `AMB_tower_recovered`. Recuperar outra memória não muda nada. Com vídeo, o tema espera o fim do vídeo.
- **Playtest:** o Marcos ouve os três arquivos e aprova o placeholder.

### UI06-THEME — O tema final

- `MUS_final.wav` junta os dois materiais. A melodia da valsa (a música da Helena, agora inteira) fica por cima da progressão da praça, com o arpejo de sinos como acompanhamento. Fica em Dó maior/lá menor, em 3/4, num andamento entre os dois (cerca de 80 BPM).
- É gerado pelo `generate_placeholder_sfx.py` (`tower`), de forma determinística, e importado como PCM sem normalização, como as outras músicas.
- É um loop sem emenda audível, para tocar enquanto o jogador estiver na Torre ou na tela final.

Aceite: **EditMode** ou verificação do gerador: o arquivo existe, tem a duração de um número inteiro de compassos e não satura (pico abaixo de 1). **Playtest:** o Marcos reconhece no tema a praça e a vitrola.

### UI06-SETUP — Cabeamento pronto para a Torre

- O `ConfigureCafeteria` da UI05 vira um caso de um método geral do `Ui04Setup`, que recebe a cena, o ID da memória da área, os sons e as frases do HUD. A Cafeteria passa a ser só uma chamada dele, sem mudar o resultado.
- O método novo `ConfigureTower()` faz o mesmo para `Assets/Scenes/Tower.unity` (o nome final da cena vem do Eduardo). Ele usa a memória com o ID da decisão 5, os sons da UI06-TOWER e o HUD com Amizade, Música e a memória final.
- Como na UI05, sem a cena ou sem a memória ele recusa com um erro claro, sem salvar nada.

Aceite: o teste de autoria da UI05 (cópia temporária da V2) passa para a Cafeteria e para a Torre. O `ConfigureCafeteria` produz o mesmo cabeamento de antes.

## Decisões para o Marcos

1. **Escopo.** Esta spec cobre os áudios da Torre e do final, mais o cabeamento pronto da Torre. A tela de encerramento (S5-MA-01) liga o `MUS_final` quando for feita, combinada com o Eduardo e o Theo. Proposta: aprovar assim.
2. **A Torre começa em silêncio.** Proposta: sim, só o vento e o zumbido, como a praça e a Cafeteria. Alternativa: um som grave contínuo de tensão desde a entrada.
3. **Uma faixa para a Torre recuperada e para o final.** Proposta: o mesmo `MUS_final` nas duas, para o encerramento soar como continuação da Torre. Alternativa: duas faixas, a do final mais longa e com uma resolução.
4. **O que o tema junta.** Proposta: a valsa da vitrola por cima da progressão e do arpejo de sinos da praça. Alternativa: só a valsa, com mais instrumentos.
5. **ID da memória final.** Proposta: `final`, a confirmar com a Iasmin (S5-IA-01). O setup usa uma constante, fácil de trocar.
6. **Frases do HUD na Torre.** Proposta para exploração: "Objetivo: suba até o alto da Torre."; depois da recuperação: nenhuma, porque o jogo termina. A frase de pronta, que cita o dono da memória, espera a revelação do Theo (S5-TH-02). Até lá, vale a frase padrão.
7. **O sino da última chamada.** O Theo diz que o sino "tocou diferente" naquela noite. Proposta: a badalada da recuperação continua a mesma da praça. Um sino "diferente", desafinado, pode entrar depois como som da revelação, se o Theo quiser.
8. **Branch.** Proposta: `feature/ui-s5-musicas`, a partir da `feature/ui-s4-memorias`, porque usa o gerador e o setup da UI05. A branch é rebaseada na `development` quando os PRs #11 e #12 entrarem.

## Precisões de 2026-11-26 (Torre do PR #22)

- **Decisão 5:** o ID da memória final ficou `memory_tower`, que é o asset da Torre (dona: Helena). A constante `Ui04Setup.FinalId` foi trocada.
- **Decisão 6:** com a dona conhecida, a frase de pronta é "Objetivo: mostre as pistas à Helena.", e a de depois da memória é "Objetivo: saia da Torre.", porque a saída leva ao Ending (adendo da UI07). O tema do PR #22 mostra o objetivo fora do HUD; as frases ficam configuradas para quando ele for exibido.
- **A V2 agora tem dois portões** (praça e passagem para a Torre). O setup reconhece o da praça pelo `GateExit` que passa por ele.

## Dependências e perguntas abertas

- **Eduardo:** a cena da Torre e o nome dela (S5-ED-01), e a cena Ending (S5-ED-04).
- **Iasmin:** a memória final e o ID dela (S5-IA-01). O estado entre cenas (S4-IA-02) também vale aqui, para a Torre saber que as outras duas memórias voltaram.
- **Theo:** se haverá vídeo da memória final ou do encerramento, a frase de pronta da Torre e o sino "diferente" (decisão 7).
- **Fernanda:** as transições Cafeteria → Torre → Ending (S5-FE-04) usam o `SceneFader` do PR #11.
