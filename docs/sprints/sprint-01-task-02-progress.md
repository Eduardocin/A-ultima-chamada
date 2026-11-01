# SDD ledger — plan: docs/superpowers/plans/2026-10-15-sprint-01-task-02-camera.md

## Escopo e base

Execução da tarefa 2 autorizada pelo usuário em 2026-10-15, método nativo recomendado na revisão do plano. Requisito: S01-CAM. Base: `f027472`, branch `development`.

Ruling: manter checkout existente para usar o mesmo projeto no Editor, seguindo o fluxo registrado da tarefa 1 — evita duplicar projeto/importação — não oferece isolamento em outro checkout.
Ruling: usar este registro durável em vez dos scripts auxiliares SDD, cujo parser pressupõe tarefas com títulos diferentes — o plano tem uma entrega com três etapas — acompanhamento e conclusão serão conferidos manualmente.

Alterações preexistentes preservadas: `.vscode/settings.json`, `Packages/manifest.json`, `Packages/packages-lock.json`; documentos do planejamento da tarefa 2 ainda não versionados. Stage vazio na retomada. Não incluir alterações de pacotes/configurações na entrega.

## Pre-flight

- Tarefa 1 → 2: player já usa interpolação de Rigidbody2D; câmera consumirá `Transform.position`, sem alterar movimento.
- Tarefa 2 → 5: `SetTarget(Transform)` e referência serializada serão ligados na Foundation. Integração e aceite visual continuam pendentes na tarefa 5.
- Skills executing-plans, TDD, using-git-worktrees, Unity CLI e verification-before-completion lidas. Testes usam expectativas literais para detectar falta de acompanhamento, uso incorreto de Z/offset, referência destruída e recaptura indevida de profundidade.

## Etapa 1 — preparação de RED

Seis testes PlayMode escritos antes do acompanhamento. Classe mínima `CameraFollow` contém somente campos e assinatura sem comportamento para permitir execução compilável do RED; não é a implementação final.

CLI `unity` ausente do PATH, inclusive em comando fora do sandbox. Busca local não encontrou executável CLI; encontrou os Editors 6000.0.81f1 e 6000.5.9f1. Download do instalador recusado pelo usuário na tentativa anterior; decisão preservada. Solicitado caminho da CLI instalada. Nenhum Editor adicional iniciado.

Pendente: executar e observar RED no Editor, implementar acompanhamento, executar GREEN/regressão, inspecionar Console, revisar e versionar seletivamente. Nenhum teste desta tarefa foi executado até este registro; não há evidência de aprovação. `.meta` devem ser gerados pelo Unity.

## Retomada após instalação da CLI

Usuário instalou a CLI e forneceu `unity status` com o Editor correto em estado ready. Nesta sessão, CLI 1.0.0-beta.13 (atual conforme self-update --check) encontra PID 8381 e projeto correto, mas `status` retorna STATUS_PIPELINE_LOAD_PENDING e `pipeline list` informa servidor inacessível. Mesmo resultado fora do sandbox e após espera de prontidão. O arquivo de descoberta `Library/Pipeline/.unity-pipeline-port` está ausente; não foi criado artificialmente. Solicitado ao usuário iniciar o servidor pelo menu Window/Pipeline/Start Server.

Unity já gerou os `.meta` dos scripts e da pasta Camera. Ainda não há resultado RED/GREEN.

Após reinício pelo usuário, log confirma servidor na porta 7800 e consulta HTTP fora do sandbox recebe Unauthorized (servidor ativo, autenticação exigida). A CLI no sandbox não enxerga o processo Unity; hipótese: seu descarte de descritores com PID aparentemente inexistente remove a descoberta antes da chamada escalada. Solicitado novo reinício para testar exclusivamente chamadas da CLI fora do sandbox. Não desabilitar autenticação nem fabricar descritor.

Novo reinício e uso exclusivo da CLI fora do sandbox restabeleceram conexão pronta. Auto-tick já habilitado em 16 ms. Nenhuma dependência instalada pelo agente.

## RED observado e implementação

`unity command run_tests --mode playmode --filter CameraFollowTests --async_tests true --caller plugin --skill unity-cli --format json`, com resultado concluído em `Temp/pipeline_test_status.json`: **6 testes, 1 passou, 5 falharam**, sem ignorados/inconclusivos. Falhas de assertions em AppliesConfiguredXYOffset, DestroyedTargetKeepsLastPosition, FollowsXYAndPreservesInitialZ, ReenableResumesWithoutRecapturingDepth e SwitchingAndClearingTargetPreservesDepth: câmera permaneceu em `(0,0,-10)` em vez de acompanhar XY. MissingTargetKeepsCameraPosition passou, conforme permitido para o teste defensivo.

Relatório bruto RED copiado para `Temp/task02-camera-red.json` (local, não versionado). Implementado em seguida: captura de Z em Awake, atribuição em SetTarget e acompanhamento XY+offset em LateUpdate com verificação de null de Unity. Aguardando GREEN.

## GREEN e regressão concluídos

- Compilação: `unity command recompile`, seguida de `recompile_status`: completed, failed=false, errors=[], compilationFailed=false.
- CameraFollowTests: **6/6 aprovados**, zero falhas/ignorados/inconclusivos; resultado concluído lido por `test_status`, bruto local `Temp/task02-camera-green.json`.
- Regressão EditMode: `unity command run_tests --mode editor --caller plugin --skill unity-cli --format json`: **3/3 aprovados**, zero falhas/ignorados/inconclusivos.
- Regressão PlayMode sem filtro: `unity command run_tests --mode playmode --async_tests true --caller plugin --skill unity-cli --format json`, aguardando `test_status` concluído: **35/35 aprovados**, zero falhas/ignorados/inconclusivos. Bruto local `Temp/task02-play-green.json`.
- Todos os comandos de controle do Editor usaram `sandbox_permissions=require_escalated` após restabelecer a conexão. Editor 6000.5.9f1; CLI 1.0.0-beta.13. Nenhum segundo Editor, pacote novo ou alteração de configuração global pelo agente.
- Evidência versionável por teste: [sprint-01-task-02-evidence.json](sprint-01-task-02-evidence.json), inclui resultados RED/GREEN e regressão. Revisão testada: working tree da tarefa sobre `f027472`.
- `console_status` após testes: compilationFailed=false, compiling=false, consoleErrors=0 e consoleWarnings=0. Buffer histórico do Pipeline: zero erros e dois avisos `Account API did not become accessible within 30 seconds`, originados em Unity.AI.Toolkit.Accounts, sem relação com a câmera. Não foram ocultados nem corrigidos como parte desta tarefa.
- `.meta` gerados pelo Unity e pareados com pasta/script/teste; revisão independente confirmou GUIDs sem duplicação. Nenhuma cena/prefab foi criada ou alterada nesta entrega; não há referências serializadas de cena novas para aceitar.

## Revisão final

Skill requesting-code-review aplicada; revisão independente em contexto limpo por subagente, somente leitura, de CameraFollow, testes, `.meta`, spec e plano. Resultado: nenhum achado Critical, Important ou Minor; nenhuma correção necessária. Revisor verificou relatório GREEN, mas não executou testes próprios; a regressão foi executada pelo agente principal.

Ruling: aceite visual de visibilidade/enquadramento/tremor continua na tarefa 5, conforme plano e spec — exige Foundation com player interpolado — a qualidade visual ainda não foi demonstrada.
Ruling: alterações locais em pacotes, ProjectSettings e `.vscode` ficam fora do commit desta entrega — preserva o trabalho alheio e os limites da tarefa — sua revisão e versionamento permanecem com a equipe. A suíte passou sobre o ambiente local atual, com essas alterações presentes.

Sem achados menores adiados. Rulings anteriores de checkout existente e registro manual permanecem válidos. Não houve push, merge ou mudança de branch.

## Entrega

Task 2: complete quanto a código e validação automatizada: câmera 6/6, regressão 3/3 EditMode + 35/35 PlayMode. S01-CAM tem implementação e evidências automatizadas; o aceite integrado/visual permanece pendente na tarefa 5. Tarefas 3 a 6 não foram executadas.

Commit seletivo previsto: `feat: add foundation camera follow`. Inclui câmera/testes com `.meta`, plano detalhado, vínculo no plano da sprint, README, backlog e evidências. Configurações locais preexistentes e alterações observadas do Editor em EditorBuildSettings, ProjectSettings, SceneTemplateSettings e configuração do Unity AI ficam preservadas fora do stage da entrega.
