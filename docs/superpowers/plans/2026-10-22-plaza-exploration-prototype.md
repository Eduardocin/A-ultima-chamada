# Praça explorável — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans para implementar nativamente, tarefa por tarefa. O método nativo da sessão permanece recomendado; não distribuir implementação sem escolha do usuário. Checkboxes registram somente execução comprovada.

**Goal:** Entregar uma Praça de 64×48 tiles percorrível com teclado, câmera, colisões e cinco regiões reconhecíveis.

**Architecture:** Cena e prefab novos, com os componentes de entrada/movimento existentes intactos. Câmera e ordenação têm componentes separados. Um auxiliar de autoria monta e valida a cena pelo Editor a partir de um layout documentado; o JSON de autoria não é dependência de runtime.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, Input System, Tilemap, uGUI e Unity Test Framework já instalados.

**Spec:** `docs/specs/plaza-exploration-prototype.md`, aprovada pelo usuário após sua apresentação, resposta «Pode continuar».

Status: aprovado pelo usuário pela resposta «Aprovado»; execução nativa neste checkout. Checkboxes dependem das evidências.

## Global Constraints

- O mapa terá exatamente 64 colunas × 48 linhas: 3072 células de chão, cada uma com 1×1 unidade Unity.
- Origem de célula no canto inferior esquerdo (-32,-24); limite exterior do terreno em x[-32,32] e y[-24,24].
- Usar a arte Before como estado inicial único.
- Velocidade de 5 tiles/s = 5 unidades/s somente no prefab desta cena; não alterar o padrão 3 no código existente.
- Orthographic Size 7,5, profundidade fixa, acompanhamento direto e contenção específica desta cena.
- Não alterar SampleScene, PlazaArtPrototype, fontes, sprites aceitos, câmera de outras cenas, scripts existentes de Player, controles, pacotes, lista de build ou configurações globais.
- Criar cena, prefab e assets serializados somente pelo Editor/ferramentas suportadas, com `.meta` gerados e GUIDs estáveis.
- Não incluir interação, diálogo, memória, transformações, portão funcional, troca de áreas, arte nova de fachadas, geração de arte ou animações.
- Preservar stage e alterações locais; sem commit, push ou merge nesta execução.

## Review Focus

1. Janela 4:3 ou viewport maior que o mapa: a câmera deve manter alvo visível e centralizar eixos sem intervalo válido; tarefa 1 testa ambos.
2. Copas e bancos: a ordenação depende dos pés, e a colisão da base não deve bloquear toda a copa; tarefas 2 e 3 verificam cruzamento e área física real.
3. Passagem com pelo menos 2 unidades: uma ligação visual pode esconder bloqueio; tarefa 3 verifica a largura livre dos trajetos e a tarefa 4 percorre todas as regiões.
4. Input virtual afeta dispositivos e foco: restaurar dispositivos/updateMode após testes e verificar teclado físico separadamente; tarefas 3 e 4.
5. Reexecutar autoria com cena suja ou destino existente: não descartar trabalho nem duplicar objetos; tarefa 3 verifica recusa e preservação de GUIDs.

## Arquivos e limites de responsabilidade

| Arquivo novo | Responsabilidade |
| --- | --- |
| `Assets/Scripts/Camera/PlazaCameraFollow.cs` | Acompanhar alvo explícito e conter viewport no mapa |
| `Assets/Scripts/World/WorldDepthOrder.cs` | Ordenar um SpriteRenderer pela posição de apoio |
| `Assets/Tests/EditMode/PlazaCameraFollowTests.cs` | Cálculo de contenção da câmera |
| `Assets/Tests/EditMode/WorldDepthOrderTests.cs` | Ordem por Y e desempate estável |
| `Assets/Tests/PlayMode/PlazaCameraIntegrationTests.cs` | LateUpdate, profundidade e alvo ausente |
| `Assets/Tests/PlayMode/PlazaExplorationIntegrationTests.cs` | Prefab real, física, entrada e circulação da cena real |
| `Assets/Tests/PlayMode/WorldDepthIntegrationTests.cs` | Ordem atualizada ao cruzar uma base |
| `AgentScripts/PlazaExplorationSetup.cs` | Criar assets/prefab/cena e validar referências via Editor |
| `docs/plaza-exploration-layout.json` | Coordenadas de autoria, rotas, objetos, pontos de chegada e colisores |
| `Assets/Art/Player/PlazaPlayerPlaceholder.png` | Silhueta geométrica provisória gerada pelo Editor, sem IA |
| `Assets/Prefabs/Player/PlazaPlayer.prefab` | Player próprio com referências explícitas e velocidade 5 |
| `Assets/Scenes/PlazaExplorationPrototype.unity` | Mapa explorável e interface |
| `docs/plaza-exploration-evidence.md` | Evidências por requisito e limitações |
| `docs/evidence/plaza-exploration/` | Capturas e relatórios efetivamente produzidos |

Reutilizar `Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset` e os quatro sprites Before do catálogo, sem editar esses assets. Assemblies existentes já abrangem as pastas de código/testes e referenciam Input System/uGUI; não criar assemblies ou mudar referências sem necessidade confirmada no Editor. Arquivos sob Assets recebem seus `.meta` pelo Editor.

## Comandos de execução e testes

Confirmar o Editor do checkout com `unity status --format json`. Descobrir a sintaxe da versão instalada com `unity command --query run_tests --format json`; usar `--caller plugin --skill unity-cli` em todos os comandos ao Editor. A sessão anterior executou com sucesso:

```powershell
unity command run_tests --mode editor --caller plugin --skill unity-cli --format json
unity command run_tests --mode playmode --async_tests true --caller plugin --skill unity-cli --format json
unity command run_script --caller plugin --skill unity-cli --file AgentScripts/PlazaExplorationSetup.cs --entry PlazaExplorationSetup.CreatePrototype --format json
```

`run_tests` pode retornar apenas a submissão. Consultar o status documentado da instância até término e arquivar contagem e resultados; não confundir retorno HTTP/CLI bem-sucedido com testes aprovados. Descobrir filtro de classe na ajuda do Editor, sem inventar argumentos. Nos passos abaixo, executar a classe indicada durante o ciclo vermelho/verde e, ao final, a suíte completa sem filtro.

Não abrir segundo Editor no mesmo checkout, atualizar CLI/Editor/pacotes ou reinstalar Pipeline como preparação. Se a conexão estiver indisponível, diagnosticar descoberta, compilação e servidor antes de editar configurações. Manter registro em `Logs/PlazaExploration/progress.md` e copiar evidência durável para docs.

### Tarefa 1 — Câmera limitada ao mapa

**Requisitos:** PLAZA-EXP-05 e PLAZA-EXP-07.

**Arquivos:** PlazaCameraFollow.cs, PlazaCameraFollowTests.cs e PlazaCameraIntegrationTests.cs.

**Interfaces:** `UltimaChamada.Camera.PlazaCameraFollow`; método puro `public static Vector3 ClampToMap(Vector3 targetPosition, Rect mapBounds, float halfHeight, float aspect, float depth)`. Componente com referências serializadas `target: Transform`, `mapBounds: Rect`, mesma câmera no GameObject via RequireComponent. Profundidade capturada do transform ao habilitar. Sem alvo, manter posição sem buscar globalmente.

- [x] Escrever testes e observar falhas por comportamento, não contar erros de compilação como vermelho. Se necessário declarar assinaturas mínimas para compilar, sem lógica.
- [x] `CenterIsUnchangedAndDepthPreserved`: alvo (0,0,8), bounds (-32,-24,64,48), halfHeight 7,5, aspecto 16/9 e depth -10 retornam (0,0,-10).
- [x] `ClampsEveryCorner`: alvos (±31,±23) retornam x ±18,666667 e y ±16,5 em 16:9; em 4:3, x ±22 e y ±16,5; tolerância 0,001.
- [x] `OversizedViewportCentersOnlyAffectedAxis`: halfHeight 30 e aspecto 1 centralizam Y=0, mas mantêm X no intervalo [-2,2]; halfHeight 40 e aspecto 2 retornam (0,0,depth).
- [x] Implementar cálculo por eixo usando meias-extensões do viewport e centro do mapa quando não cabe. LateUpdate usa a posição atual do alvo, aspecto e orthographicSize atuais, conservando Z.
- [x] Em Play Mode, testar câmera recém-configurada seguindo alvo movido entre frames, reavaliação ao mudar aspecto e alvo ausente mantendo posição. Configurar campos pelo SerializedObject no teste Editor, como nos testes existentes; destruir objetos ao terminar.
- [x] Executar os testes das duas classes e registrar todos aprovados. Não modificar a câmera de PlazaArtPrototype ou S01-CAM.

**Entregável:** comportamento de câmera testado, ainda sem depender da nova cena.

### Tarefa 2 — Profundidade pelo apoio no chão

**Requisitos:** PLAZA-EXP-06 e PLAZA-EXP-07.

**Arquivos:** WorldDepthOrder.cs, WorldDepthOrderTests.cs e WorldDepthIntegrationTests.cs.

**Interfaces:** `UltimaChamada.World.WorldDepthOrder`; `public static int CalculateOrder(float footY, int tiePriority)`. Referências serializadas `feetAnchor: Transform`, `targetRenderer: SpriteRenderer`, `tiePriority: int`. Aplicar em LateUpdate somente quando referências válidas; sem buscas globais. O autor da cena atribui ambos explicitamente.

- [x] Escrever `SouthernFeetRenderInFront`, `EqualFeetUseStablePriority` e `MapExtremesFitRendererRange`, observar vermelho e só então implementar.
- [x] Quantizar Y em 0,01 unidade e reservar quatro ordens por faixa: `-RoundToInt(footY * 100) * 4 + Clamp(tiePriority,0,3)`. Cenário recebe prioridade 2, player 1; empate na mesma faixa fica estável e cenário encobre player. Em Y ±24 os valores permanecem dentro de [-32768,32767]. Piso usa -20000.
- [x] Em Play Mode, mover um objeto de Y+1 para Y-1 em relação a um objeto estático: após cada frame, o sinal da comparação de sortingOrder precisa inverter. Testar renderer ausente sem exceção nem alteração de outro renderer.
- [x] Executar as classes de EditMode e PlayMode; registrar aprovação. A verificação de oclusão real das copas permanece na tarefa 4, pois ordem numérica não comprova arte bem posicionada.

**Entregável:** ordenação testada, independente do player e da câmera.

### Tarefa 3 — Cena, prefab e rotas físicas reais

**Requisitos:** PLAZA-EXP-01 a PLAZA-EXP-04, PLAZA-EXP-06 e PLAZA-EXP-07.

**Arquivos:** layout.json, PlazaExplorationSetup.cs, PlazaExplorationIntegrationTests.cs, PNG/prefab/cena previstos no mapa de arquivos.

**Interfaces de autoria:** `public static string CreatePlayerPrefab()`, `CreatePrototype()` e `ValidatePrototype()` em PlazaExplorationSetup. Retornar resumo de checks ou lançar falha explícita; nenhum método declara validação visual por contagens. Consome componentes das tarefas 1/2 e sprites Before do catálogo; produz prefab/cena carregáveis diretamente.

- [x] Antes de criar, registrar Git/stage e hashes de SampleScene, PlazaArtPrototype, Player, controles, pacotes, sprites e ProjectSettings. Recusar qualquer cena aberta suja e Play Mode. Destino existente é validado e preservado, nunca regenerado silenciosamente. Falhas antes do SaveScene não autorizam descartar mudanças desconhecidas.
- [x] Documentar no JSON: limites (-32,-24,64,48), spawn (0,-18), cinco regiões da spec, pontos de chegada livres e posições/colisores. Separar centro visual do marco e ponto caminhável; nunca exigir que o player chegue dentro da fonte ou do banco.
- [x] Fixar pontos de chegada: fonte (0,-4), jardim (-20,8), comércio (20,8), investigação (-18,-15), saída (0,21). Reservar trajeto central contornando a fonte por X=-4 entre Y=-4 e Y=4, ligação até (0,6) e então saída; ramificações pelo eixo Y=0 até X±20, e jardim/comércio subindo até Y=8. Investigação conecta spawn→(-18,-18)→(-18,-15). Registrar segmentos finais no JSON e mantê-los livres em faixa de pelo menos 2 unidades.
- [x] Colocar fonte em (0,0); bancos centrais em (±6,±5), árvores do jardim em (-23,12), (-17,12) e (-23,6); banco de investigação em (-18,-12). Distribuir postes junto aos caminhos, fora da faixa livre. Comércio usa piso delimitado e identificação provisória, sem fachadas inventadas. Espaços intermediários podem permanecer simples; não preencher 64×48 com obstáculos só para aumentar densidade.
- [x] Gerar silhueta provisória geométrica de 24×40 pixels pelo Editor, com cabeça/corpo/pernas e 1 unidade visual de altura a 40 PPU; importar Sprite Single, Point, sem compressão/mipmaps. Preservar qualquer arquivo divergente já existente. Não usar geração de IA para este marcador simples.
- [x] Criar o prefab inicialmente inativo para configurar PlayerInputReader, FoundationInputRouter, Rigidbody2D e PlayerMovement antes de OnEnable. Referências Move/Interact/Cancel apontam para os subassets existentes de FoundationControls; não criar outro conjunto de bindings. Serializar speed=5 somente neste prefab. Corpo CapsuleCollider2D de 0,35×0,30 na região dos pés, offset X=0 e Y=0,15. Sprite com pivô inferior e WorldDepthOrder ancorado nos pés. Salvar com PrefabUtility e instanciar na cena pelo Editor.
- [x] Criar Grid/Ground com 3072 células, intervalo X=-32..31 e Y=-24..23, reutilizando o Tile existente. Destacar caminhos por cor nas células do mesmo mapa; não duplicar chão por baixo dos caminhos ou alterar PNG/Tile original. Colocar tint mais escuro no anel exterior para indicar limite físico.
- [x] Criar colliders estáticos 2D nas bases: fonte por círculo/elipse com escala uniforme no objeto físico; bancos por BoxCollider2D no apoio; árvore por círculo/elipse na base do canteiro; poste por pequeno círculo. Registrar dimensões medidas no JSON e conferir overlay do Editor contra a arte, sem copiar o retângulo das copas. Nenhum Collider 3D.
- [x] Fechar o perímetro por quatro faixas sólidas de 1 tile na borda externa, mantendo terreno 64×48. O espaço transitável começa após esse anel. A margem norte deixa a silhueta inteira dentro do viewport quando a câmera chega ao limite; não anunciar transição funcional na saída.
- [x] Criar câmera ortográfica 7,5 em Z=-10 com PlazaCameraFollow apontando ao player e bounds do mapa. Referenciar sprites e WorldDepthOrder por objeto; escala de arte uniforme. Nenhuma luz dinâmica ou controlador de memória.
- [x] Criar Canvas Screen Space Overlay em uGUI, com CanvasScaler para 1280×720 e fonte embutida LegacyRuntime.ttf; texto «WASD / setas: mover». Sem EventSystem desnecessário, botões ou raycasts bloqueando o jogo. Regiões têm indicação legível; comércio/investigação/saída deixam claro que são áreas provisórias, sem prometer E para interagir.
- [x] Salvar a nova cena pelo Editor e escrever ValidatePrototype para referências, dimensões/células, prefab conectado, speed=5, estado Before, colliders 2D, câmera, limites e Canvas. Confirmar scripts protegidos e build settings intactos.
- [x] Adicionar testes de integração sobre a cena/prefab reais, observar as falhas correspondentes antes de corrigir: instantiate prefab em cena de física isolada e conferir 5±0,05 unidades por segundo em movimento axial/diagonal; soltura sem deriva; input virtual chegando pelo roteador às velocidades esperadas, com restauração completa de dispositivos/updateMode.
- [x] Usar a cena salva em teste de integração Editor/PlayMode, sem adicioná-la aos build settings. Fazer snapshot/restore das cenas abertas antes/depois do teste. Testar spawn livre, nenhum componente faltante e uma rota de largura 2 entre spawn e cada ponto de chegada, amostrando centros ao longo dos segmentos a cada 0,5 unidade com consulta física de faixa livre. Se a rota falhar, corrigir o layout, nunca reduzir o critério.
- [x] Pressionar faces/quinas dos quatro tipos de obstáculo e limites externos em física de Play Mode, verificar ausência de penetração e possibilidade de afastamento. Asserções usam geometrias reais da cena e a folga do corpo, não reproduzem somente coordenadas declaradas no JSON.
- [x] Verificar segunda chamada de autoria preservando o destino/GUIDs e contagens. Cena suja deve ser recusada antes de qualquer escrita. Rodar ValidatePrototype e todos os testes novos; registrar aprovação antes da validação visual.

**Entregável:** cena jogável salva, rotas e colisões testadas, sem substituir as cenas de referência.

### Tarefa 4 — Aceite integrado, revisão e evidências

**Requisitos:** PLAZA-EXP-01 a PLAZA-EXP-07.

**Arquivos:** docs/plaza-exploration-evidence.md, capturas/relatórios e atualização factual de README para incluir a nova cena depois da validação.

- [x] Executar suites completas EditMode e PlayMode, incluindo regressões de movimento e entrada existentes; resultados esperados: zero falhas/ignorados introduzidos. Relatórios precisam conter resultados concluídos, não apenas jobs aceitos.
- [x] Abrir a cena salva e entrar em Play Mode, comprovar avanço real de Time.frameCount em duas observações e verificar Console. Qualquer alteração temporária de runInBackground para testar deve ser restaurada e confirmada por hash ao final.
- [x] Percorrer spawn→fonte→jardim→comércio→investigação→saída e retorno, com movimento real por teclado ou input virtual explicitamente identificado. Capturar o percurso e observar obstáculos, câmera e marcos. Não contar teleporte entre pontos como prova de circulação.
- [x] Verificar sul/norte de árvore e banco, encobrimento pelas copas, diagonal, soltura, faces/cantos e os quatro limites. Conferir player integralmente visível na borda norte e câmera sem salto ao limitar eixos.
- [x] Conferir HUD, câmera e movimento em 16:9 e 4:3. Usar comandos descobertos para tamanho da Game View ou render targets temporários em testes; não alterar resolução global do projeto. Uma captura de câmera com aspecto diferente não substitui o teste do HUD real.
- [ ] Sair, reabrir a cena e repetir o roteiro; Console sem erros introduzidos, nenhuma referência quebrada. Solicitar teste com teclado físico ao usuário somente se não houver como executá-lo no ambiente, com a cena concreta pronta; registrar essa verificação como pendente até resposta ou execução, conforme a spec.
- [x] Conferir todos os hashes protegidos, stage, `.meta`, GUIDs e ausência de artefatos temporários em Assets. O snapshot de cenas de teste também deve estar restaurado. Manter a nova cena disponível para o usuário em Edit Mode.
- [x] Realizar revisão independente final conforme executing-plans; corrigir achados materiais com teste de regressão e registrar limitações. Documentar em evidências por ID: comandos, testes, aspecto, capturas, estado de trabalho testado e pendências. Não concluir sprint 1 ou integração de memória.
- [x] Atualizar README com estado factual e link para a cena/evidências; preservar o histórico da fundação e seus requisitos pendentes. Sem commit/push/merge; entrega compartilhada depende de versionamento pela equipe.

## Auto-revisão do plano

| Requisito | Tarefas | Evidência principal |
| --- | --- | --- |
| PLAZA-EXP-01 | 3 e 4 | 3072 células, estado Before, referências e captura |
| PLAZA-EXP-02 | 3 e 4 | Rotas físicas com faixa livre e percurso das cinco regiões |
| PLAZA-EXP-03 | 3 e 4 | Prefab real a 5 unidades/s, testes de entrada e roteiro de teclado |
| PLAZA-EXP-04 | 3 e 4 | Contato/afastamento em obstáculos e quatro limites |
| PLAZA-EXP-05 | 1, 3 e 4 | Clamp/viewport, profundidade e captura em dois aspectos |
| PLAZA-EXP-06 | 2, 3 e 4 | Ordem por pés, oclusão visual e HUD |
| PLAZA-EXP-07 | Todas | Regressões, hashes, GUIDs, Console, relatórios e revisão |

Cobertura: câmera e casos de viewport na tarefa 1; oclusão/empates na tarefa 2; terreno, regiões, player, input, física, UI e segurança da autoria na tarefa 3; regressões, roteiro visual, dois aspectos e preservação na tarefa 4. A câmera usa limites específicos de PLAZA-EXP e não redefine S01-CAM. Nenhum novo sistema narrativo aparece como dependência.

Os dois métodos puros têm assinaturas e testes definidos; o autor liga os componentes via referências explícitas. Layout, pontos de chegada e limites físicos distinguem obstáculos visuais de destinos caminháveis. A revisão do usuário deste arquivo foi concluída; execução nativa autorizada.

## Resultado da execução

Tarefas 1 a 3 implementadas e verificadas; tarefa 4 executada, com aceite físico pendente. O item aberto reúne reabertura (validada) e teclado físico (usuário respondeu «Vou testar depois»). Evidências em [plaza-exploration-evidence.md](../../plaza-exploration-evidence.md). Suites completas: 17/17 EditMode e 37/37 PlayMode. Percursos contínuos 45/45 em cada aspecto e 7/7 pelos cantos; Console final limpo. Sem commit/push/merge.
