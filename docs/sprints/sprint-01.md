# Sprint 1 — Fundação

Status: spec aprovada em 2026-10-15; tarefa 1 autorizada e concluída por execução nativa. Tarefas 2 a 6 pendentes.
Objetivo: andar, interagir e conversar em uma cena de teste.
Contrato de comportamento: `../specs/sprint-01-foundation.md`.
Plano: [Implementação da fundação](../superpowers/plans/2026-10-15-sprint-01-foundation.md).

## Backlog proposto

Os itens abaixo representam entregas e dependências, não um plano de implementação aprovado. Não há estimativas, responsáveis ou datas de compromisso definidos.

| Item | Entrega | Requisitos | Depende de | Estado |
| --- | --- | --- | --- | --- |
| S01-01 | Player com entrada, movimento e colisão | S01-MOV | Spec e tarefa 1 autorizadas | Concluído; testes 32/32 |
| S01-02 | Câmera acompanhando player | S01-CAM | S01-01 | Não iniciado |
| S01-03 | Contrato de interação, seleção e prompt | S01-INT | S01-01 | Não iniciado |
| S01-04 | NPC e diálogo linear com controle de entrada | S01-DIA | S01-03 | Não iniciado |
| S01-05 | Cena Foundation e prefabs integrados | S01-INTG | S01-01 a S01-04 | Não iniciado |
| S01-06 | Evidências de aceite e revisão | Todos | S01-05 | Não iniciado |

## Definition of Ready

- [x] Spec revisada e aprovada pelo usuário.
- [x] Decisões da revisão registradas em `../decisions/ADR-001-sprint-01-foundation.md`.
- [ ] Plano de implementação preparado, revisado e execução definida.
- [ ] Responsáveis e capacidade alinhados pela equipe antes do compromisso da sprint.

## Roteiro manual de aceite

1. Abrir Foundation no Unity da versão do projeto e entrar em Play Mode.
2. Andar com WASD e setas; testar diagonais e soltura das teclas.
3. Pressionar o player contra faces e cantos dos obstáculos.
4. Percorrer a área observando o acompanhamento da câmera.
5. Aproximar-se e afastar-se dos alvos: verificar prompt e alcance.
6. Testar dois alvos próximos, manter E pressionado e acionar E fora do alcance.
7. Iniciar conversa: a primeira fala deve permanecer após o acionamento inicial.
8. Tentar andar e interagir durante o diálogo; avançar até o fim e verificar retomada.
9. Reabrir conversa, cancelar com Escape e verificar retomada.
10. Verificar conteúdo de diálogo vazio sem bloqueio permanente.
11. Recarregar a cena e repetir o fluxo; inspecionar Console e referências.

## Registro de evidências

Tarefa 1: [registro de execução](sprint-01-task-01-progress.md) e [relatório dos testes](sprint-01-task-01-evidence.json), 3/3 EditMode e 29/29 PlayMode no Unity 6000.5.9f1. A autorização de execução abrange somente a tarefa 1; a revisão das tarefas restantes e os compromissos da equipe continuam pendentes.

O roteiro manual da cena integrada ainda não foi executado, pois depende da tarefa 5. A conclusão da tarefa 1 não conclui o aceite integrado nem a sprint.

Ao validar, registrar requisito, teste/roteiro, resultado, versão do Editor, data, revisão testada e defeitos restantes. Resultados esperados não contam como testes executados. Evidências automatizadas e manuais se complementam.

## Definition of Done

- [ ] Critérios S01-MOV, S01-CAM, S01-INT, S01-DIA e S01-INTG atendidos.
- [ ] Testes relevantes executados com resultados registrados.
- [ ] Roteiro manual executado sem bloqueio de progressão ou controles.
- [ ] Sem erros introduzidos no Console nem referências ausentes.
- [ ] Assets e `.meta` incluídos corretamente na entrega.
- [ ] Documentação atualizada e entrega versionada/revisada pela equipe.
