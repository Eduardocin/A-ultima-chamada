# UI11 — Mixagem final e loop da vitrola: execução e evidências

Data: 2026-12-01. Unity 6000.5.9f1. Spec: [UI11](../specs/ui-11-mixagem.md). Branch `feature/ui-s7-mixagem`, a partir da `development` em `9105439`.

**Status: implementada; testes sem janela e build de macOS conferidos.** Escuta aprovada (Marcos, 2026-12-01: "ouvi e está bom"). Falta a rodada com janela, que ele concordou em fazer uma vez só, depois do PR 25 (2026-12-01).

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI11-CAFE | `CAFE_GAIN` de +10 dB nos dois ambientes | `Ui11MixTests`: níveis e ganho igual no par. Deixar um dos dois sem ganho faz 2 testes falharem |
| UI11-CLICK | `SFX_interact` com o dobro da amplitude | `Ui11MixTests`: pico de 0,58 no WAV e, com tolerância de 0,06, no clipe importado (Vorbis, `normalize` ligado). Antes, 0,29 |
| UI11-LOOP | `lowpass_loop` em `gramophone()` | `Ui11MixTests`: salto de até 0,02. Antes, 0,241. Diferença para o arquivo anterior: -51 dB |
| UI11-SAFE | Só 4 WAVs e o gerador mudam | O gerador regrava os 19 WAVs e 15 ficam iguais. Nenhuma cena, código do jogo, `.meta` existente ou vídeo mudou |

## Resultados

- **Testes novos:** 6. Cinco foram vistos falhando com os arquivos antigos. O sexto (ganho igual no par) protege contra mudar só um dos ambientes e falha na mutação descrita acima.
- **EditMode:** 193/193.
- **PlayMode sem janela:** 337/349, 2 pulados de propósito e 10 falhas, as mesmas da [UI10](ui-10-progress.md): 8 de `WaitForEndOfFrame` e 2 de teclado da V2. Elas passaram com janela na UI10, antes desta mudança, e **não foram reexecutadas com janela aqui**.
- **Build de macOS:** `Success`, 6 cenas, assinatura válida, também depois de extrair o zip. Os dois ambientes e a vitrola novos e os dois vídeos estão inteiros no pacote; o clique vai comprimido e não dá para comparar assim. O Marcos ouviu o build e aprovou, a partir de um roteiro com Cafeteria, clique, recomeço da vitrola e transições; ele não relatou cada item em separado. Uma tentativa anterior falhou na assinatura porque escreveu por cima de um build antigo (`Expected one executable`) e foi descartada.
- **Ordem:** o teste do clipe importado entrou depois da rodada de PlayMode; nada mais mudou entre elas.

## Pendente

- PlayMode completo com janela, na rodada final.
