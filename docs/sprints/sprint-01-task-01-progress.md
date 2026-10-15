# SDD ledger — plan: docs/superpowers/plans/2026-10-15-sprint-01-foundation.md

## Escopo e base

O usuário autorizou executar somente a tarefa 1. Método: execução nativa nesta conversa.
Base: `8801397`; checkout limpo em `development` no início.
Baseline: Unity Pipeline `list_tests --mode all` retornou 0 testes.

Ruling: usar o checkout existente em development — permite validar no Editor já aberto, sem duplicar projeto/importação; a main permanece separada — o custo é não isolar alterações em outro checkout.
Ruling: a instrução de executar continuamente se aplica somente à tarefa solicitada — tarefas 2 a 6 não foram autorizadas nesta rodada — o restante da sprint continua pendente.
Ruling: scripts auxiliares das skills são Bash e o plano usa títulos em português; manter registro equivalente neste documento — não introduzir dependência de shell no projeto — a equivalência do registro será conferida manualmente.

## Pre-flight

- Tarefa 1 → 3: roteador receberá PlayerInteraction na tarefa 3; não referenciar tipo inexistente agora.
- Tarefa 1 → 4: SetControlEnabled e entrada press-only serão consumidos pelo diálogo; contratos compatíveis.
- Tarefa 1 → 5: referências serializadas serão ligadas na integração; nenhum prefab/cena é necessário nesta tarefa.
- Inicialização do Input System: o asset do template usa Hold; criar asset independente pelo Editor com o script FoundationSetup.

## Tarefa 1 — validação concluída

Testes escritos antes do comportamento. Classes mínimas sem comportamento foram declaradas para compilar as fixtures e observar falhas de assertions, sem usar erro de compilação como teste vermelho.
Conexão Pipeline restabelecida pelo usuário pelo menu Start Server; nenhum Editor adicional foi iniciado.

Infraestrutura corrigida: optionalUnityReferences já inclui TestRunner; removidas referências explícitas duplicadas. O Editor estava em Play Mode; sair antes de executar EditMode resolveu o erro de restauração de cena. Nenhum desses erros foi contado como evidência vermelha.

Ruling: testar cálculo de velocidade em função pura `CalculateVelocity(Vector2, float)` no EditMode e ciclo de vida/física no PlayMode — SendMessage de callbacks de MonoBehaviour em EditMode dispara assert interno do Unity — o cálculo fica exposto como função pública determinística.

RED: EditMode 3 testes, 1 passou e 2 falharam por velocidade zero em vez de 3/0,75; PlayMode 21 testes, 21 falhas antes da implementação. Relatórios brutos locais em Temp/task01-edit-red.json e Temp/task01-play-red.json.

No primeiro RED de PlayMode, parte das falhas físicas era infraestrutura: descarregamento assíncrono ainda não concluído entre casos. Corrigido com UnityTearDown aguardando UnloadSceneAsync; não contar essas ocorrências como falhas de comportamento.

Ruling: simular ticks de entrada manualmente nos testes de teclado — corrotinas cediam controle ao foco real da Game View e desabilitavam o teclado virtual — perda de foco permanece coberta por um teste explícito; o aceite manual com teclado físico pertence à integração.
Ruling: permitir deslizamento ao redor das quinas mantendo ausência de penetração a cada passo — física pode resolver o contato por uma das faces — não exigir coordenadas simétricas que a spec não exige.

Revisão independente identificou teclas opostas cruzadas entre WASD/setas. RED de regressão: quatro casos falharam (A+RightArrow, D+LeftArrow, W+DownArrow, S+UpArrow), velocidade/direção não zerava. Correção: único composite com bindings alternativos por direção, preservando IDs das ações e GUID do asset.

## Resultado final

Suíte completa sem filtro: **3/3 EditMode e 29/29 PlayMode**, zero falhas, zero ignorados. Resultado por teste em [sprint-01-task-01-evidence.json](sprint-01-task-01-evidence.json).

Comandos: `unity command run_tests --mode editor --caller plugin --skill unity-cli --format json` e `unity command run_tests --mode playmode --async_tests true --caller plugin --skill unity-cli --format json`, seguidos de leitura do status concluído.

Cobertura: normalização e magnitude menor, repouso, quatro direções WASD/setas, opostos no mesmo grupo e entre grupos, E/Escape press-only, perda de foco, reativação sem duplicação, roteamento, bloqueio imediato, quatro faces/quatro quinas com afastamento, ausência de deriva e simulação com atualizações de intenção em 30/60/144 Hz. As frequências são simuladas; não são um benchmark de FPS do Editor.

Revisão independente estática concluída; único achado importante corrigido e os quatro testes de regressão passaram. Nenhum achado menor adiado. O roteiro visual com teclado físico, prefab e cena Foundation fica para a tarefa 5.

Alterações observadas do Editor em ProjectSettings/EditorBuildSettings.asset, ProjectSettings/ProjectSettings.asset e SceneTemplateSettings.json são preservadas e ficam fora do commit seletivo da tarefa; não são necessárias para o movimento.

Console verificado após arquivar resultados e limpar mensagens dos ciclos vermelhos: compilationFailed=false, compilando=false, 0 erros e 0 avisos. Fechamento local em development; sem push ou merge nesta tarefa.
