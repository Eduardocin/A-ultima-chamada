# Torre — preparação de commit

Data: 2026-11-17. Branch: `codex/torre`. Base: `788eef9977c715fbf2128da76e3174839c4d0bb3`.
Status: fix aplicado e validação dirigida aprovada; aceite visual final concedido pelo usuário em 2026-11-17. Nenhum commit, push ou merge realizado.

## Escopo incluído

- Cena `Tower.unity` e `.meta`, arte Before/After, piso derivado, materiais locais, sequências PixelLab e dependências da Helena.
- Tiles e conteúdo narrativo de `Investigation/Tower`.
- Reprodução por quadros e apresentação narrativa (`TowerSpriteSequence` e `TowerAnimationPresentation`).
- Testes atuais da Torre, specs, plano, ADR-012, referências e evidências.
- Regra `/.superpowers/` para excluir backups e auxiliares locais.

A base da Torre ainda não estava versionada; suas dependências precisam acompanhar a cena para permitir um checkout novo.

## Fora do conjunto

Preservados sem incluir: alterações da Cafeteria, ProjectSettings, SceneTemplateSettings, `Assets/Scripts/New Sprite.png` e outros documentos/auxiliares externos à Torre. Não houve limpeza indiscriminada do working tree ou do stage.

Conforme autorização do usuário, 15 arquivos foram arquivados em `.superpowers/archived-tower-authoring-20261117/`, fora de `Assets` e do commit: os três builders/importadores da Torre, dois efeitos legados substituídos, seus testes antigos, o entry point temporário do reparo (todos com `.meta`) e a cópia de `TowerSceneSetup` em `AgentScripts`. O arquivo local `manifest.json` registra caminhos e hashes para recuperação. Os dois componentes de runtime atuais e seus testes permanecem na entrega.

## Fix dos bloqueadores encontrados na revisão

1. **Pickup e UI ausentes:** restaurados somente `ClueParchment` e `NarrativeUI` a partir de um snapshot salvo pelo Unity. As referências foram remapeadas para os componentes atuais; o pergaminho acompanha a posição atual da mesa de cartografia. A edição usou a API do Editor em batch, sem interface e sem inventar YAML.
2. **Vínculos órfãos:** recuperado o vínculo visual do pergaminho, removidos 13 bindings de sprites ausentes, dois targets de material e cinco sequências sem suporte; removida também a sombra da escada ausente. Os três componentes legados desativados foram retirados antes de arquivar seus scripts. As demais remoções e a composição atual foram preservadas.
3. **Builder sobrescrevia o piso ampliado durante captura:** o caminho de reconstrução foi retirado do projeto, conforme a nova decisão de escopo. O teste do piso agora exige que cada tile pintado pertença aos 16 pares registrados, além das 768 células.

O teste dirigido reproduziu primeiro a ausência do pickup (esperado 1, encontrado 0). A comparação estática entre backup pré-fix e cena salva conferiu 126 transforms existentes sem alterações de posição, rotação, escala ou parent.

O diagnóstico de percurso identificou que o waypoint antigo `(-12, -5.5)` ficava dentro do collider de `CornerFlowerPlanterSW` (centro `(-12.05, -5.88)`, extents `(0.56, 0.40)`). Os waypoints inferiores foram ajustados para os corredores em `(-11, -4.5)` e `(11, -4.5)`, mantendo a prova por movimento e colisões reais e preservando o mapa. O fluxo completo de coleta/reconstrução já havia passado antes desse ajuste.

## Verificação

Resultados finais: **20/20 EditMode e 11/11 PlayMode**, registrados em [fix-validation.json](../evidence/tower-visual-revision-2026-11-16/fix-validation.json). A rodada dirigida cobre EditMode `Tower`, PlayMode `TowerVisualRevisionSceneTests` e `InvestigationFlowTests`, além da auditoria de dependências, `.meta` e preservação dos fontes.

Os resultados históricos 23/23 EditMode e 7/7 PlayMode e as capturas anteriores continuam como histórico; não validam por si a cena atual. A retirada dos testes dos efeitos substituídos altera a contagem esperada de EditMode.

## Pendências de entrega

- [x] Validação dirigida da cena salva: 20/20 EditMode, 11/11 PlayMode; 144 fontes/metadados e três arquivos externos ao escopo preservados.
- [x] Aceite visual final da montagem e das animações concedido pelo usuário em 2026-11-17; commit e push autorizados.
- Rodada completa do projeto e build standalone não fazem parte das evidências desta correção.
- Commit e push da branch `codex/torre` autorizados; merge permanece separado.

[Resumo das evidências](../evidence/tower-visual-revision-2026-11-16/README.md). [Decisão de escopo](../decisions/ADR-013-tower-visual-revision.md).
