# UI10 — Vídeos da introdução e da Amizade, com som

Status: **aprovada pelo Marcos em 2026-12-01** ("Aprovo, implementa"), com as cinco propostas da seção de decisões. O som (v1) foi aprovado no mesmo dia ("Aprovado, faz a spec").
Fonte: vídeos e PDFs de som do Theo, recebidos em 2026-12-01. Base: [UI04](ui-04-fluxo-v2.md) (UI04-VIDEO) e [UI08](ui-08-volume-musica-menu.md) (volume).

## Intenção e sucesso

Trocar os dois vídeos provisórios, de 4 s e mudos, pelos do Theo com o som aprovado. O jogador assiste à introdução ao apertar Jogar e à Amizade ao recuperar a primeira memória, no volume que escolheu em Opções.

## Fatos verificados (`development` em `c5fc279`, 2026-12-01)

- **Arquivos aprovados:** introdução com 59,3 s e 1920x1080; Amizade com 20,1 s e 1280x720. Som a cerca de -21 LUFS, feito só com sons do projeto e síntese própria. Não há áudio de terceiros.
- **Formato do projeto:** WebM/VP8 (BUG-022). Os provisórios têm 1280x720. Numa conversão de teste, com áudio Vorbis, os dois arquivos saíram íntegros. O ffmpeg deste Mac não codifica Vorbis; a conversão usa a `libsndfile` para o áudio.
- **Volume:** o `VideoInterlude` usa saída `Direct` e não lê `AudioPreferences`. Com som, o vídeo tocaria no máximo mesmo com as Opções em zero.
- **Teste afetado:** `VideoInterludeEndTests.TheVideoEndsOnItsOwn` espera até 9 s o fim do `VID_intro`. Com 59 s ele falharia, sem defeito no jogo.
- **Cenas:** `Title` e V2 referenciam os clipes pelo GUID. O PR 25 altera essas mesmas cenas.

## Requisitos e critérios de aceite

### UI10-CLIPS — Troca dos vídeos

- `Assets/Video/VID_intro.webm` e `VID_memory_friendship.webm` recebem os vídeos finais, em 1280x720, VP8 e Vorbis, com duração e cortes do original. Os `.meta` ficam como estão, então os GUIDs e as cenas não mudam.
- O script das trilhas entra em `AgentScripts/generate_video_soundtracks.py`, e o de conversão em `AgentScripts/convert_videos.sh`, para refazer os arquivos se o Theo mudar só as legendas. Os MP4 originais ficam fora do Git.
- O gerador dos provisórios deixa de escrever por cima dos vídeos finais.

Aceite:
- **EditMode:** os dois clipes importam com 1280x720, uma faixa de áudio e duração de 59,3 s e 20,1 s (tolerância de 0,2 s).
- **Arquivos:** os `.meta` e as cenas não têm diferença no Git.
- **Build:** os dois vídeos tocam com imagem e som no macOS; no Windows, o Marcos ou alguém do grupo confirma.

### UI10-VOLUME — O vídeo segue as Opções

- Ao tocar um vídeo, o `VideoInterlude` aplica o volume de **Música** (`AudioPreferences.Music`) às faixas de áudio do clipe. Opções não abre durante um vídeo, então basta aplicar no início.
- Vídeos sem áudio continuam funcionando.

Aceite: **PlayMode:** com Música em 0,3, o volume direto da faixa é 0,3; com 0, é 0; um clipe sem áudio não gera erro.

### UI10-TEST — Testes independentes do vídeo final

- O provisório de 4 s vira um arquivo só de teste, `Assets/Tests/Fixtures/VID_test.webm`, com GUID próprio. Os testes que precisam apenas de um vídeo qualquer passam a usá-lo.
- Os testes que conferem os nomes `VID_intro` e `VID_memory_friendship` nas cenas não mudam.

Aceite: EditMode e PlayMode completos passam, sem mudar o que cada teste verifica.

## Fora do escopo

- Vídeos da Música, da Torre e do final, que são opcionais e ainda não chegaram.
- Cenas, textos da história, legendas e imagem dos vídeos.
- Cortar o vídeo com fade ao pular: hoje ele encerra na hora, e continua assim.

## Decisões para o Marcos

1. **Qual controle de Opções vale para o vídeo.** Proposta: Música, porque a trilha domina os dois. Alternativa: Sons.
2. **Resolução.** Proposta: 1280x720, como os provisórios, que mantém o build e o Git LFS leves. Alternativa: introdução em 1080p, com arquivo maior.
3. **Vídeo de teste separado.** Proposta: sim, como na UI10-TEST. Alternativa: o teste esperar 60 s, o que alonga a suíte sem ganho.
4. **Conversão por nós.** O PDF deixa a conversão com o Theo. Proposta: fazemos aqui, e o Marcos avisa o Theo.
5. **Branch.** Proposta: `feature/ui-s7-videos`, a partir da `development`, sem esperar o PR 25, pois nenhuma cena muda.

## Riscos

- **Imagem ainda não confirmada como final.** O PDF da introdução diz que as legendas serão ajustadas. Se só elas mudarem, basta reconverter; se os cortes mudarem, a trilha precisa de ajuste.
- **Windows:** o vídeo com áudio Vorbis ainda não foi testado lá.
- **Git LFS:** cada nova versão dos vídeos soma o tamanho inteiro no armazenamento. Por isso, só versionar o que estiver confirmado.
