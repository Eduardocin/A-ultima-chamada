# UI14 — Vídeos da Música e da memória final, com som

Status: **aprovada pelo Marcos em 2026-12-02** ("Aprovo, implementa"): som v1 e as quatro propostas da seção de decisões.
Fonte: vídeos e mapas de som do Theo, recebidos em 2026-12-02 (`Cutscene_musica_v2.mp4`, `Cutscene_final_v2.mp4`, `Som_Musica.md`, `Som_Final.md`). Base: [UI10](ui-10-videos-finais.md) (formato, volume e conversão), [UI05](ui-05-memorias-cafeteria.md) (vídeo opcional por área) e a decisão de 2026-12-01: o vídeo final toca **só na recuperação da memória da Torre**, e o Ending continua sem vídeo.

## Intenção e sucesso

Quando a Dona Marta recupera a Música, na Cafeteria, e quando a Helena recupera a memória final, no alto da Torre, o jogador assiste ao vídeo do Theo com som, no volume de Música das Opções. Depois do vídeo, o jogo segue como hoje: entra a vitrola na Cafeteria, e o tema final com o ambiente recuperado na Torre.

## Fatos verificados (`development` em `9876618`, 2026-12-02)

- **Arquivos do Theo:** Música com 20,29 s; Final com 28,58 s. Os dois estão em 1280x720 a 24 fps, H.264 e sem áudio. Os cortes e os tempos dos mapas batem com as imagens.
- **O jogo já espera esses vídeos:** o `Ui04Setup` procura `VID_memory_music` (Cafeteria) e `VID_memory_final` (Torre). Como os arquivos não existem, o `MemoryPresentation` das duas cenas tem `video` vazio, e a recompensa vem ao fechar o diálogo, sem vídeo.
- **Reconfigurar a área inteira não serve:** o `ConfigureArea` recria o fader e o fluxo da cena. Na UI12 isso quebraria o sino da Torre. Para isso existe a entrada estreita `UpdateTowerHud`.
- **A espera já funciona:** a música da área, o rangido e os sons de pista esperam o `MemoryPresentation`. Com vídeo, a vitrola e o tema final entram só depois dele, como na Amizade.
- **Testes afetados:** `CafeteriaJourneyTests.RecoveringMusicaAfterTheJourneyBringsTheGramophone` confere a vitrola um quadro depois da recuperação. Com o vídeo, ela só entra quando o vídeo acaba, e o teste precisa pular o vídeo, como os testes da Torre e da Amizade já fazem.
  - *Precisão da implementação:* `Ui05SceneTests.RecoveringTheMusicPlaysTheGramophoneAfterTheDialogue` estava na mesma situação e recebeu o mesmo ajuste. Os dois continuam verificando a vitrola e o ambiente recuperado.
- *Precisão da implementação:* ao salvar a Cafeteria, o Unity gravou 3 campos que ainda não estavam na cena (`fitPanelToText` e dois `initialFacing`), com os valores padrão que já valiam ao carregar. O comportamento não muda.

## Som v1 (para ouvir)

Prévias em `Builds/ui14-previa/` (MP4 com AAC, só para ouvir; o jogo usa WebM).

- **Música (20,3 s):**
  - de 0 a 4 s, murmúrio da cafeteria e louça; em 2,5 s, o clique da agulha e o chiado do disco;
  - a valsa da vitrola (a mesma `MUS_cafe_gramophone` da introdução e do jogo) entra baixa em 3,2 s e ganha corpo a partir de 4 s;
  - de 8 a 15 s, a Helena cantarola a mesma melodia, no tempo do disco: perto da janela, depois mais longe; passos leves na rua;
  - em 12,6 s, duas batidas suaves no vidro, no aceno;
  - de 15 a 20 s, vento leve e o sino da Torre ao longe; tudo some até o último quadro.
- **Final (28,6 s):**
  - vento da Torre, a cidade ao longe e a valsa bem distante;
  - em 6 s, um brilho quando o anel aparece;
  - de 8,7 a 12 s, a valsa fica próxima e calorosa, com o respiro da Helena;
  - de 12 a 16,5 s, um zumbido grave e agudos cristalinos crescendo: o sino acordando;
  - em 16,5 s, o **mesmo impacto e o mesmo sino desafinado da introdução**, e um clarão de som que cresce até o pico em 21-22 s;
  - em 22 s, tudo cai para quase silêncio no branco;
  - de 22,7 a 27 s, o tilintar dos fragmentos de luz, a valsa voltando e um toque limpo do sino em 25 s; o fim é suave, até o silêncio.
- **Origem:** sons do projeto (vitrola, sino, vento da Torre e da praça, passos) e síntese própria, sem áudio de terceiros, então nada a creditar. O volume é -21 LUFS, como os outros vídeos.

## Requisitos e critérios de aceite

### UI14-CLIPS — Os dois vídeos no projeto

- Novos `Assets/Video/VID_memory_music.webm` e `VID_memory_final.webm`, em 1280x720, VP8 e Vorbis, com duração e cortes do original.
- As trilhas entram no `AgentScripts/generate_video_soundtracks.py` (`musica` e `final`), e o `convert_videos.sh` aceita os quatro vídeos. O clarão da introdução vira a função `flash`, usada pelos dois; as trilhas da introdução e da Amizade saem iguais, amostra por amostra.
- Os MP4 originais ficam fora do Git.

Aceite:
- **EditMode:** os dois clipes importam com 1280x720, uma faixa de áudio e 20,29 s e 28,58 s (tolerância de 0,2 s).
- **Arquivos:** os vídeos da introdução e da Amizade não mudam.

### UI14-WIRE — Cada cena toca o seu vídeo

- Uma entrada estreita de autoria, `Ui04Setup.UpdateMemoryVideos`, preenche só o `video` do `MemoryPresentation` da Cafeteria e da Torre. O fader, o fluxo, as saídas e o HUD não mudam.
- O volume segue as Opções (Música), pelo mesmo caminho da UI10.

Aceite:
- **EditMode:** a Cafeteria referencia `VID_memory_music` e a Torre referencia `VID_memory_final`.
- **PlayMode:** na Cafeteria, recuperar a Música toca o vídeo, e a vitrola só entra depois dele. Na Torre, recuperar a memória final toca o vídeo; depois dele vêm o `MUS_final` e o `AMB_tower_recovered`, e o sino continua encerrando o jogo.
- **Build:** o Marcos joga o percurso inteiro no macOS.

## Fora do escopo

- O Ending continua sem vídeo (decisão de 2026-12-01).
- A imagem, as legendas e os cortes dos vídeos.
- Fade ao pular o vídeo.

## Decisões para o Marcos

1. **Som v1.** Aprovar as prévias, ou dizer o que ajustar (tempo, volume de algum elemento, troca de algum som).
2. **Helena cantarolando sintetizado.** Proposta: uma voz sintética, sem letra, seguindo a melodia da vitrola, no padrão das vozes da Amizade. Alternativa: alguém do grupo grava um cantarolar, e eu troco depois.
3. **Teste da vitrola.** Proposta: o teste da Cafeteria passa a pular o vídeo antes de conferir a vitrola. Ele continua verificando a mesma coisa.
4. **Branch.** Proposta: `feature/ui-s7-videos-2`, a partir da `development`.

## Riscos

- **Windows:** o vídeo com áudio Vorbis ainda não foi testado lá (BUG-017).
- **Git LFS:** cerca de 20 MB a mais. Só versionar depois da aprovação do som.
