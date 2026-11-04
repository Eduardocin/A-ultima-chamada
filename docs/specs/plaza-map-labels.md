# Praça V2 — remover nomes de regiões

Decisão aprovada pelo pedido do usuário em 2026-11-01.

- MAP-LABEL-01: ocultar os cinco rótulos de cenário: Fonte central, Jardim, Comércio (provisório), Investigação (provisório) e Saída (sem transição).
- MAP-LABEL-02: conservar a interface de pistas, objetivos, diálogos e instruções de controle.

Plano: identificar os `TextMesh` em `Plaza/Region_*`; desativar somente seus objetos pelo Editor com `AgentScripts/PlazaMapLabelsCleanup.cs`; salvar `Assets/Scenes/PlazaTerrainV2Prototype.unity`; conferir os cinco estados inativos e comparar capturas do mapa no Editor. Nenhuma dependência ou regra de jogo nova. Sem bateria de testes ou percurso pelo mapa.

Evidência de MAP-LABEL-01/02: execução do helper pelas APIs do Unity Editor, cena salva e cinco objetos `Region_*` inativos. Captura `docs/evidence/plaza-label-cleanup/after.png` inspecionada visualmente; os nomes de regiões não aparecem. O diff dessa remoção altera apenas os cinco estados de ativação, sem editar componentes da interface. Registro antes/depois em `docs/evidence/plaza-label-cleanup/inspection.txt`; nenhuma bateria automatizada ou percurso executado.
