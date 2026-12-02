# UI12 — Ajustes depois do PR 25: execução e evidências

Data: 2026-12-01. Unity 6000.5.9f1. Spec: [UI12](../specs/ui-12-ajustes-pos-pr25.md). Branch `feature/ui-s7-pos-pr25`, a partir da `development` em `6e1d9ad`.

**Status: implementada; testes sem janela e build de macOS conferidos.** Playtest aprovado (Marcos, 2026-12-01: "joguei e está bom"), a partir do roteiro com final pelo sino, volta à praça e colunas dos portões; ele não relatou cada item em separado. Pendente: a rodada com janela, que fica para o final.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI12-END | `TowerEndingTests` descreve o final pelo sino e a porta para a praça. `Ui04Setup` sem saída da Torre para o Ending, religando o fader do sino com "Objetivo: examine o sino." nos dados do HUD e, por decisão do Marcos ("Examine o sino"), o banner da Torre com "Examine o sino."; nova entrada `UpdateTowerHud` | Os 2 testes do final passam; eles descrevem o design do PR 25, já pronto, e por isso não foram vistos falhando. O `ConfigureTower` completo, rodado numa cópia da Torre: nenhuma saída para o Ending, nenhum `EndingExit`, o sino ligado ao único fader e o som de porta na saída. Na cena real, `UpdateTowerHud` mudou só as duas linhas de objetivo da `Tower.unity`. O teste do banner falhou antes ("A memória final foi restaurada.") e passa depois |
| UI12-GATE | `MemoryGate` mantém `OpenPosts` ativo e desliga só os renderers quando usa o sprite aberto After | `Ui12GateTests` na V2 real: falhou antes da correção ("ClosedGate/LeftPost must still block") e passa depois, nos dois portões |
| UI12-DOC | `plaza-gate-after.md`: "Amizade e Música" | — |
| UI12-REACH | O teste da pista usa o alcance real do `PlayerInteraction`; a última verificação passou a conferir a S06-RETURN-REV (sem portão) e o sino | Passa. Numa cópia temporária com a pista 1,5 unidade mais para dentro da parede, falha ("No physical route") |

## Resultados

- **EditMode:** 193/193.
- **PlayMode sem janela:** 338/353, 2 pulados de propósito e 13 falhas:
  - as 10 que só passam com janela;
  - as 3 que dependem dos donos: `PlazaBuildingsTests.OnlyBaseCollides` (lojas, Eduardo), `RestorationChangesFountainAndEveryTree` (árvores, Eduardo) e `EliasWalkTests.DiagonalTie…` (direção do Elias, Fernanda).
  - Na `development` antes da UI12, eram 15: as duas que a UI12 resolve são `TowerEndingTests.LeavingTheTowerAfterTheMemoryReachesTheEnding` (substituído) e `MovedClues_RemainReachableAndExistingFlowCompletes`.
- **Depois da mudança do banner:** EditMode e PlayMode refeitos, com o mesmo resultado.
- **Build de macOS:** `Success`, refeito depois do banner, em pasta limpa, assinatura válida, também depois de extrair o zip. Não executado.

## Pendente

- Rodada com janela, no final.
- Respostas do Eduardo e da Fernanda sobre lojas, árvores e direção do Elias.
