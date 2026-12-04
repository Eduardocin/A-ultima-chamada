# UI04 — Fluxo principal na praça V2

Status: aprovada pelo Marcos em 2026-11-05 ("Aprovo todas"), com as oito propostas da seção de decisões.
Fonte: reunião de 2026-11-05, repassada por áudio ao Marcos. Tarefas do eixo UI / Áudio / Integração: S4-MA-03 (fade na troca de cena) e parte da S4-MA-05 (integrar o caminho até a Cafeteria). Base: [UI03](ui-03-s3.md) e [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md).

## Intenção e sucesso

A `PlazaTerrainV2Prototype` é agora a praça definitiva, e a `PracaTeste` fica só para testar lógica. O time pediu que o Marcos, junto com o Theo, monte o fluxo principal do jogo em cima dela. Ao final, um jogador abre o build e:

1. vê uma **tela de início** e aperta Jogar;
2. assiste ao **vídeo de introdução** do Theo, que pode ser pulado;
3. entra na **praça V2**, com o áudio e a pausa da UI03;
4. ao recuperar a memória, assiste ao **vídeo da primeira memória** do Theo;
5. volta à praça com o portão aberto e, ao atravessá-lo, segue para a Cafeteria, ou para uma tela provisória enquanto a Cafeteria não existir.

## Fatos verificados na `development` (`1607eaa`, 2026-11-05)

- A V2 já tem `InvestigationState`, `ClueManager`, três pistas, Caio, `MemoryGate` (saída norte), `DialogueController` com `DialogueView`, prompt de interação, `NotificationView`, o HUD de checklist (`InvestigationHudView`), `PlazaNarrativePresentation` (antes e depois da praça) e o jogador do prefab `PlazaPlayer`, com `PlayerInputReader` e `FoundationInputRouter`.
- A V2 **não tem** `AudioManager`, música, ambiente, sons de pista e memória (`InvestigationSfx`), passos, clique, rangido, pausa nem `EventSystem`.
- Pela ADR-011, a V2 e a `PracaTeste` usam o HUD de checklist do PR #8, e o cartão de memória fica fora das duas cenas.
- O repositório não tem nenhum vídeo, `VideoPlayer`, tela de título, troca de cena nem cena da Cafeteria. A V2 tem só o prédio da Cafeteria como cenário.
- O Build Settings tem uma única cena, a `PracaTeste`.
- A integração do PR #8 com a UI03 foi conferida só estaticamente: não rodaram Test Runner, Play Mode nem build (ADR-011). O estado dos testes na `development` ainda não foi verificado.
- A visão do produto deixa "cutscenes complexas" fora do escopo inicial. Dois vídeos curtos, feitos à parte pelo Theo e só reproduzidos no jogo, não entram nessa categoria. O Marcos confirma na decisão 4.

## Requisitos e critérios de aceite

### UI04-BASE — Verificar a `development` antes de construir em cima

- Rodar EditMode e PlayMode na `development` e registrar o resultado, antes de qualquer mudança desta spec.
- Falhas que já existirem são registradas e avisadas ao dono do eixo. Não são corrigidas aqui, a menos que bloqueiem esta spec.

Aceite: resultados registrados em `docs/sprints/ui-04-progress.md`.

### UI04-AUDIO — Áudio e pausa da UI03 na praça V2

- Um script de autoria novo, `AgentScripts/Ui04Setup.cs`, recebe a cena como parâmetro e aplica o mesmo cabeamento da UI03: `AudioManager`, `PlazaMusic` (praça em silêncio até a memória voltar), vento e fonte, `InvestigationSfx` (pista, memória e sino), passos, clique, rangido do portão, `EventSystem` e `PauseMenu`.
- O `Ui03Setup` passa a ser só uma chamada do `Ui04Setup` para a `PracaTeste`, para não haver dois cabeamentos divergentes.
- Nesta parte, nenhum componente de áudio ou de pausa muda de código, só de cabeamento. A exceção possível é a da UI04-VIDEO (decisão 8). O que faltar na V2 é tratado como fato a registrar, não como desvio. Um exemplo é o `InvestigationSfx`, que ainda não existe ali.

Aceite:
- **PlayMode:** na V2, a praça começa só com vento; recuperar a memória toca o sino e faz a música entrar; ESC pausa sem quebrar o diálogo; há passos ao andar.
- **Playtest:** o Marcos ouve tudo isso na V2.

### UI04-TITLE — Tela de início

- Cena nova `Title` com o nome do jogo e os botões **Jogar** e **Sair**, navegáveis por teclado e mouse.
- Jogar carrega o vídeo de introdução (UI04-VIDEO) e depois a V2. Sair fecha o jogo.
- Visual simples, na mesma paleta do menu de pausa. A arte definitiva fica para a Sprint 6.

Aceite: **PlayMode:** a tela abre com Jogar selecionado; Jogar leva à introdução; Sair encerra.

### UI04-FADE — Fade na troca de cena (S4-MA-03)

- Um componente `SceneFader` escurece a tela, carrega a próxima cena e clareia de novo, em tempo não escalado.
- Ele é a única forma de trocar de cena neste fluxo e fica pronto para a Fernanda e o Eduardo usarem na Cafeteria.
- Durante o fade, a entrada do jogador fica desligada.

Aceite: **PlayMode:** a troca de cena passa por preto e chega à cena certa; a entrada não age durante o fade.

### UI04-VIDEO — Vídeos de introdução e da primeira memória

> **Revisão aprovada em 2026-12-02 (UI04-AFTER):** a memória permanece recuperada quando o diálogo abre, mas a apresentação visual da cena (sprites, tilemap, efeitos, animações, portões e paleta) permanece em Before durante o diálogo e o vídeo. Ao terminar ou pular o vídeo, a cena muda para After junto das recompensas sonoras. Sem vídeo disponível, a apresentação ocorre ao fechar o diálogo. Uma cena carregada com a memória já recuperada aparece imediatamente em After. Aceite em Play Mode: conferir Before no diálogo e com vídeo em curso, After somente após conclusão ou pulo, e After ao retornar à cena com a memória recuperada.

> **Adendo 2026-11-16 (BUG-022), aprovado pelo Marcos ("Sim, converte"):** todos os vídeos do projeto ficam em **WebM/VP8**, porque o Editor da Unity no Linux só importa VP8, e o WebM toca igual no macOS e no Windows. Os provisórios `VID_intro` e `VID_memory_friendship` foram reencodados com os mesmos GUIDs (o `.meta` foi renomeado junto), então as cenas não mudam. Os vídeos do Theo devem ser entregues em `.webm` com os mesmos nomes, ou convertidos com `ffmpeg -i entrada.mp4 -c:v libvpx -b:v 2M -c:a libvorbis saida.webm`. A Fernanda tinha decidido, em 2026-11-12, manter os MP4 na consolidação; este adendo depende do aceite dela no PR.

- Um componente `VideoInterlude` reproduz um vídeo em tela cheia, com `VideoPlayer`, e avisa quando acaba. Apertar a tecla de pular (decisão 5) encerra o vídeo.
- **Introdução:** toca entre a tela de início e a V2.
- **Primeira memória:** toca depois que o diálogo de recuperação com o Caio fecha, com o jogo pausado.
- **Conflito com a UI03:** hoje o evento `MemoryRecovered` dispara quando o diálogo de recuperação abre. Nesse momento já tocam o sino, a música e a fonte, e o portão range 1,5 s depois. Se o vídeo vier depois do diálogo, esses sons já terão acontecido e a música continuaria tocando por baixo do vídeo. Há dois caminhos (decisão 8):
  - **A (proposta):** o sino, a música, a fonte e o rangido esperam o fim do vídeo. A ordem fica: diálogo fecha → vídeo → volta à praça → sino, música e fonte → rangido. Isso exige mudar o código do `PlazaMusic`, do `GateSfx` e do `InvestigationSfx` (UI02), para que eles disparem num evento de "memória apresentada" em vez do `MemoryRecovered`;
  - **B:** os sons continuam na recuperação, como hoje, e a música e o ambiente baixam até o silêncio durante o vídeo. Não muda a ordem da UI03, mas o jogador ouve a recompensa antes de ver o vídeo.
- Enquanto o Theo não entrega os vídeos, cada um é substituído por um provisório (decisão 3).

Aceite:
- **PlayMode:** o vídeo começa, pode ser pulado e, ao acabar, segue para o passo seguinte. O vídeo da memória só toca uma vez.
- **Playtest:** o Marcos assiste aos dois vídeos no build.

### UI04-EXIT — Portão até a Cafeteria

> **Adendo 2026-11-16 (S6-MA-03, "porta"), pedido pelo Marcos ("Conferir e som das portas"):** atravessar uma passagem toca um som de porta provisório (`SFX_door.wav`: rangido curto de madeira e trinco, uns 0,5 s), no instante em que o fade de saída começa. Vale para todas as `SceneExit` da cena: o portão norte da praça e a porta de volta da Cafeteria, as duas do PR #16. Na Cafeteria, o som substitui o rangido do antigo `MemoryGate`, que o PR #16 removeu. O `SceneExit` ganha um evento `Leaving`, e um `DoorSfx` no objeto `PlazaAudio` ouve todas as saídas. Os sons definitivos da Sprint 6 trocam o arquivo mantendo o nome.

- Atravessar o portão aberto, na saída norte, chama o `SceneFader` para a cena da Cafeteria.
- Enquanto a cena da Cafeteria não estiver no build, aparece uma tela provisória: "A Cafeteria chega na próxima versão", com um botão para voltar à tela de início.

Aceite: **PlayMode:** atravessar o portão aberto troca de cena; o portão fechado não troca.

### UI04-BUILD — Build com o fluxo

- O Build Settings passa a ter, nesta ordem: `Title`, `PlazaTerrainV2Prototype` e a tela provisória. A `PracaTeste` sai do build. Isso altera uma configuração global (decisão 6).
- Builds novos de macOS e Windows pelo `Ui02Setup`.

Aceite: o build abre na tela de início e chega até a tela provisória da Cafeteria, sem erros no `Player.log`.

## Cabeamento

Cenas e objetos só são criados ou alterados por scripts de autoria que podem rodar de novo, como na UI03: `Ui04Setup` para o áudio e a pausa, e um script para a tela de início e os vídeos. Nada de YAML editado à mão.

## Fora desta spec

- A cena da Cafeteria, a música da vitrola (S4-MA-02) e o cartão com várias memórias (S4-MA-04).
- Melhorias visuais do mapa da V2 e a refatoração de cenas e testes antigos, que a reunião sugeriu para a Iasmin. Remover a `Foundation` ou as cenas de teste fica com quem fizer essa refatoração.
- Volume nas opções, salvar e carregar, legendas dos vídeos.
- O HUD: a V2 continua com o HUD de checklist da ADR-011 (decisão 1).

## Dependências

- **Theo:** os arquivos dos dois vídeos, com duração aproximada, resolução e se têm som próprio.
- **Eduardo:** o nome da cena da Cafeteria (ou da Cafeteria teste) e quando ela entra na `development`.

## Decisões para o Marcos

1. **HUD da V2:** a proposta é manter o HUD de checklist, como a ADR-011 decidiu com o time. A alternativa é levar o cartão de memória para a V2, o que reabre uma decisão do time.
2. **Escopo desta rodada:** a proposta é fazer tudo nesta spec. Se o prazo apertar, a ordem é UI04-BASE, UI04-AUDIO, UI04-FADE, UI04-TITLE, UI04-VIDEO, UI04-EXIT e UI04-BUILD.
3. **Vídeos provisórios:** a proposta é usar um vídeo curto gerado por script (tela escura com o texto "Introdução" ou "Primeira memória"), trocado pelo do Theo sem mudar código. A alternativa é esperar os vídeos do Theo para fazer a UI04-VIDEO.
4. **Vídeos e a visão do produto:** confirmar que dois vídeos curtos, sem interação, não são as "cutscenes complexas" que a visão deixa de fora.
5. **Pular vídeo:** a proposta é pular com E, Enter ou ESC, mostrando "Pular: E" num canto. A alternativa é não deixar pular.
6. **Build Settings:** a proposta é trocar a `PracaTeste` pela `Title`, a V2 e a tela provisória. É uma configuração global, por isso precisa de aprovação.
7. **Sair na pausa:** hoje fecha o jogo. A proposta, agora que existe tela de início, é voltar para ela. A alternativa é manter como está.
8. **Sons da recuperação e o vídeo da memória:** a proposta é o caminho A, em que o sino, a música e a fonte esperam o fim do vídeo. O caminho B mantém a UI03 como está e baixa o áudio durante o vídeo (ver UI04-VIDEO).
