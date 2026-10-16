# Tarefa 5 — Foundation integrada

Plano: [tarefa 5](../superpowers/plans/2026-10-15-sprint-01-task-05-foundation-scene.md). Spec S01-INTG e integração de MOV/CAM/INT/DIA. Execução nativa autorizada em 2026-10-15; base 92b1b49, branch development, stage inicial vazio. Revisão independente concluída sem achados Critical/Important/Minor, no intervalo 92b1b49..cbd3d8a.

## Entrega e uso

Abrir `Assets/Scenes/Foundation.unity` diretamente no Unity 6000.5.9f1 e entrar em Play Mode. WASD/setas movem; E interage/conversa/avança; Escape cancela diálogo. Player ciano, Caio roxo e objeto laranja têm nomes visíveis. O objeto alterna para amarelo; completar ou cancelar conversa libera controles. Reentrar/recarregar reinicia o estado.

Criados sprite/material próprios, conteúdo CaioFoundation com as três falas aprovadas e prefabs Player/Caio/InspectableObject. Prefabs contêm referências internas persistentes; os slots externos de sessão/prompt são preenchidos nos overrides da Foundation. Router/NPC/view compartilham um DialogueController. Canvas overlay, roots filhos inicialmente ocultos e instruções em português, sem outro consumidor de entrada. Chão, quatro paredes e obstáculo central usam física 2D. Nenhum script runtime novo ou modificado.

Auxiliares `AgentScripts/FoundationAssetSetup.cs` e `FoundationSceneSetup.cs` executam autoria no Editor e não são dependências runtime. Assets existentes são preservados em reexecuções; não regeneram GUIDs. InputActionReference usa subassets persistentes de FoundationControls, sem editar os controles nem criar referências temporárias nos prefabs.

Commits: `6ff1a9e` prefabs/conteúdo, `f258c6f` cena/testes integrados. A revisão testada está identificada por SHA-256 dos arquivos em [evidência estruturada](sprint-01-task-05-evidence.json).

## Testes e diagnóstico

| Etapa | Resultado real |
| --- | --- |
| Baseline | 13/13 EditMode + 93/93 PlayMode |
| Prefabs RED | 0/3; conteúdo/prefabs ausentes |
| Prefabs GREEN inicial | 3/3 |
| Cena RED | 0/7; Foundation ausente |
| Primeira integração | 0/7; fixture de entrada e consulta de proveniência precisaram correção |
| Cena GREEN | 7/7 |
| Prefabs + proveniência salvos | 4/4 EditMode |
| Regressão final | **17/17 EditMode + 100/100 PlayMode** |

Rodadas finais sem falhas, ignorados ou inconclusivos. Compilação completed/failed=false/errors=[] antes dos testes. Relatórios por caso estão na evidência JSON. Os testes carregam a cena por caminho, sem Build Settings, e verificam referências, UI, teclado, cor, exclusividade, física real, câmera, recarga e contagens exatas após reativação.

O primeiro erro de compilação CS0234 mostrou a dependência direta de Unity.InputSystem no teste EditMode; acrescentada referência ao asmdef existente, sem pacote novo. Não contou como RED.

A integração inicial preparava teclado no SetUp NUnit e carregava cena no UnitySetUp. Diagnóstico comprovou controles ligados a outro Keyboard (key=1/action=0) e rebind com dispositivo null; a ordem real foi conferida em TestCommandBuilder do Test Framework instalado: UnitySetUp envolve e antecede SetUp NUnit. As hipóteses intermediárias de incompatibilidade/defeito do pacote foram descartadas. A fixture final usa Input System nativo, teclado virtual criado antes da carga, refs persistidas reais, restrição runtime e restauração no UnityTearDown/finally. Proveniência de prefab é verificada em EditMode; no PlayMode a consulta retorna vazia, embora os vínculos persistidos estejam corretos. Nenhuma expectativa de gameplay foi relaxada.

## Verificação visual e ao vivo

Game View real selecionada por API pública PlayModeWindow, sem reflexão privada do Editor. Screen.width/height confirmaram **1920×1080 e 1280×720**; capture_game_view source=screen inclui Canvas overlay. Capturas inspecionadas com view_image: as três falas, acentos, nome, instruções e prompt aparecem completos e legíveis nas duas resoluções. Dimensões e hashes das imagens constam no JSON; não são screenshots apenas ampliados/reduzidos.

- [Visão geral](evidence/task-05/foundation-overview.png).
- [Diálogo 1920×1080](evidence/task-05/foundation-1920x1080.png) e [1280×720](evidence/task-05/foundation-1280x720.png).
- [Prompt 1080p](evidence/task-05/prompt-1920.png) e [720p](evidence/task-05/prompt-720.png).
- Falas segunda/terceira nas duas resoluções também estão em evidence/task-05.

Probe transitório em Play Mode acionou teclado virtual pelo Input System nativo nas quatro faces e quatro cantos do obstáculo real. **8/8** contatos/recuos aprovados; distância de contato próxima de -0,005 (dentro da tolerância 0,05), recuo aproximado 1,08 unidade. Câmera amostrada após renderização: **616 frames**, erro XY máximo **0**, durante o movimento. A primeira tentativa estacionária, com Editor sem foco, falhou e foi descartada; não foi usada para aprovar câmera. Repetição usa bypass de foco somente no probe e restaura devices/updateMode/editorInputBehavior/backgroundBehavior; fonte e resultados estão no JSON.

Executadas duas saídas/entradas reais em Play Mode após alterar cor e deixar conversa na segunda fala. Ambas reiniciaram player(-5,0), cor original, controles ativos e sessão fechada; nova conversa começou na primeira fala. Foundation foi reaberta do disco, limpa. As dimensões anteriores da Game View (838×543) foram restauradas por API pública ao terminar.

## Decisões efetivas e preservação

Ruling: reutilizar checkout development acordado para usar o Editor aberto — evita nova importação e mantém ambiente do usuário — custo: sem isolamento adicional.

Ruling: adicionar Unity.InputSystem somente ao asmdef EditMode existente — erro CS0234 demonstrou dependência direta do teste de referência persistida — custo: dependência explícita adicional apenas na assembly de testes.

Ruling: verificar proveniência de prefab em EditMode e isolar teclado apenas durante a fixture de cena — comportamento das APIs conferido no Editor — custo: entrada física humana não é coberta por esses testes.

Ruling: usar UnitySetUp/UnityTearDown com Input System real e restauração explícita, substituindo a preparação fora de ordem — refs da cena continuam reais, sem clones ou mudanças em gameplay — custo: manutenção da limpeza de devices/settings na fixture. Substitui as hipóteses intermediárias documentadas no diagnóstico, sem afirmar bug no pacote.

Task-done valida o relatório assíncrono já concluído; retorno inicial exit 0 de run_tests não é evidência de aprovação. Evita repetição de suíte sem mudança. GUIDs únicos, metas presentes; SampleScene e FoundationControls preservados byte a byte. Assets de captura temporários gerados pelo comando foram copiados byte a byte para docs e removidos pelo Editor, sem incluir PNGs de evidência no conteúdo do jogo.

Console final: compilationFailed=false, compiling=false, **0 erros e 0 avisos atuais**. Histórico do Pipeline mantém 48 erros e 35 avisos acumulados, incluindo tarefa 3 e diagnósticos/rodadas de fixture desta tarefa; não foram ocultados. Sem erro atual no fluxo aprovado. Física global sem diff ao final.

Preservados fora dos commits: alterações preexistentes em .vscode, Packages, ProjectSettings e LocalWorkspace.unity/meta. Stage inicial vazio; sem push/merge. Nenhuma modificação dos recursos TMP oficiais, render pipeline ou Build Settings nesta entrega.

## Limites

S01-INTG tem cena/prefabs, testes e inspeção visual assistida no Editor. Não declarar teclado físico humano, conforto subjetivo da câmera ou build standalone como executados. O roteiro humano completo, consolidação de evidências e aceite/revisão da equipe permanecem na tarefa 6; a sprint não foi marcada concluída.

## Revisão final e encerramento

Revisor independente em contexto limpo, somente leitura, conferiu os cinco focos do plano, 29 hashes de implementação e nove capturas. Os relatórios sustentam 17/17 EditMode e 100/100 PlayMode. Nenhum achado crítico, importante ou menor; nenhuma rodada de correção e nenhum menor adiado. O revisor não executou Unity; a execução é a registrada pelo agente principal.

Ruling: Teclado físico e conforto subjetivo da câmera — manter aceite humano na tarefa 6; testes virtuais, imagens e métrica de câmera têm escopo explícito — custo se errado: ergonomia e experiência humana ainda dependem da equipe.

Ruling: Build standalone — não declarar validado, pois não foi executado e não pertence ao plano da tarefa 5 — custo se errado: comportamento fora do Editor ainda não demonstrado.

Ruling: Alterações locais preexistentes — preservar Packages/ProjectSettings/.vscode/LocalWorkspace fora dos commits e declarar ambiente dos testes — custo se errado: reprodução em outro ambiente depende das configurações da equipe.

Entrega local preservada em development, sem push/merge. Documentação posterior à revisão não altera código/assets testados. Workspace temporário desta tarefa será removido após arquivar todos os resultados/decisões, sem tocar outras tarefas. A Foundation permanece aberta no Editor, salva e fora de Play Mode.
