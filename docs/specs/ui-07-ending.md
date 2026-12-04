# UI07 — Tela de encerramento (Ending)

Status: aprovada pelo Marcos em 2026-11-16 ("Aprovo todas"), com as sete propostas da seção de decisões.
Fonte: tarefa S5-MA-01 ("MainMenu (Jogar, Sair) e tela de Ending"), da página da Sprint 5 no Notion. A tela de início já existe desde a UI04, então falta a de encerramento. Base: [UI04](ui-04-fluxo-v2.md) (fade, vídeo, tela provisória) e [UI06](ui-06-musicas-torre-final.md) (o tema `MUS_final`).

## Intenção e sucesso

Quando a memória final volta, o jogo precisa terminar de um jeito claro: a cidade viva, um texto de fechamento, os créditos e a volta à tela de início. Hoje o jogo não tem fim, e o build completo da S5-MA-03 ("do menu até o fim") depende disso.

Sucesso: existe uma cena `Ending`, no build, que toca o tema final, mostra o texto e os créditos e volta ao início. Qualquer gatilho de fim de jogo só precisa chamar `SceneFader.FadeTo("Ending")`. Quando o Eduardo fizer a visão panorâmica e o Theo escrever os textos, nada no fluxo muda.

## Fatos verificados (`development` em `5b64ca4`, 2026-11-16)

- **Não existe cena nem tela de encerramento.** O Build Settings tem `Title`, V2, `Cafeteria` e `CafeteriaEmBreve`.
- **De quem é cada parte:**
  - a cena Ending "com visão panorâmica da cidade viva (provisória)" é do Eduardo (S5-ED-04);
  - o texto da tela final e dos créditos é do Theo (S5-TH-04);
  - o gatilho de fim de jogo é da Fernanda (S5-FE-03) e da Iasmin (S5-IA-02);
  - as transições Torre → Ending são da Fernanda (S5-FE-04).
- **O que já existe para reaproveitar:**
  - a `CafeteriaEmBreve` (UI04) é uma tela provisória do mesmo tipo: fundo, texto e um `SceneButton` que volta ao início por fade;
  - o `SceneFader` faz as trocas de cena;
  - o `VideoInterlude` toca vídeos opcionais e pode ser pulado com E, Enter ou Esc;
  - o `PlazaMusic` sem memória toca uma faixa base desde o início;
  - o `MUS_final` (UI06) é o tema da Torre recuperada e do final.
- **PR #16, aberto:** a `TitleMenu` passa a zerar a sessão (`SceneTravelSession.Reset`) ao clicar em Jogar, então voltar ao início depois do fim já começa uma partida nova.

## Adendo 2026-11-26 — o caminho até o Ending

Pedido pelo Marcos ("Sim, começa"), com a Torre do PR #22 já na `development`. Até aqui, nenhum código levava à `Ending`.

- **Na Torre:** o `Ui04Setup.ConfigureTower` cria uma saída `EndingExit` logo depois da entrada da Torre (`EntranceThreshold`, o `MemoryGate` da memória final), do lado oposto ao jogador, ou seja, ao sul.
  - Recuperar a memória final abre a entrada. Sair da Torre toca o som de porta, escurece a tela e leva à `Ending`, com a visão da cidade viva.
  - Antes da memória, a entrada continua fechada, e a saída não faz nada.
- **Para os outros eixos:** a S5-FE-03 e a S5-FE-04 (Fernanda) previam o gatilho e a transição Torre → Ending. Com este adendo, eles passam a existir pelo `SceneExit`, o mesmo mecanismo das outras portas. Se o grupo preferir outro gatilho, como um diálogo final da Helena, basta trocar a saída.

## Requisitos e critérios de aceite

### UI07-SCENE — Cena `Ending`

- Cena nova `Assets/Scenes/Ending.unity`, criada pelo `Ui04Setup.CreateEnding`, no mesmo padrão da `CafeteriaEmBreve`: câmera, `EventSystem`, `SceneFader` e um canvas de encerramento.
- **Fundo provisório:** uma imagem escura com um degradê para o dourado, sugerindo a cidade acesa ao longe. A visão panorâmica do Eduardo entra depois, por baixo do canvas (decisão 2).
- A `Ending` entra no Build Settings, depois da `Cafeteria`.

Aceite: **PlayMode:** a cena carrega pelo nome e tem o fader, o canvas e o `EventSystem`.

### UI07-SEQUENCE — Texto, créditos e volta ao início

- **Sequência, em tempo não escalado:**
  1. A tela clareia do preto (fade de entrada do `SceneFader`).
  2. O **texto de fechamento** aparece em fade e fica uns 6 s.
  3. Os **créditos** sobem devagar: o título do jogo, uma linha por pessoa com o eixo e o agradecimento.
  4. No fim, aparece o botão **"Voltar ao início"**, já selecionado, que leva à `Title` por fade.
- **E, Enter ou Esc** pulam direto para o fim (créditos completos e botão visível), seguindo o padrão de pular da UI04. Não há pausa nesta cena.
- **Textos provisórios até o Theo (S5-TH-04):**
  - fechamento: "O sino tocou na hora certa. Aurora lembrou."
  - créditos: "Última Chamada", seguido de "Fernanda — Gameplay", "Theo — Narrativa", "Eduardo — Mundo", "Iasmin — Sistemas", "Marcos — UI, Áudio e Integração" e "Obrigado por jogar".
- Os textos ficam num componente da cena (`EndingScreen`), fáceis de trocar sem mexer em código.

Aceite:
- **EditMode:** a lógica de etapas (texto → créditos → fim) avança com o tempo e salta para o fim ao pular.
- **PlayMode:** a cena chega ao botão sozinha; E pula para o fim; o botão leva à `Title`.

### UI07-AUDIO — Tema final e vídeo opcional

- O `MUS_final` toca desde a entrada, com fade de 2 s. Não há ambiente.
- *Precisão:* quem toca é o próprio `EndingScreen`, e não um `PlazaMusic` sem memória, porque o `PlazaMusic` começa a faixa base sem fade, e esta spec pede 2 s.
- **Vídeo opcional:** se existir `Assets/Video/VID_ending.webm` (Theo), ele toca antes do texto, pelo `VideoInterlude`, e pode ser pulado. Sem o vídeo, a sequência começa direto (decisão 5).

Aceite: **PlayMode:** a cena começa com o `MUS_final` tocando.

## Decisões para o Marcos

1. **Escopo.** Só a tela de encerramento e a cena provisória. O gatilho que leva à `Ending` (S5-FE-03 e S5-IA-02) fica com a Fernanda e a Iasmin: elas só precisam chamar `FadeTo("Ending")`. Proposta: aprovar assim.
2. **Uma cena só, `Ending`.** Proposta: criamos a `Ending` agora com fundo provisório, e o Eduardo coloca a visão panorâmica dentro dela (S5-ED-04), sem criar outra cena. É preciso combinar com ele para que só uma pessoa edite a cena por vez. Alternativa: uma tela provisória `EndingEmBreve`, e o canvas migra para a cena dele depois.
3. **Sequência.** Proposta: texto de fechamento, créditos que sobem e o botão "Voltar ao início". Alternativa: texto e créditos numa tela fixa, sem rolagem.
4. **Pular.** Proposta: E, Enter ou Esc vão direto para o fim, sem pausa nesta cena.
5. **Vídeo final opcional.** Proposta: aceitar `VID_ending.webm` se o Theo fizer, como nas memórias. Sem ele, a cena funciona igual.
6. **Créditos provisórios.** Proposta: um nome por eixo, como no Notion, até o Theo escrever a versão final.
7. **Branch.** Proposta: `feature/ui-s5-ending`, a partir da `development`. Ela toca o `Ui04Setup`, assim como o PR #17, mas em trechos diferentes, então o merge entre os dois deve ser automático.

## Dependências e perguntas abertas

- **Eduardo:** de acordo com a decisão 2, que a panorâmica entre dentro da `Ending`.
- **Theo:** o texto final, os créditos e se haverá vídeo de encerramento.
- **Fernanda e Iasmin:** o gatilho de fim de jogo chamando `FadeTo("Ending")`.
