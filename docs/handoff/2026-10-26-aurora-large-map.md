# Passagem — branch `codex/aurora-large-map`

Data: 2026-10-26. Para continuar o trabalho em outro agente (Codex). Leia também `AGENTS.md`: as regras de spec, aprovação, Git e Unity valem aqui.

> Continuação nesta sessão: a 3a foi implementada e as seis capturas foram aprovadas pelo usuário, com o norte em y≈16,8. A revisão independente não encontrou achados críticos/importantes. O estado atualizado está em [aurora-buildings-3a-evidence.md](../aurora-buildings-3a-evidence.md). As seções abaixo preservam o ponto inicial da passagem e não representam mais o estado atual da execução. Alterações desta continuação ainda no worktree.

## Onde está tudo

| Item | Local |
|---|---|
| Branch | `codex/aurora-large-map`, criada a partir de `codex/aurora-terrain-v2` (255e2f0). **Só local, sem push.** |
| Commits desta branch | `7c1ff92` fase 2 (hierarquia do chão, completa) · `6b0d0b8` fase 3a em andamento (WIP) |
| Pasta de trabalho (worktree) | `C:\Users\Eduar\OneDrive\Documentos\GitHub\A ultima chamada\.claude\worktrees\large-map-sprites-unity-3be9be` |
| Checkout principal | `C:\Users\Eduar\OneDrive\Documentos\GitHub\A ultima chamada`, em `codex/aurora-terrain-v2`, **sem** estas mudanças e com mudanças locais do usuário (`ProjectSettings`, `Assets/Scripts/New Sprite.png`). Não usar `reset`, `clean` ou `checkout` destrutivo nele. |
| Cena com o mapa | `Assets/Scenes/PlazaTerrainV2Prototype.unity` (salva no estado Before). `PlazaExplorationPrototype` é a cena original e não foi alterada. |
| Unity | 6000.5.9f1, URP 2D, pacote `com.unity.pipeline` 0.8.0-exp.1 |

A branch está em uso no worktree, então o Git não deixa fazer checkout dela no checkout principal ao mesmo tempo. Para continuar, trabalhe na pasta do worktree, ou remova o worktree antes de usar a branch em outro lugar (decisão do usuário).

## Estado por fase

| Fase | Situação | Documentos |
|---|---|---|
| 2 — hierarquia do chão | Concluída e revisada | [spec](../specs/aurora-ground-hierarchy.md), [plano](../superpowers/plans/2026-10-23-aurora-ground-hierarchy.md), [ADR-005](../decisions/ADR-005-hierarquia-do-chao.md), [evidências](../aurora-ground-hierarchy-evidence.md), [peças faltantes](../aurora-ground-hierarchy-missing-assets.md) |
| 3a — prédios no norte e no comércio NE | Task 1 de 6 concluída; Task 2 parada antes de rodar | [spec](../specs/aurora-buildings-3a.md), [plano](../superpowers/plans/2026-10-23-aurora-buildings-3a.md), manifesto `docs/plaza-buildings-slices.json`, pranchas em `docs/evidence/buildings-3a/` |
| 3b, 3c, 3d — jardins, mobiliário, entrada sul | Não iniciadas; cada uma precisa de spec própria aprovada | — |

### Fase 2 (pronta)

- O chão `Plaza/Grid/TerrainV2Ground` tem cor por célula: periferia, caminho, pátio e anel (raio 6,5). As cores por estado ficam em `docs/aurora-ground-hierarchy-layout.json`.
- Auxiliar: `AgentScripts/AuroraGroundHierarchy.cs`, com `Apply()`, `Tint(state)`, `Validate(state)`, `Capture(...)` e `PavedCells()`.
- Testes: `Assets/Tests/PlayMode/AuroraGroundHierarchyTests.cs`, 7 testes.
- Os 24 assets `Assets/Tiles/AuroraTerrainV2/{Before,After}/Stone/*.asset` usam `TileFlags.None` (antes era `LockColor`).

### Fase 3a (em andamento) — próximo passo exato

Task 1 feita: 71 propostas de recorte e pranchas de contato. **O usuário aprovou esta seleção, que ainda não foi gravada no manifesto** (todas as decisões estão `pending`):

- lojas: `storefront00`–`storefront04`
- telhados: `roof01`, `roof03`, `roof05`, `roof08`, `roof10`, `roof13`
- chaminés: `roof11`, `roof12`, `roof15`
- placa da Cafeteria: `extra04`
- lanternas: `extra07`, `extra08`, `extra11`
- estandartes: `extra00`, `extra02`, `extra09`
- remover fragmentos soltos das bordas (aprovado)

Task 2 do plano: os testes `Assets/Tests/EditMode/PlazaBuildingAssetsTests.cs` já foram escritos e estão **RED de propósito** (3 de 4 falham por não haver peça aceita). `Decide` e `Extract` estão escritos em `AgentScripts/PlazaBuildingAssets.cs`, mas **nunca foram executados**. Próximos comandos, com um Editor do worktree aberto:

```bash
unity command run_script --file AgentScripts/PlazaBuildingAssets.cs --entry PlazaBuildingAssets.Decide --args '[["storefront00","storefront01","storefront02","storefront03","storefront04","roof01","roof03","roof05","roof08","roof10","roof13","roof11","roof12","roof15","extra04","extra07","extra08","extra11","extra00","extra02","extra09"]]' --project-path "<worktree>"
unity command run_script --file AgentScripts/PlazaBuildingAssets.cs --entry PlazaBuildingAssets.Extract --project-path "<worktree>"
```

Depois: feche o Editor, rode `unity test --mode EditMode --filter PlazaBuildingAssetsTests` (esperado 4/4) e confira `docs/evidence/buildings-3a/review-*.png` antes e depois do tratamento de franja. Em seguida, Tasks 3 a 6 do plano: prefabs, posicionamento com 6 testes PlayMode, portão de capturas com o usuário, regressão, evidências e ADR-006.

As pranchas de contato são geradas por `AgentScripts/tools/plaza_contact_sheet.py` (Python com PIL, só lê a prancha de origem).

## Ordem combinada com o usuário

1. Terminar a 3a (prédios).
2. **Spike: água da fonte em Unity puro**, só no estado After: brilho na superfície com shader URP 2D mascarado na água e gotas com partículas 2D. Sem serviço externo. Apresentar pergunta e teste em poucas frases e obter o «ok» antes; o resultado é uma recomendação, e o que for construído fica marcado como descartável até nova aprovação.
3. **Spike: PixelLab MCP para o personagem**: ciclo de caminhada em 4 direções, comparado lado a lado com a arte atual numa cena de teste. Pré-requisitos do **usuário**: ler os termos (preço, uso comercial, tamanhos) e configurar o token ele mesmo (`claude mcp add pixellab ...`). O agente não digita chaves de API. A spec da 3a proíbe geração de imagem, então isso não entra nos prédios.
4. Se a água em Unity não agradar, testar o PixelLab animando **só a camada de água**, sem redesenhar a fonte.
5. Depois: 3b (jardins e vegetação), 3c (mobiliário), 3d (entrada sul), cada uma com spec.

## Como rodar o Unity neste worktree

- **Editor residente em batch** (para `run_script`): `"C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe" -batchmode -projectPath "<worktree>" -logFile "<worktree>/Logs/editor.log"`, sem `-quit`. Espere `unity command editor_status --project-path "<worktree>"` responder `ready`.
- **Os auxiliares rodam com `unity command run_script`.** Ele compila **um arquivo por vez**, então cada auxiliar em `AgentScripts/` precisa ser autocontido e não pode chamar outro.
- **Testes PlayMode:** use `unity test --mode PlayMode --filter <Classes>` **com o Editor residente fechado**. O `run_tests` assíncrono num Editor batch residente nunca entra em Play Mode.
- **As suítes `*VisualTests`** (teclado virtual) falham em batch (`key: 0`, `deviceCount: 1`) e precisam de Editor com janela. O percurso pelas regiões ainda está pendente por isso.
- **Nunca abra dois Editors no mesmo projeto.** Se o usuário estiver com o worktree aberto no Unity Hub, use o Editor dele (`--project-path`) ou peça para fechar.
- **Processos:** antes de encerrar qualquer `Unity.exe`, confirme pela linha de comando que ele pertence ao worktree. O PID 20536 é o Editor do usuário no checkout principal. Uma vez, encerrar processos sem conferir derrubou os import workers dele.

## Armadilhas conhecidas

- **Arquivos que o Editor reescreve sozinho:** abrir o Editor altera `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/EditorBuildSettings.asset`, `.vscode/settings.json` e cria `ProjectSettings/SceneTemplateSettings.json`. Não entram em commit. O checkout principal tem a mesma deriva.
- **`Paint` apaga as cores do chão:** `AuroraTerrainV2World.Paint(state)` e `CheckStates()` apagam as cores por célula. Depois de qualquer `Paint`, rode `AuroraGroundHierarchy.Tint(state)` e, na 3a, `PlazaBuildings.Present(state)`.
- **`Guard()` bloqueado:** `docs/evidence/aurora-terrain-v2/world/authoring-state.json` guarda o hash antigo da cena. Por isso `ApplyZone`, `IntegrateObjectStates` e `CheckStates` recusam rodar, e falta o baseline `Logs/AuroraTerrainV2World/protected-files.json`.
- **Troca de estado em runtime:** `AuroraTerrainV2VisualTests.Present` troca o estado com `SetTile`, o que provavelmente zera as cores (não verificado).
- **Franjas nas metades After:** as metades After das pranchas têm franja vermelha e amarela. O tratamento previsto só pode ser aplicado nos derivados, com limiar registrado.
- **Escala:** a escala da 3a é 48,5 PPU para todas as peças da prancha de estruturas, com pivô na base.

## Decisões do usuário registradas

- **Fase 2:**
  - D1–D5 aprovadas, com cor por célula no lugar de tint por camada (ADR-005);
  - D5: sem arte nova na fase 2;
  - blockout aprovado com o caminho do comércio começando no ponto 2;
  - cores finais aprovadas;
  - ramificações aceitas com 4 células, e a faixa de GROUND-01 passou para 2–4.
- **3a:**
  - peças recortadas das pranchas existentes, abordagem A (lojas inteiras com telhado);
  - comércio no nordeste voltado para o sul, com 5 lojas;
  - norte com 6 prédios e a Cafeteria colada à saída;
  - remoção só das `NorthTree8/10/12/14` e dos gradis cobertos.
- **Commits** sem PR e sem push, autorizados pelo usuário. Push, PR e merge continuam exigindo nova autorização.

## Pendências fora dos planos

- Rodar `AuroraTerrainV2VisualTests` e `PlazaLevelDesignVisualTests` num Editor com janela e registrar o percurso pelas regiões.
- Achados menores adiados da revisão da fase 2:
  - anel ligado só pela diagonal;
  - pontas arredondadas dos caminhos;
  - oráculo fraco em alguns testes;
  - cores sem uso na paleta da cena;
  - `SaveAssets` amplo;
  - `fromPoint` obrigatório;
  - `IsGreen` decidido por prefixo.
- Fase 1 (escala de pixel e grade escura dos tiles) e peças de chão com material próprio, conforme a lista de faltantes.
- O ledger detalhado do agente anterior está em `.superpowers/sdd/` dentro do worktree. Essa pasta é ignorada pelo Git e não vai na branch; o essencial está neste documento.

## Continuação — spike da água

O usuário aprovou e o agente executou o spike descartável em Unity puro. Cena aditiva em Assets/Experiments/FountainWaterSpike/FountainWaterSpike.unity; comparação estática/animada, shaders locais e partículas XY. Duas gravações de 72 frames/6s com avanço real, em ortho7.5 e4.4. Evidências e recomendação em [aurora-fountain-water-spike-evidence.md](../aurora-fountain-water-spike-evidence.md). Integração definitiva ainda não aprovada.

A praça estava dirty no início; preservada e copiada pelo Editor para Assets/_Recovery (caminho em setup.json do spike). Editor final fora de Play Mode, praça carregada dirty e cena experimental carregada limpa. Sete arquivos protegidos com hashes idênticos. Última repetição completa de testes da 3a não gerou relatório final e foi cancelada antes do spike; último relatório completo63/64 seguido do percurso corrigido1/1 (47pontos). Não declarar64/64. Sem commit/push/PR/merge desta continuação.

## Continuação — integração da água (2026-10-27)

Usuário aprovou `docs/specs/aurora-fountain-water.md` e executar o plano sem outra pausa. Implementados controlador local, assets de produção e prefab ligados à fonte de PlazaTerrainV2Prototype, salva em Before. Material-base e footprint preservados; snapshot282 objetos/8 hashes na integração; produção sem dependências Experiments. Respingos0,07–0,13/anéis1,6.

Testes reais: água7/7, PlayMode completo71/71 e EditMode22/22. Relatórios e duas gravações contextual/detalhe (72 frames/6s, zero erros capturados) em docs/evidence/fountain-water. Isso substitui a limitação histórica63/64 quanto à regressão completa atual. Evidências detalhadas: docs/aurora-fountain-water-evidence.md; plano: docs/superpowers/plans/2026-10-26-aurora-fountain-water.md; ledger próprio preservado.

Finalização pendente: última janela do agente estava em Play Mode, praça atual em prévia After NÃO salva e player temporariamente atrás da fonte. CaptureDepth behind/front, StopPlay e RestoreSavedBefore ainda precisam ocorrer. A revisão automática de permissões atingiu limite de uso antes de CaptureDepth; ação não executada. Não contornar por outra ferramenta. Arquivo da cena continua Before (hash em integration.json). Antes de reabrir/restaurar a cena, confira se o usuário acrescentou mudanças; preserve-as. Resta revisão independente final. Não declarar integração integralmente concluída ainda.

Usuário pediu aprender a usar Scene: seu print tem PlazaTerrainV2Prototype e PlazaArtPrototype abertas, câmera antiga selecionada e Lighting Visualization ativa. Orientar Shaded/2D, selecionar um objeto de PlazaTerrainV2Prototype e F; mover raiz de objetos por W/Transform, instanciar prefabs sob a cena certa e editar fora do Play. Não modificar a posição física da câmera para enquadrar a Scene.

## PixelLab — autorização de uso limitada (2026-10-27)

Usuário autorizou testes de objetos no PixelLab quando os assets existentes forem julgados inadequados. Informou40 gerações free: até20 para objetos desta fase,20 reservadas para personagem/animações. Não é meta de consumo; nenhuma geração foi iniciada neste registro. Variações, pares e tentativas cobradas contam; não presumir um job=uma geração nem usar a reserva de personagem em objetos. Registro durável: docs/pixellab-generation-budget.md. Spec de jardins/luzes atualizada: docs/superpowers/specs/2026-10-27-aurora-village-gardens-lighting-design.md; integração ainda em rascunho, opção de teste PixelLab já autorizada.


## Continuação — jardins, luzes e mobiliário da V2 (2026-10-27)

O foco exclusivo do usuário é `PlazaTerrainV2Prototype`; não gastar com regressão em mapas antigos. A spec VILA foi aprovada e implementada:71arbustos,3floreiras,20apoios baixos,2postes novos e14Light2D (12atuais+2novos), mantendo claridade. Fonte aprovada visualmente em `after-source.png`. Controller local `VillageDecorPresentation` acompanha o sprite After da fonte, como a água. Detalhes em `docs/aurora-village-dressing-evidence.md`.

O usuário aprovou depois a spec MOB e amostras PixelLab («Sim aceito»). Agora11bancos e34muretas recebem os novos After; Before conserva os originais.108bindings antigos+45novos=153. Cópias em `Assets/Art/Environment/Plaza/VillageFurniture/After`, importadas pelo Editor, largura e contato alinhados. Testes2/2 RED→GREEN e11/11Village; capturas Play reais contextual/detalhe, frames1151→8611→9278. Evidências `docs/aurora-village-furniture-evidence.md`.

Cena final salva limpa emBefore e fora dePlay. Preservadas posições atuais do usuário (fonte -0,11;-2,05),45objetos de mobiliário,290originais/550hashes. Backups atuais em `_Recovery/BeforeVillageDressing-20261027.unity` e `_Recovery/BeforeVillageFurniture-20261027.unity`. Nunca executar RestoreSavedBefore/restauradores antigos: apagariam a autoria atual. Água/luzes/vegetação e controles preservados. Script temporário de recuperação do Editor foi removido.

PixelLab3gerações usadas (floreira+banco+mureta), saldo37:17ainda disponíveis para objetos e20reservadas ao personagem/animações. Nenhuma geração adicional na integração. Prompts/jobs/saldo em `docs/evidence/village-furniture`, controle `docs/pixellab-generation-budget.md`. Não imprimir autenticação.

Limitação preservada: percurso automatizado V2 falhou no ponto5(-21,96;9,96), perto da árvore que o usuário moveu para(-21;11). Não desfazer a posição nem alegar percurso completo aprovado. Os493samples de circulação e testes físicos passam; isso não substitui o percurso histórico inteiro. Outros props antigos (floreiras secas/gradis) não foram convertidos nesta aprovação restrita a bancos/muretas. Revisão final desta extensão em conclusão; não há commit/push/PR/merge desta continuação.

Revisão MOB final concluída por revisor independente, zero Critical/Important/Minor. Diff contra backup atual: apenas45bindings novos, sem alterações nos anteriores. Não houve fix adicional. Trabalho permanece local, sem commit/push/merge.


## Continuação — caminhos centrais (2026-10-27)

Usuário escolheu barreiras físicas comaberturas, corrigiu foco para caminhos centrais semfechar tudo e autorizou terminar. CENTspec/plano emdocs/superpowers. Integrados16conjuntos centrais:8muretas32floreiras37flores37apoios,114pares novos+153antigos preservados. Zero alteração de células/cores e zero gerações.13Playtests passam(2Central+11Village). Root novoVillageDressing/CentralRouteBorders. Evidênciasdocs/aurora-central-borders-evidence.md.

Pendência final importante: o pisoTerrainV2Ground foi deslocado noEditor de0para(-.33,-.21) durantea conferência, ePlay foiinterrompido entre capturas. Últimas imagens sãoEditMode, corrigido nasdocs; não alegar provaPlayporframescrescentes. Estado atual foi copiado peloEditor emAssets/_Recovery/CentralBordersCurrentReview.unity; fonteapresentação voltouBefore, semtocarpiso. Perguntaasync pendente: restaurar0oumanterdeslocamentoealinharapenasnovosgrupos. Não sobrescreverautoria. Arquivo salvo da integração aindaalinhado0, comtodo conteúdoanteriorpreservado(revisãocomparou1361blocos). Revisor:1importantcapturaPlaypendente,1minorstatushistóricoproposta. Resolverescolhapiso, validar, recapturarcomplayingtrue, finalizarBefore; semsegundoreviewnecessário. Não reintegrar(rootexistente)nemrestaurarbaselineantigo. PIDEditorreaberto36380, portaPipeline7801, sempreprojectpathV2.


EncerramentoCENT: usuário escolheu restaurarpiso(0,0). SomenteTransformdoTilemaprestauradopeloEditorcomUndo. FinalValidatePASS405originais/153ligações/célulascorespreservadas, cenaBeforelimpaforadePlay. CaptureagorarecusaEditMode; quatrocapturasrefeitasplayingtrue,frames13607→14976→15614→16399. Achadoimportantederevisãoresolvido,nenhumre-reviewnecessário;13testesPlaydofeaturepassam. Taskconcluídaesalvalocalmente,semcommit/push/merge. Arquivofinal.jsoncontémhash. Metadadostatushistóricodaproposalcontinuaachadomenoradiado, specfinaléautoridade. Usuáriopediuanimaçãodopersonagemprincipalcomosspritesjáexistentescomopróximaetapa; ainda localizardados,nãogerarnovosframesantesdodiagnóstico.

## Elias integrado na V2 — 2026-10-27

Sprites encontrados em origin/codex/sprint-02 e origin/development (não na main). Diagnóstico: recortes de grade incorretos e espelhamento de corpo na animação antiga. Usuário escolheu corrigir poses mantendo Elias; após duas tentativas rejeitadas, pediu o fluxo simples imagem inicial→animação completa. Quatro direções geradas por animate_image direto, quatro fases/direção. Amostra frontal aceita («Esta boa»); conjunto e integração aprovados («Pode por no mapa»).

Integração concluída somente em PlazaTerrainV2Prototype: SpriteWalkAnimator novo e 20 PNGs/metas derivados, overrides no player existente; velocidade5/collider/entrada/câmera/cenário preservados, prefab compartilhado intacto. Deslocamento real controla animação, sem flip; idle última direção; empate diagonal conserva eixo. ELIAS-01..06 e evidências em docs/elias-walk-evidence.md. Testes EliasWalkTests3/3 passam;24capturas reais de Play, frames9164→9546. Final preserva1656componentes e536transforms,9hashesprotegidos,zero scripts ausentes; cena limpa/salvaBefore/foraPlay. Sem regressão em mapas antigos e sem commit/push/merge.

Prévia contextual: docs/evidence/elias-walk-integration/elias-in-map.gif. Arte tem pequenas diferenças idle/gerado já apresentadas; revisão independente sem críticos/importantes, nota menor de cobertura de flash na reativação. Console teve erro da ferramenta de recompilação, sem erros novos de gameplay após retomar/capturar. SaldoPixelLab21:17objetos+4personagem (16/20personagem usadas incluindo rejeitadas); nenhuma geração nesta integração. EditorPID36380/porta7801; confirmar alvo antes de Play. runInBackground restauradofalse; seleção/enquadramento Scene no Elias.
