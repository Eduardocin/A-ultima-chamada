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

## Evidência — Cafeteria (CAF-ALPHA)

- Inspeção dos pares Before/After sobre fundo contrastante; limpeza localizada do contorno claro em 46 PNGs. Renda, porcelana e demais áreas claras da arte permaneceram.
- Comparação com os originais do Git LFS: todos mantêm dimensões e RGB idênticos; somente alfa diminuiu nas regiões selecionadas. Os arquivos `.meta` e GUIDs não foram alterados.
- Unity 6000.5.9f1: `CafeteriaAmbientSceneTests` passou em Play Mode (7/7), incluindo troca de sprites após concluir a apresentação, cena recarregada e percurso completo de investigação. Compilação sem erro.

## Evidência — Torre (TOW-CASE, TOW-ALPHA)

- `StarryScrollCase`: collider ajustado no Editor para cobrir caixote e livro aberto; teste Play Mode confirmou bloqueio com movimento físico e corredor frontal/lateral livres.
- `ArmillarySphere` e região da ampulheta em `CartographyTable`: inspeção ampliada e limpeza de transparência nos pares Before/After. Comparação com os originais Git LFS confirmou RGB e dimensões inalterados; `.meta`/GUIDs preservados.
- Unity 6000.5.9f1: `TowerVisualRevisionSceneTests` passou em Play Mode (8/8), incluindo alcance das pistas, troca de estado após conclusão do vídeo e verificação de referências. Compilação sem erro.
