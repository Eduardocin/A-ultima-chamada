# Mixagem — medição e proposta (S6-MA-04, S7-MA-04, BUG-018)

Data: 2026-11-30, `development` em `bb6ea6a`. **Rascunho de 30/11, aplicado só em parte pela UI11 em 2026-12-01.** São números dos arquivos, sem escuta.

> **Correção de 2026-12-01:** os itens 1 e 3 da proposta estavam errados e não valem mais. Nenhuma cena usa `SFX_memory_recovered` (toca o sino), e pista e memória encontrada nunca tocam junto com a música. O item 2 continua. Os valores atuais estão na [UI11](../specs/ui-11-mixagem.md).

## Medição

RMS do arquivo, multiplicado pelo volume configurado nas cenas. Os sons curtos têm silêncio no fim, então o RMS deles subestima o volume percebido; o pico está ao lado.

| Som | RMS / pico do arquivo (dB) | Volume na cena | RMS / pico resultante (dB) |
| --- | --- | --- | --- |
| Músicas (4) | -13,1 a -14,0 / -1,4 a -4,2 | 0,7 | -16 a -17 / -4 a -7 |
| Ambiente da praça e da Torre | -17,4 a -20,2 / -3,4 a -6,0 | 0,35 | -27 a -29 / -13 a -15 |
| Ambiente da Cafeteria | -33,2 a -33,7 / -12,9 a -19,2 | 0,35 | **-42 a -43** / -22 a -28 |
| Pista | -22,7 / -13,4 | 0,8 | -25 / -15 |
| Memória encontrada | -23,1 / -13,4 | 0,8 | -25 / -15 |
| Memória recuperada | -32,6 / -18,1 | 0,8 | **-35 / -20** |
| Portão | -17,4 / -9,0 | 0,9 | -18 / -10 |
| Interação | -23,7 / -10,7 | 0,7 | -27 / -14 |
| Passos | -24,1 a -24,6 / -5,8 a -7,6 | 0,5 | -30 / -12 a -14 |

## Leitura e proposta

1. **Memória recuperada:** é o momento mais importante e o som curto mais baixo, uns 10 dB abaixo da pista. Subir o arquivo em 8 a 10 dB.
2. **Ambiente da Cafeteria:** uns 14 dB abaixo das outras áreas, provavelmente inaudível. Subir os dois arquivos em 10 dB.
3. **Pista e memória encontrada:** ficam uns 8 dB abaixo da música. Subir os arquivos em 3 dB se não se destacarem na escuta (BUG-018).
4. **Resto:** manter.

Os itens 1 a 3 se fazem **nos arquivos de áudio**, sem mexer nas cenas e sem conflito com o PR #25.

## Pendente

- O grupo decidir se os sons provisórios ficam.
- O Marcos ouvir e aprovar.
- Conferir de ouvido as transições entre cenas, para o áudio não cortar (S7-MA-04).
