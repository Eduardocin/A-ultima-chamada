# UI11 — Mixagem final e loop da vitrola

Status: **aprovada pelo Marcos em 2026-12-01** ("Aprovo, implementa"), com as cinco propostas da seção de decisões. Os valores vêm das recomendações que ele mandou seguir em 2026-12-01 ("pode seguir com as suas recomendacoes"). Se os trechos foram ouvidos, isso não está registrado.
Fonte: [proposta de mixagem](../sprints/s6-mixagem-proposta.md) (S6-MA-04, S7-MA-04) e BUG-018. Base: [UI03](ui-03-s3.md), [UI05](ui-05-memorias-cafeteria.md) e [UI08](ui-08-volume-musica-menu.md).

## Intenção e sucesso

Dar presença à Cafeteria, deixar o clique de interação audível sobre a música e tirar o salto no recomeço da vitrola. Só mudam quatro arquivos de áudio e o script que os gera: nenhuma cena, nenhum código do jogo, nenhum `.meta`.

## Fatos verificados (`development` em `9105439`, 2026-12-01)

- **Geração:** `generate_placeholder_sfx.py` reproduz os 19 WAVs do projeto byte a byte.
- **Ambiente da Cafeteria:** -36,5 e -34,7 LUFS, contra -24 a -25 na Torre e na praça sem memória. Antes da memória não há música.
- **Clique:** a música começa na recuperação da memória, e as conversas seguintes tocam o clique por cima dela.
- **Pista e memória encontrada:** nunca tocam com música. As 9 pistas do jogo são exigidas pelas memórias, e as três áreas ficam sem música até a memória voltar.
- **Loop da vitrola:** o salto entre a última e a primeira amostra é 0,241; a diferença mediana entre amostras vizinhas é 0,0098. As notas já dão a volta no loop, mas o filtro começa do zero.
- **Memória recuperada:** o som que toca é o sino. Nenhuma cena usa `SFX_memory_recovered`.
- **Vídeos:** das trilhas, só a da introdução usa um som que muda (a vitrola). Regerada com a vitrola corrigida, a diferença fica a -90 dB da trilha.

## Requisitos e critérios de aceite

### UI11-CAFE — Ambiente da Cafeteria

- `AMB_cafe.wav` e `AMB_cafe_recovered.wav` sobem 10 dB, os dois com o mesmo ganho, para o crossfade não dar degrau.

Aceite: **EditMode:** RMS de -23,7 e -23,2 dBFS (tolerância de 0,3 dB), sem saturar.

### UI11-CLICK — Clique de interação

- `SFX_interact.wav` sobe 6 dB (amplitude 2x).

Aceite: **EditMode:** pico de 0,58 (tolerância de 0,02).

### UI11-LOOP — Loop da vitrola

- `gramophone()` passa a filtrar o loop em regime: filtra duas voltas e guarda a segunda. Melodia, duração e pico ficam iguais.

Aceite: **EditMode:** salto entre a última e a primeira amostra de até 0,02; duração de 15 s. **Arquivo:** diferença para o atual de até -45 dB.

### UI11-SAFE — O resto não muda

Aceite:
- **Arquivos:** os outros 15 WAVs continuam byte a byte iguais quando o gerador roda; nenhuma cena e nenhum `.meta` têm diferença no Git. Os vídeos não são refeitos.
- **Testes:** EditMode e PlayMode completos passam; os testes novos falham com os arquivos atuais.
- **Build:** o Marcos ouve a Cafeteria, o clique e o recomeço da vitrola, e confere as transições entre cenas (S7-MA-04).

## Fora do escopo

- Adotar os sons provisórios como definitivos e fechar os créditos, que o grupo decide.
- Pista, memória encontrada, sino, músicas e volumes das cenas.
- Remover o `SFX_memory_recovered`, que o `Ui02Setup` ainda usa.

## Decisões para o Marcos

1. **Ganho da Cafeteria.** Proposta: +10 dB. Alternativa: +6 dB.
2. **Clique.** Proposta: +6 dB. Alternativa: manter.
3. **Loop.** Proposta: corrigir.
4. **BUG-018.** Proposta: fechar quando o playtest do build confirmar o clique; a parte da pista se encerra pelo fato de ela não tocar com música.
5. **Branch.** Proposta: `feature/ui-s7-mixagem`, a partir da `development`, sem esperar o PR 25, que não toca nestes arquivos.

## Riscos

- **Clique fora da música:** com +6 dB, ele também fica mais alto no silêncio, e os cliques se repetem muito. Se incomodar no playtest, volta ao valor atual.
- **Relógio e estalinhos da Cafeteria:** sobem junto com a sala.
- **Escuta:** os valores vêm de medição. Só o playtest diz se soam bem.
