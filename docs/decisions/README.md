# Registro de decisões

Registre decisões técnicas relevantes depois de aprovadas. Propostas da spec não devem aparecer como decisões aceitas.

Uma decisão deve conter: identificador `ADR-NNN`, data, status, contexto, escolha, alternativas consideradas, consequências e requisitos afetados. Use um arquivo por decisão, com nome `ADR-NNN-tema.md`.

Status permitidos: proposta, aceita, substituída ou rejeitada. Se uma decisão for substituída, indique o documento sucessor e preserve o histórico.

- [ADR-001 — Fundação da sprint 1](ADR-001-sprint-01-foundation.md): aceita com a aprovação da spec em 2026-10-15.
- [ADR-002 — Política de triggers na interação](ADR-002-interaction-trigger-query-policy.md): aceita pelo usuário durante a tarefa 3; preservar queriesHitTriggers e testar a política observada do Editor.
- [ADR-003 — Sprints 2 e 3: pistas, memória e investigação](ADR-003-sprint-02-03-investigation.md): aceita pelo pedido do usuário em 2026-10-16; detalhes escolhidos pelo agente, sujeitos a revisão.
- [ADR-004 — Sprint 4: vertical slice da Praça](ADR-004-sprint-04-plaza-slice.md): aceita pelo pedido do usuário em 2026-10-16; detalhes escolhidos pelo agente, sujeitos a revisão.
- [ADR-005 — UI01: cartão de memória](ADR-005-ui-01-memory-card.md): aceita com a aprovação da spec UI01 pelo Marcos em 2026-10-17; substitui o HUD de checklist (S02-HUD).

- [ADR-005 — Complementos FE-03, FE-04 e FE-05](ADR-005-sprint-01-fe-complements.md): aceita em 2026-10-21; Tilemap/Composite, limites opcionais da câmera e InteractionPoint direcional.

A versão atual do Unity e os pacotes existentes são fatos observados do repositório, não escolhas novas feitas pelo agente.

- [ADR-006 — Descoberta de memória por MemoryPickup](ADR-006-memory-pickup-discovery.md): aceita em 2026-10-27 após aprovação da direção e do plano S2-FE-01.
- [ADR-007 — Registro de pistas por ClueManager](ADR-007-clue-manager-objects.md): aceita em 2026-10-27 após aprovação da direção e do plano S2-FE-02.

## Decisões específicas da Praça V2

Os IDs desta série foram criados na branch da Praça; os caminhos distinguem-nos da série de sistemas acima.

- [ADR-002 — Protótipo separado da Praça explorável](ADR-002-praca-exploravel.md): aceita com a aprovação da spec PLAZA-EXP nesta sessão; execução depende da revisão do plano.
- [ADR-003 — Composição artística da praça](ADR-003-composicao-artistica-praca.md): aceita com a aprovação da spec PLAZA-DRESS e do plano nesta sessão.
- [ADR-004 — Terreno modular seletivo](ADR-004-terreno-modular-seletivo.md): aceita pela instrução de aplicar as partes boas e adiar arbustos com recortes ruins; apenas na cópia V2.
- [ADR-005 — Hierarquia do chão por cor de célula](ADR-005-hierarquia-do-chao.md): aceita com a aprovação da spec GROUND, do blockout e das cores finais em 2026-10-23; apenas na cópia V2.
- [ADR-006 — Prédios das bordas norte e nordeste](ADR-006-predios-bordas.md): aceita pela spec BLD, pelo deslocamento da base norte para y≈16,8 e pelo aceite das seis capturas em 2026-10-26.
- [ADR-007 — Água animada local da fonte](ADR-007-agua-fonte.md): aceita pela spec WATER e execução nesta sessão; finalização visual/revisão registrada como pendente nas evidências.
- [ADR-008 — Jardins e luzes locais da vila](ADR-008-jardins-luzes-vila.md): aceita pela spec VILA, com preservação do layout atual, luz real e aceite visual da fonte em 2026-10-27.
- [ADR-009 — Mobiliário no After](ADR-009-mobiliario-after.md): novos After de banco e mureta aprovados pelo usuário em 2026-10-27, mantendo o layout e física atuais.
- [ADR-010 — Preservação da V2 e integração narrativa](ADR-010-integracao-narrativa-v2.md): decisões explícitas do usuário em 2026-10-28 sobre portão atual, animação do Elias, novas animações dos NPCs e migração dos diálogos; detalhamento técnico em revisão.

- [ADR-011 — Conciliação do PR 8 com development](ADR-011-pr8-conflict-resolution.md): mantém HUD do PR 8 e três pistas por decisão do usuário em 2026-11-03.
- [ADR-012 — Interações e passagens da Cafeteria](ADR-012-cafeteria-interacoes-passagens.md): aceita pelo usuário em 2026-11-16; transporte de progresso em runtime, globo e baú examináveis, texto condicional da vitrola e prefab `Door` reutilizável.
- [ADR-013 — Recomposição modular e animações da Torre](ADR-013-tower-visual-revision.md): aceita em 2026-11-16 (renumerada de ADR-012 na integração com `development`); mantém assets e base 32 × 24, corrige arquitetura/proporções/atmosfera e substitui o deslocamento horizontal do sino por balanço pendular no PixelLab. Implementação local; ver [fechamento e bloqueadores](../sprints/sprint-06-commit-preparation.md).
- [ADR-014 — Passagem da Praça para a Torre](ADR-014-plaza-tower-passage.md): aceita em 2026-11-25; portão independente no sul da Praça liberado por Música, chegada interna na Torre e spawn inicial entre Caio e a fonte.
