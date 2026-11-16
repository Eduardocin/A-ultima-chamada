# Sprint 1 — Fundação

Status: registro histórico da spec aprovada em 2026-10-15. As tarefas 1 a 5 foram implementadas e verificadas à época. A cena `Foundation` e os testes exclusivos dessa cena foram aposentados em 2026-11-12; S01-INTG não é critério de release da linha atual. Prefabs e contratos compartilhados permanecem. O roteiro da cena Foundation abaixo está arquivado e não deve ser executado.
Objetivo: andar, interagir e conversar em uma cena de teste.
Contrato de comportamento: `../specs/sprint-01-foundation.md`.
Plano: [Implementação da fundação](../superpowers/plans/2026-10-15-sprint-01-foundation.md).

## Backlog proposto

Os itens abaixo representam entregas e dependências, não um plano de implementação aprovado. Não há estimativas, responsáveis ou datas de compromisso definidos.

| Item | Entrega | Requisitos | Depende de | Estado |
| --- | --- | --- | --- | --- |
| S01-01 | Player com entrada, movimento e colisão | S01-MOV | Spec e tarefa 1 autorizadas | Concluído; testes 32/32 |
| S01-02 | Câmera acompanhando player | S01-CAM | S01-01 | Implementado; 6/6 testes da câmera; verificação visual assistida na tarefa 5; aceite humano na tarefa 6 |
| S01-03 | Contrato de interação, seleção e prompt | S01-INT | S01-01 | Implementado e testado com NPC/diálogo; verificação visual assistida na tarefa 5; aceite humano na tarefa 6 |
| S01-04 | NPC e diálogo linear com controle de entrada | S01-DIA | S01-03 | Implementado; 39 casos novos aprovados; verificação visual assistida na tarefa 5; aceite humano na tarefa 6 |
| S01-05 | Cena Foundation e prefabs integrados | S01-INTG | S01-01 a S01-04 | Implementado e verificado à época; cena aposentada em 2026-11-12. Prefabs e contratos compartilhados preservados |
| S01-06 | Evidências de aceite e revisão | Todos | S01-05 | Não iniciado |

## Definition of Ready

- [x] Spec revisada e aprovada pelo usuário.
- [x] Decisões da revisão registradas em `../decisions/ADR-001-sprint-01-foundation.md`.
- [ ] Plano de implementação preparado, revisado e execução definida.
- [ ] Responsáveis e capacidade alinhados pela equipe antes do compromisso da sprint.

## Roteiro manual de aceite — histórico

Este roteiro exigia abrir `Foundation.unity`, removida em 2026-11-12. Seus resultados anteriores continuam registrados; não representa uma validação atual.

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

Tarefa 1: [registro de execução](sprint-01-task-01-progress.md) e [relatório dos testes](sprint-01-task-01-evidence.json), 3/3 EditMode e 29/29 PlayMode no Unity 6000.5.9f1. As tarefas 1 a 4 foram autorizadas; a revisão das tarefas restantes e os compromissos da equipe continuam pendentes.

Tarefa 2: [registro de execução](sprint-01-task-02-progress.md) e [relatório dos testes](sprint-01-task-02-evidence.json). RED da câmera com 1/6 aprovado; GREEN com 6/6. Regressão completa: 3/3 EditMode e 35/35 PlayMode no Unity 6000.5.9f1. S01-CAM tem evidência automatizada; o aceite visual permanece na tarefa 5.

Tarefa 3: [registro de execução](sprint-01-task-03-progress.md) e [relatório dos testes](sprint-01-task-03-evidence.json). RED/GREEN por seleção, apresentação e entrada; regressão completa 3/3 EditMode + 64/64 PlayMode. Política de triggers aprovada em ADR-002. S01-INT tem evidência automatizada; interação com NPC/diálogo e roteiro integrado permanecem nas tarefas 4/5.

Tarefa 4: [registro de execução](sprint-01-task-04-progress.md) e [relatório dos testes](sprint-01-task-04-evidence.json). RED/GREEN de sessão, NPC/view e entrada; regressão completa **13/13 EditMode + 93/93 PlayMode**. S01-DIA e bloqueio/prompt S01-INT têm evidência automatizada; revisão independente concluída sem achados. Cena/prefabs, legibilidade final e roteiro integrado na tarefa 5.

Tarefa 5: [registro](sprint-01-task-05-progress.md) e [evidências](sprint-01-task-05-evidence.json). Foundation/prefabs persistidos; 8/8 verificações ao vivo de faces/cantos, duas reentradas e UI nas duas resoluções. Regressão 17/17 EditMode + 100/100 PlayMode. Revisão independente concluída sem achados.

A verificação assistida da cena integrada foi executada na tarefa 5; o roteiro humano completo e o aceite da equipe permanecem na tarefa 6. A conclusão da tarefa 1 não conclui o aceite integrado nem a sprint.

Ao validar, registrar requisito, teste/roteiro, resultado, versão do Editor, data, revisão testada e defeitos restantes. Resultados esperados não contam como testes executados. Evidências automatizadas e manuais se complementam.

## Definition of Done

- [ ] Critérios S01-MOV, S01-CAM, S01-INT, S01-DIA e S01-INTG atendidos.
- [ ] Testes relevantes executados com resultados registrados.
- [ ] Roteiro manual executado sem bloqueio de progressão ou controles.
- [ ] Sem erros introduzidos no Console nem referências ausentes.
- [ ] Assets e `.meta` incluídos corretamente na entrega.
- [ ] Documentação atualizada e entrega versionada/revisada pela equipe.

## Complementos da lista da equipe — 2026-10-21

Spec/plano aprovados para FE-03, FE-04 e FE-05, implementados na branch `codex/fe-03-04-05`. [Registro de execução](sprint-01-fe-03-04-05-progress.md) e [evidências](sprint-01-fe-03-04-05-evidence.json).

- FE-03: paredes da Foundation em Tilemap/Composite; contatos, emendas e recuo foram verificados em Play Mode antes da aposentadoria da cena.
- FE-04: limites opcionais considerando o enquadramento; testes de dois aspectos e sala menor.
- FE-05: ponto na direção da entrada, retenção ao parar e bloqueio no diálogo; ordenação de Move/E/Escape e contato físico testados.

Regressão completa: 51/51 EditMode e 123/124 PlayMode. A falha preexistente de sprite nulo em PlazaFountain permanece; os testes dos complementos e a Foundation integrada passam. Commit/push e PR para development autorizados pelo usuário após a verificação. Sem merge, build ou aceite humano nesta entrega. S01-06 e a Definition of Done da sprint permanecem pendentes.
