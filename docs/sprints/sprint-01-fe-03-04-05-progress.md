# Sprint 1 — FE-03, FE-04 e FE-05

Data: 2026-10-21. Branch: `codex/fe-03-04-05`, criada a partir de `development`. Spec e plano aprovados pelo usuário; execução nativa. Unity 6000.5.9f1. [Spec](../specs/sprint-01-fe-03-04-05.md), [plano](../superpowers/plans/2026-10-21-fe-03-04-05.md), [decisão](../decisions/ADR-005-sprint-01-fe-complements.md), [evidências por caso e hashes](sprint-01-fe-03-04-05-evidence.json).

## Entrega

| Requisito | Implementação | Evidência |
| --- | --- | --- |
| FE-03 | Foundation: quatro paredes substituídas por TilemapCollider2D + CompositeCollider2D sólido com Merge e Rigidbody2D estático | 3/3 FoundationRoomTests: persistência, oito contatos/recuos de faces/cantos/emendas e enquadramento nas bordas |
| FE-04 | CameraFollow: limites retangulares opcionais no Inspector, clamp pelo enquadramento ortográfico, preservação de Z/offset e centralização do eixo quando a sala é menor | 8/8 CameraRoomBoundsTests + 7/7 CameraFollowTests; sala real em 16:9 e 4:3 |
| FE-05 | Ponto a 0,5 unidade na direção normalizada da entrada; retém direção ao parar, inicia para baixo e congela durante diálogo | 17/17 InteractionDirectionTests: quatro direções/diagonais, distância configurável, contato físico com parede, diálogo e ordens de eventos |

`FoundationInputRouter` entrega a intenção permitida; `PlayerInteraction` mantém direção/ponto e seleção circular por distância. `PlayerInputReader` entrega E e Escape em ordem numa fila ao final do update do Input System, após processar Move. Assim, dois eventos no mesmo ciclo usam a direção atual sem inverter E/Escape. A fila é limpa ao desativar ou perder foco, e a assinatura é removida em OnDisable. Não há segundo consumidor das teclas.

A autoria foi executada pelo Editor com `AgentScripts/FoundationRoomUpgrade.cs`; nenhum YAML foi inventado manualmente. Grid de células unitárias e escala 0,5 mantém sprite e collider no mesmo tamanho. As faces internas das paredes continuam x=±11,75/y=±7,75; contorno externo e limites da câmera x=±12,25/y=±8,25. Obstáculo central, atores, diálogo e nomes dos prefabs foram preservados. A PracaTeste permanece sem limites de câmera habilitados e não recebeu conversão em Tilemap.

## Execução dos testes

Comandos executados pela CLI com `--proxy-disable`, pois o proxy impedia descoberta do servidor local. `unity command run_tests --caller plugin --skill unity-cli --mode editor` retorna o resultado completo; PlayMode usou `--mode playmode --async_tests true` e resultado concluído em `test_status`. Retorno inicial assíncrono não contou como aprovação.

| Etapa | Resultado |
| --- | --- |
| Baseline EditMode | 43/43 |
| Baseline PlayMode | 102/103; falha preexistente descrita abaixo |
| Limites RED | 1/8 EditMode; 0/1 integração |
| Limites GREEN | 8/8 EditMode; 7/7 câmera PlayMode |
| Direção RED/GREEN inicial | 0/11 → 11/11 |
| Sala RED | 0/3, Tilemap e limites ausentes |
| Sala GREEN | 3/3 |
| Revisão: E antes de Move em eventos separados | RED 1/2; caso E→Move falhava; GREEN na suíte final |
| Revisão: E seguido de Escape no mesmo update | RED 16/17 direção; caso E→Escape falhava; GREEN 17/17 |
| Regressão final EditMode | **51/51**, sem ignorados/inconclusivos |
| Regressão final PlayMode | **123/124**, sem ignorados/inconclusivos; única falha preexistente |

FoundationSceneTests passa 8/8, incluindo referências, abertura/avanço/cancelamento, bloqueio de mundo/movimento, reativação e recarga. O objeto da fixture de exclusividade foi reposicionado para continuar mais próximo que o NPC em relação ao novo ponto direcional, mantendo todas as assertions de cor e contagem. A fixture da Praça aproxima o player do portão pelo collider deslocado, pelo lado interno; isso é adaptação da aproximação, não correção da falha de sprite.

## Limitação de regressão preexistente

`InvestigationFlowTests.FullPlazaLoopRecoversTheMemoryAndOpensTheGate` já falhava na baseline com NullReferenceException em `Renderer("PlazaFountain").sprite.name`, antes de interagir com o portão. A primeira descrição durante a investigação atribuiu a falha ao portão incorretamente; a linha/stack confirmaram o sprite nulo da fonte. A falha final é a mesma. Não foram alterados sprites nem a cena PracaTeste para ocultá-la; o loop completo dessa cena continua sem validação nesta entrega.

## Inspeção e revisão

Foundation reaberta do disco, salva e fora de Play Mode: 0 scripts ausentes, sprite do tile presente, Composite com 2 caminhos e corpo estático, limites habilitados e ponto local (0;−0,5;0). Console atual: compilationFailed=false, 0 erros e 0 avisos; isso não apaga a falha de teste registrada. Metas presentes e sem GUIDs duplicados; `git diff --check` do código/documentação sem problemas. Ao preparar os arquivos novos para commit, o Git apontou espaços finais nos três campos vazios do `.meta` do tile, gerado pelo Unity; a serialização original foi preservada.

Revisão independente, somente leitura, sem execução de Unity pelo revisor. Dois achados de ordenação foram reproduzidos com RED e corrigidos; revisão final sem novos achados acionáveis. Os resultados são do agente principal. Não houve aceite humano com teclado físico nem avaliação visual subjetiva final.

Alterações locais preexistentes em .vscode, Packages, ProjectSettings e LocalWorkspace foram preservadas. Stage permanece vazio. Git LFS não está disponível no ambiente; hooks/configuração foram preservados. Na verificação inicial, sem build, commit, push ou merge. Em seguida, o usuário autorizou commit, push desta entrega e abertura de PR para development; a falha preexistente deve constar no PR. A sprint e o aceite da equipe não foram marcados concluídos.
