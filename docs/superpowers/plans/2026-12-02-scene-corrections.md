# Plano de execução — correções das cenas

Fonte: [spec](../../specs/2026-12-02-scene-corrections.md).

1. PRA-OBJ: ampliar `ObjectiveBannerView` com referência opcional à memória Música; vincular `Memory_music` na Praça via Editor, acrescentar teste dos três estágios.
2. PRA-GATE: completar a linha de colisão norte via Editor, conservar os colliders de portão e cercas; validar bloqueio e passagem em Play Mode. Commit Praça com stage seletivo da cena.
3. CAF-ALPHA: inventariar os pares da Cafeteria, identificar pixels de fundo externo, corrigir somente os assets afetados e inspecionar Before/After. Commit Cafeteria.
4. TOW-CASE/TOW-ALPHA: ajustar footprint do caixote via Editor; corrigir os dois pares de sprites nomeados, conferir arte e passagem física em Play Mode. Commit Torre.
5. Após cada etapa, conferir Console, referências, diff e `git diff --check`; registrar evidências e limitações sem tocar em pacotes ou configurações globais.

## Evidência parcial — Praça

- Editor 6000.5.9f1: `Ui04SceneTests.V2NorthBoundaryAndObjectiveFollowTheRecoveredMemories` passou em Play Mode (1/1) após percorrer ambos os lados com o Rigidbody2D e recarregar a Praça com snapshots de Amizade e Música. O vão central abre com Amizade; o banner mostra Cafeteria e depois Torre.
- `Ui04SceneTests` anterior: 5/6 passaram; a falha era um snapshot de teste sem a memória descoberta. O teste foi corrigido para reproduzir o estado de viagem real, sem mudar o comportamento de produção. Reexecução dirigida passou.
- Console após o teste dirigido: sem erro de compilação; validação final dos contadores ao finalizar a entrega.
