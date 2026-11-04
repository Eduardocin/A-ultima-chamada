# ADR-010 — Preservação da V2 e integração narrativa

Data: 2026-10-28.
Status: aceita; spec/plano aprovados em 2026-10-28. Estratégia de validação revisada por solicitação do usuário em 2026-10-29.

## Contexto

A branch `codex/aurora-large-map` contém a Praça V2 e o Elias animado. A referência `origin/development` contém diálogos, pistas e investigação na `PracaTeste`, além das artes dos outros personagens. Os dois protótipos diferem na direção da saída e na implementação do animador do player.

## Escolhas do usuário

1. Fechar primeiro a Praça com Caio, pistas e transformação; depois Cafeteria e Torre.
2. Manter o portão na posição e direção atuais da V2, ao norte. A descrição de saída sul de S04-GATE continua como histórico da PracaTeste; para a migração vale NAR-01 da spec V2.
3. Preservar a arte e a animação atuais do Elias.
4. Usar as artes antigas dos outros personagens como inspiração para gerar novas animações. Os ciclos antigos não são aceitos como resultado final. A maioria dos NPCs fica parada e deve ter animação simples.
5. Trazer os diálogos e conteúdo/sistemas narrativos relacionados ao mapa atual, começando pela Praça.

Base da decisão: mensagem do usuário nesta conversa: “A direção do portão fica o que esta agora na versão atual”; “animação do player principal fica a que temos agora”; “o restante podemos aproveitar a inspiração para gerar, pq a animação esta ruim”; “vamos trazer os dialogos e etc”.

## Alternativas e consequências

- Mover o portão para acompanhar a cena antiga foi descartado pela escolha explícita de manter a V2.
- Substituir a animação atual do Elias pela antiga foi descartado pela escolha explícita de preservá-la.
- Reaproveitar os ciclos antigos dos NPCs como finais foi descartado; preservar sua inspiração visual é permitido.
- Estratégia técnica proposta: portar seletivamente os módulos e dados narrativos, preservando a autoria do mapa. Não equivale a uma escolha do usuário sobre o método Git.
- Frames, direções, poses e novos assets de NPCs ainda precisam de especificação; nenhum job foi iniciado por esta decisão.
- Integração narrativa não implica implementar interior da Cafeteria, Torre, novos roteiros, áudio ou persistência.

## Atualização de validação — 2026-10-29

O usuário pediu reduzir a quantidade de testes e concentrar a checagem ao final, podendo realizar os testes manualmente. O plano revisado mantém dois filtros curtos de testes existentes para regras críticas, uma checagem técnica final e um roteiro manual para o usuário. Não há mais gates de testes por etapa nem exigência de criar suites novas. Os critérios funcionais permanecem; verificações delegadas e ainda não executadas devem permanecer pendentes. A implementação continua pausada até solicitação de retomada.

## Execução — 2026-10-30

O usuário pediu retomar a implementação. Integração implementada e tecnicamente verificada com 7/7 testes curtos, observação Before/After em Play, referências/hashes preservados e revisão independente sem achados. O portão mantém seus pilares por recortes da textura original criados pelo Editor. [Evidências e aceite manual pendente](../aurora-narrative-integration-evidence.md). Sem commit/push/merge; esta execução não encerra a entrega da sprint.

## Requisitos afetados

MAP-01..11 do inventário; S01-INT/DIA, S02-CLUE/HUD/STATE, S03-REC/NPC e S04-FRAG/OBJ/FEED/TRANS/GATE/LOOP como origem funcional. NAR-01..08 detalham a proposta para a V2.

Documentos: [inventário](../product/2026-10-28-inventario-assets-historia.md), [spec](../specs/aurora-narrative-integration.md), [plano](../superpowers/plans/2026-10-28-aurora-narrative-integration.md).
