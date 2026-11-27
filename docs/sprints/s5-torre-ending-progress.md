# S5 — Torre ligada e caminho até o Ending (jogo completo do menu ao fim)

Data: 2026-11-26. Unity 6000.5.9f1. Branch `feature/ui-s5-torre`, a partir da `development` em `e579fbb` (com o PR #22 da Torre). Requisitos: UI06-SETUP ([spec](../specs/ui-06-musicas-torre-final.md), com as precisões de 26/11) e o adendo de 26/11 da [UI07](../specs/ui-07-ending.md). Tarefas: S5-MA-02 (música da Torre) e S5-MA-03 (primeiro build completo, do menu ao fim).

## O que mudou

- **`Ui04Setup.ConfigureTower` aplicado na `Tower.unity` do PR #22.** A Torre ganhou:
  - o vento e o zumbido (`AMB_tower`) no começo, e o tema final (`MUS_final`) com a cidade ao fundo depois da memória;
  - sons de pista, memória e passos, pausa com volume, fade e vídeo opcional;
  - o HUD com Amizade, Música e "A Última Badalada da Torre".
  - Nenhum objeto da cena foi removido (conferido pela lista de nomes).
- **Saída para o Ending:** a `EndingExit` fica ao sul da entrada da Torre (`EntranceThreshold`). Ela só vale depois da memória final e toca o som de porta.
- **`FinalId` = `memory_tower`.** As frases da Torre citam a Helena e "saia da Torre".
- **V2 com dois portões:** o setup escolhe o da praça pelo `GateExit`. Na cópia da V2, rodar o setup de novo manteve as duas saídas (Cafeteria e Torre) como estavam.
- **`MemoryJournalTests`:** carregava `VID_intro.mp4`, que virou `.webm` no PR #17. Agora carrega o `.webm`.

## Resultados

- **Teste de autoria em cópias:** na Torre, saída ao sul (y -9,05) com o jogador ao norte (y -6,15), destino `Ending`, som de porta e HUD com 3 memórias. A V2 ficou com as saídas intactas.
- **PlayMode `TowerEndingTests` (2):**
  - a Torre começa só com o vento, e a memória final traz o tema e a cidade;
  - antes da memória, a saída não faz nada; depois, sair da Torre toca a porta e chega à `Ending` com o tema tocando.
- **EditMode:** 185/185.
- **PlayMode completo:** 335/339, com 2 ignorados (`[Explicit]` do cartão). As 2 falhas são os testes de teclado da V2, instáveis neste Mac.
- **Builds completos:** macOS (296 MB) e Windows (294 MB) com `Succeeded` e 0 erros. O app de macOS abriu sem erros. Os zips estão em `Builds/`.

## Pendente

- **Playtest do caminho inteiro no build:** tela de início → praça → Cafeteria → Torre → Ending. Ainda não foi jogado à mão.
- **Avisar a Fernanda:** a saída da Torre cobre o gatilho e a transição Torre → Ending previstos na S5-FE-03 e na S5-FE-04.
- **Vídeo da memória final** (`VID_memory_final.webm`, opcional) e textos do Ending: são do Theo, com o PR #23 aberto.
