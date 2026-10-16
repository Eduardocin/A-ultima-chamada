# Tarefa 4 — execução e evidências

Plano: [NPC e diálogo linear](../superpowers/plans/2026-10-15-sprint-01-task-04-dialogue.md). Spec: S01-DIA e prompt/bloqueio de S01-INT. Autorizada em 2026-10-15, método nativo. Base `1203263`, branch `development`, stage inicial vazio. Revisão independente final pendente nesta revisão inicial.

## Implementação

- `DialogueData`: nome/falas serializados em ScriptableObject, valida conteúdo e copia array de entrada. Estado da sessão não modifica conteúdo.
- `DialogueController`: snapshot das falas válidas, abertura/avanço/fechamento, eventos e fala atual; fechamento idempotente em OnDisable. Sem dependências de UI/player/NPC.
- `NpcInteractable`: mesmo IInteractable do objeto; prompt Conversar, referências explícitas e revalidação. NPC ou dados destruídos não interrompem snapshot aberto.
- `DialogueView`: nome/texto TMP, painel oculto inicialmente, sincronização em OnEnable e assinaturas simétricas. Desabilitar a view só esconde o painel; não avança/fecha sessão.
- `FoundationInputRouter`: único destino por E, Escape fecha; bloqueio imediato de física/interação/prompt e restauração da intenção mantida. Fecha antes de desassinar; limpeza não depende de movement existir.

Leitor, ações, movimento, seleção, pacotes e recursos TMP existentes preservados. Nenhum asset persistente de conteúdo, prefab ou cena final criado nesta tarefa. A UI dos testes é temporária e usa TMP Essentials existentes.

## Validação executada no Editor

Unity 6000.5.9f1, Editor conectado via Pipeline/CLI fora do sandbox e auto-tick. Cena LocalWorkspace previamente salva; nenhum seletor modal nesta execução. Aguardar compilação completed/failed=false/errors=[] antes de cada rodada. Testes de teclado usam InputTestFixture e ações clonadas, com ticks manuais em PlayMode e restauração dos dispositivos no teardown.

| Etapa | RED observado | GREEN |
| --- | --- | --- |
| Baseline | — | 3/3 EditMode + 64/64 PlayMode |
| 4A dados/sessão | 0/10; TryOpen false e eventos ausentes | 10/10 EditMode |
| 4B NPC/view | 0/10 por painel inicialmente visível; após ocultação inicial, 0/10 por NPC/view ausentes | 10/10 PlayMode |
| 4C entrada/controles | 4/19; avanço, fechamento e bloqueio ausentes | 19/19 PlayMode |
| Regressão final | — | **13/13 EditMode + 93/93 PlayMode** |

Todas as execuções finais têm zero falhas, ignorados ou inconclusivos. Contagens exatas verificam abertura/avanço/fechamento e chamadas ao mundo, incluindo E que fecha com outro alvo mais próximo. W mantido retoma no próximo tick físico sem novo Update do roteador. Desabilitar componente, GameObject ou destruir controlador libera controles; desabilitar roteador fecha antes de perder assinaturas, inclusive sem movement. View/roteador habilitados após conversa aberta sincronizam estado.

Resultados por caso, comandos, ambiente, RED/GREEN e SHA-256 dos scripts testados: [evidência estruturada](sprint-01-task-04-evidence.json). Revisão testada: working tree sobre `1203263`, identificada pelos hashes. Console final: compilationFailed=false, compiling=false, zero erros e zero avisos atuais. O histórico do Pipeline mantém erros resolvidos da tarefa 3, avisos temporários de stubs RED e avisos de rede/conta Unity AI; não foram apagados para mascarar ocorrências.

## Decisões e processo

Ruling: manter checkout development já acordado na sessão para usar o Editor aberto — preserva ambiente de importação e alterações locais — custo se errado: não há isolamento adicional.

Ruling: task-start/task-done exigem headings Task N, mas plano usa Execução 4A/4B/4C — extrair briefs por seção e registrar resultados equivalentes manualmente — custo se errado: bookkeeping depende da conferência do executor.

A fixture de referência de controlador ausente foi ajustada para usar alvo contador de mundo; ausência de controlador no roteador preserva o fluxo de interação da tarefa 3 e não permite fechar sessão de outro objeto desconhecido. Isso corrige expectativa da fixture, sem mudar contrato de produção. Helper compartilhado de montagem temporária permanece em DialoguePresentationTests; nenhum helper runtime permanente foi adicionado.

## Limites e entrega

Componentes de S01-DIA e integração de prompt S01-INT têm evidência automatizada; não declarar aceite visual/integrado da sprint. Foundation, CaioFoundation.asset, prefabs, legibilidade em 1920×1080/1280×720, teclado físico e recarga ficam na tarefa 5. Build standalone não executado. A entrega/revisão da equipe continua exigida para a sprint.

Preservar fora do commit: .vscode/settings.json, Packages/manifest.json, Packages/packages-lock.json, ProjectSettings/EditorBuildSettings.asset, ProjectSettings/ProjectSettings.asset, ProjectSettings/Packages/com.unity.ai.assistant/Settings.json, ProjectSettings/SceneTemplateSettings.json e Assets/Scenes/LocalWorkspace.unity/meta. Stage inicial vazio; nenhuma alteração alheia será incluída. Física global não foi modificada nesta tarefa; diff de Physics2DSettings vazio após testes.
