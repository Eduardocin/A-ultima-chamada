# Composição artística da praça — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans para implementar nativamente, tarefa por tarefa. Preservar o método nativo adotado na sessão; checkboxes registram somente execução comprovada.

**Goal:** Aplicar imagens das pranchas existentes às cinco regiões da praça 64×48, mantendo circulação, controles e câmera validados.

**Architecture:** Derivados novos e catálogo separado; auxiliares de Editor extraem, revisam e compõem uma subárvore Dressing na cena existente. Reutilizar SpriteRenderer, Collider2D e WorldDepthOrder sem componentes novos de runtime. O JSON de autoria não é dependência da cena em execução.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, Input System, Tilemap, uGUI e Unity Test Framework já presentes, com autoria pelo Pipeline instalado.

**Spec:** [PLAZA-DRESS](../../specs/plaza-visual-dressing.md), aprovada pelo usuário pela resposta «Vamos continuar» após sua apresentação.

Status: aprovado pelo usuário («Sim»); execução nativa iniciada. Checkboxes dependem de evidência.

## Global Constraints

- Manter 64×48 células de uma unidade, 3072 tiles, spawn (0,-18), cinco destinos e rotas atuais com pelo menos duas unidades livres.
- Manter velocidade local 5, câmera ortográfica 7,5, limites, controles, player e perímetro existentes.
- Integrar somente Before das pranchas existentes. Preservar os sete originais e os nove derivados aceitos; não gerar ou reconstruir arte por IA nesta etapa.
- Conjunto obrigatório: duas fachadas, jardineira, vaso, arbusto e sebe secos, muro, cerca, portão fechado, caixa e barril. Mesa, folhas e borda de pavimento são complementares e dependem de aceite visual.
- Recortes sem silhuetas cortadas, fragmentos vizinhos ou franjas perceptíveis na escala usada; proporção uniforme, Point, sem compressão/mipmaps. PPU medido pela escala real; não impor 16×16.
- Modificar PlazaExplorationPrototype pelo Editor, com backup prévio e preservação do GUID. SampleScene e PlazaArtPrototype permanecem intactas.
- Sem mudanças de pacotes, Editor, render pipeline, configurações globais ou build settings. Preservar stage e alterações locais. Sem commit, push, merge ou publicação.
- Sem interações, pistas, NPCs, diálogos, transformação, desbloqueio ou transição. Teclado físico continua pendente até execução humana.

## Review Focus

1. Peças próximas e alpha parcial podem produzir fragmentos de outro sprite: revisar painéis branco/preto/piso, inclusive na escala de exibição; uma rejeição não autoriza redesenho implícito.
2. Portão próximo à borda norte pode bloquear (0,21) ou sair do viewport: manter sua base sólida ao norte da faixa livre do destino e o desenho dentro do mapa; testar física e Game View.
3. Fachadas altas e arbustos largos podem receber colisão no retângulo visual: conferir footprint explícito na base e oclusão ao norte/sul, sem bloquear copas/telhados.
4. Reexecutar autoria sobre mudanças locais pode duplicar cenário ou sobrescrever trabalho: primeira execução só cria subárvore ausente; reexecução equivalente valida; diferenças interrompem antes da escrita.
5. Testes de contato podem começar dentro de um objeto adjacente e atribuir uma falha ao alvo errado: manter testes das rotas na cena completa e testar cada geometria de contato em cena física isolada, clonada do objeto real. Exercitar também passagens entre objetos na cena completa.

## Arquivos e responsabilidades

| Arquivo | Responsabilidade |
| --- | --- |
| `docs/plaza-dressing-slices.json` | Retângulos medidos, fontes/hashes, PPU, pivôs, destinos e decisões dos novos sprites |
| `docs/plaza-dressing-layout.json` | Instâncias por região, spriteId, posição, escala uniforme, footprint e pontos auxiliares do percurso |
| `AgentScripts/PlazaDressingAssets.cs` | Extrair novos candidatos, produzir painéis e configurar importação; não operar no catálogo antigo |
| `AgentScripts/PlazaDressingSetup.cs` | Criar/validar exclusivamente a subárvore Dressing na cena existente, com guardas de preservação |
| `AgentScripts/PlazaExplorationSetup.cs` | Manter o validador da base compatível com a nova subárvore, sem mudar sua autoria ou os checks dos objetos anteriores |
| `Assets/Art/Environment/Plaza/{Structures,Vegetation,Props,Terrain}/<id>.png` | Derivados novos, nomes da triagem, com `.meta` do Editor |
| `Assets/Scenes/PlazaExplorationPrototype.unity` | Composição integrada pelo Editor, conservando GUID e objetos anteriores |
| `Assets/Tests/PlayMode/PlazaDressingIntegrationTests.cs` | Presença/referências da composição, rotas e novos footprints reais |
| `Assets/Tests/PlayMode/PlazaExplorationIntegrationTests.cs` | Se necessário, isolar contato por objeto, preservando asserções de rotas e limites |
| `AgentScripts/PlazaDressingPlaytest.cs` | Percurso e capturas desta entrega, com limpeza dos dispositivos/opções temporários |
| `docs/plaza-dressing-evidence.md` e `docs/evidence/plaza-dressing/` | Resultado por requisito, painéis, relatórios e comparação visual |
| `README.md` e `docs/decisions/README.md` | Estado factual e decisão de composição, somente após execução/verificação |

Reutilizar os padrões de recorte/revisão em PlazaArtSetup, sem executar seus métodos sobre o catálogo anterior nem alterar os auxiliares validados por conveniência. A extensão do validador da base descrita na tarefa 2 é necessária porque detalhes de chão têm ordenação fixa, diferente de objetos elevados. Os novos utilitários ficam fora de Assets. Não criar prefabs, assemblies, managers ou UI adicionais sem necessidade demonstrada.

## Tarefa 1 — Derivados revisados e importados

**Requisitos:** PLAZA-DRESS-01, 02 e 06.

**Arquivos:** PlazaDressingAssets.cs, novo catálogo, novos PNGs/metas e painéis de revisão.

**Interfaces:** `public static string ExtractCandidates()`, `ConfigureAcceptedImports()` e `ValidateAcceptedAssets()` na classe PlazaDressingAssets. Consomem `docs/plaza-dressing-slices.json` e produzem arquivos somente nos destinos novos declarados. A configuração ignora candidatos/rejeitados e valida os aceitos.

- [ ] Registrar baseline de Git/stage e hashes de todos os arquivos preexistentes de Assets, Packages e ProjectSettings. Para a cena alvo, salvar cópia byte a byte e `.meta` em `Logs/PlazaDressing/Backup/` sem substituir backup divergente. Registrar também objetos/componentes anteriores para comparar depois da composição. Trabalhar no checkout corrente, preservando a arte não commitada e o Editor já vinculado.
- [ ] Confirmar instância/projeto e comandos pelo Unity CLI instalado. Recusar autoria em Play Mode ou com qualquer cena suja; não salvar ou descartar alterações desconhecidas. Não atualizar ferramentas como preparação.
- [ ] Medir os retângulos dos 14 candidatos da triagem, usando origem superior esquerda, e escrever catálogo com `id`, `required`, `source`, `sourceSha256`, `x`, `top`, `width`, `height`, `ppu`, `pivotX`, `pivotY`, `destination`, `decision`, `reason`, `treatment` e `derivedSha256`. Candidatos começam com decisão `candidate`; não inventar retângulos aceitos antes de observar os recortes.
- [ ] Implementar extração com Texture2D/ImageConversion no Editor, checando hash da fonte e limites do retângulo. Destino existente equivalente é preservado; divergente é recusado. Recorte inicial conserva RGB/alpha. Produzir painéis separados branco/preto/piso em docs/evidence, sem modificar a fonte/importador original.
- [ ] Inspecionar todos os painéis, corrigir retângulos que possam ser isolados e registrar rejeições. Um candidato obrigatório ruim exige alternativa limpa da mesma família na prancha ou limitação apresentada; não esconder a falta nem reconstruir imagem. Catalogar somente aceites efetivamente observados.
- [ ] Configurar imports aceitos pelo Editor: Sprite Single, Point, sem compressão/mipmaps e pivô na base. Medir PPU comparando altura do player, porta, recipiente e móveis, com escala uniforme. Salvar/importar `.meta` pelo Editor e registrar hashes dos derivados. O catálogo antigo permanece intacto.
- [ ] Executar ValidateAcceptedAssets: fontes/derivados com hashes esperados, IDs/destinos únicos, PPU positivo, pivô dentro da imagem, Sprite válido e importação configurada. Verificar recusa reversível de catálogo com destino duplicado, hash errado e recorte fora da fonte em cópia de trabalho sob Logs, sem escrever o destino.

**Entregável verificável:** sprites novos revisados/importados e catálogo rastreável. Isso ainda não declara a composição concluída.

## Tarefa 2 — Composição física e visual na cena

**Requisitos:** PLAZA-DRESS-03, 04, 05 e 06.

**Arquivos:** PlazaDressingSetup.cs, novo layout, cena alvo e PlazaDressingIntegrationTests.cs.

**Interfaces:** `public static string ApplyDressing()` e `ValidateDressing()` na classe PlazaDressingSetup. Consomem catálogo aceito e layout; produzem somente `Plaza/Environment/Dressing` com grupos Fountain, Garden, Commerce, Investigation e Exit. Layout contém `id`, `region`, `spriteId`, `position`, `uniformScale`, `footprint` (`shape`, `size`, `offset`) ou `decorationOnly`, e pontos de percurso para aproximação/oclusão.

- [ ] Escrever testes sobre a cena real antes de aplicar a subárvore. `DressingContainsRequiredFamiliesAndValidReferences` exige a raiz, as cinco regiões e instâncias das 11 famílias obrigatórias aceitas, Sprite/ordenação explícitos e zero scripts faltantes. Observar falha por composição ausente, sem contar erro de compilação como vermelho.
- [ ] Escrever o layout a partir das medidas aceitas. Manter imutáveis as rotas e destinos de `docs/plaza-exploration-layout.json`. Posicionar fachadas e seus apoios ao norte/lados do destino de comércio (20,8), com aproximação livre; agrupar barris/caixas/vasos fora da faixa. Fachadas são peças independentes, sem prometer kit modular ou entrada funcional.
- [ ] Compor canteiros ao redor das três árvores usando arbustos/sebes/jardineiras, com muros/cercas em segmentos coerentes. Colocar jardineiras junto às áreas dos bancos centrais e um vaso/delimitação no recanto de investigação, preservando todos os objetos anteriores e suas posições. Usar candidatos complementares somente se aceitos e úteis ao agrupamento.
- [ ] Colocar portão e segmentos laterais ao norte da aproximação (0,21). A caixa de consulta 2×2 centrada nesse destino deve ficar livre; topo visual do portão deve permanecer abaixo de Y=24 no enquadramento norte. Ajustar PPU/posição da nova peça conforme essas condições, conservando sua proporção e escala humana. Não mover o destino ou o perímetro para acomodá-la.
- [ ] Implementar ApplyDressing: validar cena ativa/catálogo/layout antes de criar; backup existente confirmado; nomes únicos; SpriteRenderer com referência explícita; WorldDepthOrder ancorado na base com prioridade 2; escala uniforme. Sólidos recebem um footprint estático 2D na base; decoração de chão não tem collider e fica acima do piso, atrás dos atores. Não alterar objetos anteriores, controles, player, câmera ou Ground.
- [ ] A subárvore existente equivalente é validada e preservada. Conteúdo divergente ou nomes já ocupados interrompem a operação com diagnóstico; não destruir/regenerar automaticamente. Em falha de primeira criação, desfazer apenas objetos da operação corrente, sem salvar cena parcial ou descartar trabalho anterior. Salvar pelo Editor somente após validação.
- [ ] Implementar ValidateDressing: família/quantidade obrigatória, regiões, referências/Before, posições/escala/PPU, geometria dos footprints, ausência de física 3D/scripts faltantes, piso com 3072 células e preservação dos componentes anteriores. Confirmar a preservação por snapshot independente, não só por contagens.
- [ ] Delimitar o loop de WorldDepthOrder em PlazaExplorationSetup.ValidatePrototype aos SpriteRenderers anteriores, excluindo somente descendentes de `Plaza/Environment/Dressing`. ValidateDressing deve conferir separadamente toda a subárvore: ordem dinâmica por base nos elevados; ordem fixa acima do piso e atrás dos atores nos detalhes de chão, sem collider. Manter todos os demais checks anteriores e reexecutar as seis mutações de CheckValidatorRejectsBadData; uma decoração válida não pode esconder referência quebrada na base.
- [ ] `DressingFootprintsCollideAndPermitRetreat`: carregar a cena salva, copiar cada geometria nova real para uma cena de física 2D isolada e usar o player real para pressionar quatro faces e diagonal; distância entre colliders >= -0,035 e recuo projetado >0,2 unidade. Destruir cópias e descarregar cenas inclusive após falha. Se o teste anterior de contato geral sofrer interferência de vizinhos, aplicar a mesma separação física ao contato, preservando as consultas na cena completa.
- [ ] `DressedDestinationsKeepTwoUnitRoutes`: na cena completa, verificar spawn e cinco trajetos existentes com OverlapBox 2×2 a cada 0,5 unidade, sem sólidos; incluir chegada à saída diante do portão. Não diminuir caixa, tolerância ou mover rotas para fazer passar. Conferir também aproximações entre fachadas e canteiros com o corpo do jogador.
- [ ] Executar os testes até verde, reabrir a cena e validar novamente. Verificar reexecução equivalente sem alteração de bytes/GUID/contagens e recusa com cena temporária suja; remover somente a cena de teste criada pelo auxiliar.

**Entregável verificável:** cenário novo integrado na mesma praça, salvo com referências válidas e rotas/footprints testados.

## Tarefa 3 — Percurso, comparação e entrega

**Requisitos:** PLAZA-DRESS-01 a 06.

**Arquivos:** PlazaDressingPlaytest.cs, relatórios/capturas, evidências, README e registro de decisões.

**Interfaces:** `public static string StartTour(string name)` no auxiliar PlazaDressingPlaytest. O roteiro usa os trajetos liberados e pontos auxiliares do layout para aproximar fachadas/portão e observar objetos novos ao norte/sul. Registra status, pontos visitados, frames inicial/final, aspecto e posição; remove teclado virtual/callbacks ao concluir, interromper ou falhar.

- [ ] Executar suites completas EditMode e PlayMode, incluindo testes anteriores de entrada, movimento, câmera, ordenação e mapa. Usar filtros apenas nos ciclos iniciais; na entrega, resultados concluídos, contagem positiva e zero falhas/ignorados introduzidos. Arquivar relatórios em docs/evidence/plaza-dressing.
- [ ] Entrar em Play Mode e comprovar avanço real dos frames. Percorrer as cinco regiões com input virtual pelo roteador existente, sem teleportes. Conferir contatos na composição, aproximação entre objetos, silhuetas/escala, portas, copa/arbustos, banco, portão e HUD; colisões numéricas não substituem inspeção visual.
- [ ] Capturar Game View real com HUD em 16:9 e 4:3. Conferir saída e personagem inteiros na borda norte, fachadas legíveis, objetos sem cortes/franjas e passagens que aparentam ser transitáveis. Se necessário ajustar somente os novos objetos/catálogo, repetir testes afetados e a inspeção correspondente.
- [ ] Salvar, reabrir e repetir o percurso em um dos aspectos. Capturar visão geral com câmera temporária removida ao terminar, além de prints de cada região. Reutilizar padrões de verificação já corrigidos, incluindo índice absoluto do preset de Game View; preservar capturas anteriores em sua pasta original.
- [ ] Restaurar preset, background, dispositivos e cenas temporários. Deixar a cena alvo limpa em Edit Mode. Conferir Console, hashes de originais/derivados antigos, `.meta`/GUIDs, stage, scripts compartilhados, ProjectSettings, build settings e snapshot dos objetos anteriores; documentar exatamente os arquivos alterados nesta etapa.
- [ ] Fazer uma revisão independente final pelo fluxo nativo já adotado, corrigir achados materiais e validar as correções. Não redistribuir implementação. Registrar limites dos candidatos rejeitados e o teclado físico pendente, sem declarar acabamento final ou conclusão da sprint.
- [ ] Escrever evidências por ID e atualizar README/registro de decisões com fatos verificados. Mostrar ao usuário a comparação do mapa anterior com a nova composição. Entrega compartilhada depende de versionamento posterior pela equipe.

**Comandos de referência:** descobrir parâmetros da versão instalada com `unity command --query run_tests --format json`; todas as chamadas ao Editor incluem `--caller plugin --skill unity-cli`. Testes finais: `unity command run_tests --mode editor` e `--mode playmode --async_tests true`. Autoria: `unity command run_script --file AgentScripts/PlazaDressingSetup.cs --entry PlazaDressingSetup.ApplyDressing`; assets e validação usam os métodos das tarefas 1/2. Verificar resultado interno, não somente exit code ou submissão async.

## Auto-revisão e rastreabilidade

| Requisito | Tarefas e evidência |
| --- | --- |
| PLAZA-DRESS-01 | 1: catálogo/painéis; 3: qualidade na escala real |
| PLAZA-DRESS-02 | 1: imports/PPU/pivô; 3: proporção junto ao player |
| PLAZA-DRESS-03 | 2: cinco grupos de composição; 3: prints e comparação |
| PLAZA-DRESS-04 | 2: footprints/rotas reais; 3: circulação e oclusão em Play Mode |
| PLAZA-DRESS-05 | 2: estado Before sem componentes novos de gameplay; 3: revisão de escopo |
| PLAZA-DRESS-06 | Todas: preservação, testes, Console, reabertura e evidências |

Os cinco riscos do Review Focus têm verificações nas tarefas 1–3. As duas famílias de utilitários têm interfaces fixas e catálogos separados; nenhuma depende de função ou sistema de gameplay ausente. Retângulos/PPU finais são medidas da extração revisada, e não valores fictícios aprovados antecipadamente. O método de execução permanece nativo. A revisão deste plano pelo usuário é o gate restante antes da implementação.
