# Correção de composição da praça — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans para executar nativamente, tarefa por tarefa. Checkboxes registram somente verificações concluídas. Não redistribuir a implementação nem mudar de checkout.

**Goal:** Substituir o piso decorado repetitivo e a distribuição esparsa por uma praça com anel central, caminhos claros, jardim delimitado e agrupamentos de comércio e mobiliário conforme as referências do usuário.

**Architecture:** Revisar a cena existente pelo Editor; separar superfícies no Grid e conservar os componentes de gameplay. Manifesto de autoria registra geometria das regiões, caminhos, peças, footprints e mudanças de posição. Primeiro validar o blockout; depois aplicar arte das pranchas e executar a integração física/visual.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, Tilemap, SpriteRenderer, Collider2D, WorldDepthOrder, Input System 1.20.0 e Unity Test Framework existentes. Pipeline/Unity CLI instalado para autoria e execução no Editor.

**Spec:** [PLAZA-LD](../../specs/plaza-level-design-revision.md), aprovada pelo usuário («aprovo»).

Status: aprovado pelo usuário («pode implementar»), em execução nativa neste checkout. Evidências e decisões: Logs/PlazaLevelDesign/progress.md.

## Global Constraints

- Mapa 64×48, origem (-32,-24), célula de uma unidade; spawn (0,-18), saída (0,21), velocidade 5 unidades/s e câmera ortográfica 7,5.
- Corredor livre de pelo menos duas unidades nos percursos principais; preservar a acessibilidade dos cinco destinos. Geometria e posições de ambiente podem mudar conforme LD-04; controles e scripts compartilhados permanecem iguais.
- Ground, Paths e GroundDetails têm responsabilidades separadas. Nenhum chão decorativo recebe colisão. Sólidos usam footprint 2D no apoio e ordenação por base.
- Usar o esquema para organização funcional e o guia detalhado para composição/densidade. Manter o portão norte e a saída atual; a imagem do portão sul não autoriza mudar a progressão.
- Estado Before; preservar pares After existentes. Memória, interação, NPCs, diálogo e desbloqueio não estão implementados neste checkout e não serão inventados nesta revisão.
- Preservar fontes, derivados antigos, GUIDs, prefab do player, SampleScene, PlazaArtPrototype, pacotes, ProjectSettings, build settings e stage. Não instalar, atualizar, publicar, fazer commit/push/merge ou gerar novas imagens por IA.
- Autoria de cenas/assets/metas pelo Editor. Recusar cena suja/Play Mode, conteúdo divergente e destino de asset ocupado. Auxiliares e JSON não serão dependências de runtime.
- Aceite visual não pode ser substituído por contagem de objetos/testes verdes. Teclado físico continua pendente.

## Review Focus

1. Um material de folhas pode voltar a dominar a praça apesar de várias camadas: verificar mosaico de pedra neutra e vista geral sem objetos antes da arte.
2. Anel, caminhos e canteiros podem parecer conectados mas bloquear o corpo: consultar caixa 2×2 nos trajetos e caminhar continuamente nas junções.
3. Fachadas/árvore podem parecer miniaturas ou ser ampliadas arbitrariamente: medir pixels visíveis/PPU e capturar os objetos perto do player na mesma câmera 7,5.
4. Reagrupar a cena pode deixar referência quebrada ou validador antigo sobrescrever o layout novo: comparar componentes protegidos e testar recusas de autoria histórica/reexecução divergente.
5. A automação de entrada anterior foi inconsistente sem foco: limitar a prova inicial a um segmento curto com deslocamento medido; não repetir percursos longos com input inválido nem contar captura estática como movimento.

## Arquivos e responsabilidades

| Arquivo | Responsabilidade |
| --- | --- |
| `docs/plaza-level-design-layout.json` | Regiões, superfícies, caminhos, destinos, instâncias e footprints revisados; fase e revisão da autoria |
| `docs/plaza-level-design-slices.json` | Novos recortes, dimensões, hashes, PPU, pivôs, decisões e tratamentos |
| `AgentScripts/PlazaLevelDesignSetup.cs` | Backup, blockout, aplicação da arte e reexecução segura na cena existente |
| `AgentScripts/PlazaLevelDesignValidation.cs` | Validação completa da revisão e mutações reversíveis de preservação/referências |
| `AgentScripts/PlazaLevelDesignAssets.cs` | Candidatos, painéis/mosaicos e importação de novos assets aceitos |
| `AgentScripts/PlazaLevelDesignPlaytest.cs` | Prova curta de input, percurso e capturas da revisão com limpeza das opções temporárias |
| `AgentScripts/PlazaExplorationSetup.cs`, `AgentScripts/PlazaDressingSetup.cs` | Recusar operações de autoria históricas sobre a revisão nova; manter diagnóstico explícito |
| `Assets/Scenes/PlazaExplorationPrototype.unity` | Blockout e composição final pelo Editor, com GUID conservado |
| `Assets/Art/Environment/Plaza/LevelDesign/` | Novos sprites/tiles/metas; manter derivados anteriores intactos |
| `Assets/Tests/PlayMode/PlazaLevelDesignIntegrationTests.cs` | Superfícies, rotas, junções e preservação na cena salva |
| `Assets/Tests/PlayMode/PlazaExplorationIntegrationTests.cs` | Atualizar só o contrato de trajetos aprovado e isolar contato se novos vizinhos interferirem |
| `Assets/Tests/PlayMode/PlazaDressingIntegrationTests.cs` | Consumir trajetos revisados; preservar verificações de famílias e contatos reais |
| `docs/plaza-level-design-evidence.md`, `docs/evidence/plaza-level-design/` | Diagnóstico, antes/depois, etapas, testes, arquivos alterados e limitações |
| `README.md`, `docs/decisions/ADR-004-revisao-level-design.md`, `docs/decisions/README.md` | Decisão aprovada e estado factual da entrega |

## Tarefa 1 — Blockout e circulação

**Requisitos:** LD-01, LD-02, LD-04 e LD-06.

**Interfaces:** `PlazaLevelDesignSetup.ApplyBlockout()` retorna string; `PlazaLevelDesignValidation.ValidateBlockout()` retorna string. Manifesto contém `revision`, `phase`, `width`, `height`, `origin`, `spawn`, `regions`, `surfaces`, `paths`, `routes` e `placements`. Cada placement registra caminho existente ou ID novo, posição/escala, superfície de apoio e footprint. Região define contorno e ponto acessível; path define pontos e largura. A revisão ativa é identificada por `Plaza/LayoutRevision_LD01`, sem componente de runtime novo.

- [ ] Registrar hashes/stage e backup byte a byte da cena/meta sob Logs/PlazaLevelDesign; preservar também o manifesto e a vista geral rejeitados. Capturar componentes/referências de Player, câmera, perímetro e HUD por GlobalObjectId, além de posições anteriores dos objetos de ambiente.
- [ ] Escrever `RevisedPlazaSeparatesSurfacesAndKeepsSharedReferences` e `RevisedPlazaRoutesAreConnectedAndTwoUnitsWide` antes da autoria. Na cena salva, exigir Ground/Paths/GroundDetails, 3072 células-base, referências protegidas válidas e caixa 2×2 livre a cada 0,5 unidade nos trajetos; observar falha por camadas/revisão ausentes.
- [ ] Escrever o manifesto do blockout. Eixo principal com quatro unidades de largura; caminhos secundários com pelo menos três; anel central com faixa caminhável de quatro unidades. Conectar os cinco destinos e a área de estar sudeste, prevendo bolsões para bancos e delimitações fora dos corredores. Registrar também um trajeto completo em volta da fonte e circuitos de retorno dos recantos.
- [ ] Definir centro e setores no manifesto: fonte em (0,0); jardim no quadrante noroeste; comércio no nordeste; banco/fotografia no sudoeste; estar/apoio comercial no sudeste. Preservar spawn/saída. Usar volumes básicos e superfícies discretas para distinguir caminho, praça pavimentada, canteiro e limite, sem repetir a textura antiga de folhas.
- [ ] Implementar ApplyBlockout com guardas, backup e Undo da operação corrente. Reutilizar objetos nomeados e referências, registrar posições novas/anteriores e criar somente os elementos necessários. Marcador de revisão impede auxiliares antigos de repintar/recriar a cena. Validar antes de salvar; falha não salva estado parcial nem descarta trabalho desconhecido.
- [ ] Executar os testes novos até verde; capturar visão geral e Game View 16:9 junto à fonte, jardim e comércio. Inspecionar leitura do anel/eixo, escala dos volumes, conexão de superfícies e vazios com função. Corrigir o blockout até não apresentar os defeitos explícitos de LD-06; arquivar diagnóstico e imagens antes de avançar à arte.

**Entregável:** blockout salvo, regiões e caminhos legíveis, corredores testados e gate visual registrado. Não declarar arte pronta nesta etapa.

## Tarefa 2 — Materiais e composição artística

**Requisitos:** LD-01, LD-02, LD-03 e LD-05.

**Interfaces:** `PlazaLevelDesignAssets.ExtractCandidates()`, `ConfigureAcceptedImports()`, `ValidateAcceptedAssets()` retornam string. `PlazaLevelDesignSetup.ApplyArt()` aplica apenas entradas aceitas ao blockout validado. `PlazaLevelDesignValidation.ValidateArt()` confere a cena completa. Catálogo novo usa os mesmos campos de proveniência dos catálogos anteriores; tiles têm `surfaceRole` e mosaico de emendas, objetos têm dimensões físicas medidas e footprint separado.

- [ ] Inspecionar a prancha de terreno e medir candidatos de pedra neutra, caminho, borda reta/canto e pavimentação circular. Inspecionar também canteiros, vegetação, mobiliário e peças comerciais úteis das pranchas existentes. Registrar candidatos ruins como rejeitados e placeholders necessários; não impor número artificial de assets como aceite.
- [ ] Extrair candidatos fora de Assets com validação de hash/limites; produzir painéis claro/escuro/piso para objetos e mosaicos 3×3 para materiais repetíveis. Inspecionar contornos, alpha e emendas na escala pretendida. Corrigir retângulos viáveis; não importar material cujo defeito de repetição continue dominante.
- [ ] Importar somente aceitos em LevelDesign, Point/sem compressão/mipmaps, com `.meta` pelo Editor. Medir PPU pela dimensão física e comparação com o player; preservar proporção e pivô de apoio. Se um derivado anterior precisar de outro PPU, criar asset separado identificado no catálogo, sem mudar o importador já validado.
- [ ] Aplicar Ground neutro, Paths com identidade e GroundDetails locais. Construir anel e transições com peças compatíveis; manter base sob transparências e limitar folhas/rachaduras às áreas apropriadas. Evitar decoração aleatória e fileiras de muro sem função de delimitação.
- [ ] Compor jardim em torno da cerejeira principal/banco, comércio com volumes e apoios agrupados, recanto de investigação e área de estar sudeste. Adaptar agrupamentos existentes sem duplicar sistemas, mantendo os pontos de acesso. Nenhum objeto alto colide por todo o retângulo visual; detalhes de chão ficam atrás dos atores e sem collider.
- [ ] Capturar o mesmo enquadramento do blockout com player junto aos objetos. Validar portas/fonte/árvore/bancos, ausência de placeholders não documentados, recortes e oclusão. Rejeitar composição ainda esparsa ou com vazios sem função mesmo que o catálogo esteja válido. Registrar o estado Before e a dependência narrativa de After.

**Entregável:** composição Before que atende a referência espacial e o acabamento possível das pranchas, com catálogo e limites explícitos; sem alegação de transformação por memória.

## Tarefa 3 — Integração, comparação e entrega

**Requisitos:** LD-01 a LD-06.

**Interfaces:** `PlazaLevelDesignValidation.CheckSafeReruns()` e `CheckRejectsBadData()` retornam string; `PlazaLevelDesignPlaytest.ProbeInput()` e `StartTour(string name)` retornam string e gravam relatórios de execução. Relatório distingue fase, status, pontos visitados, frames, deslocamento, aspecto e opções restauradas.

- [ ] Adaptar os testes existentes ao manifesto revisado somente onde o layout aprovado mudou. Conservar famílias de sprites, consultas 2×2/0,5, tolerância de penetração 0,035 e recuo >0,2. Isolar cada geometria de contato real se vizinhos densos interferirem, preservando os testes da circulação na cena completa.
- [ ] Conferir referências, ativos/habilitados, escala/rotação, sprites Before, papéis das superfícies e footprints; comparar componentes protegidos e GUID da cena. Testar mutações reversíveis: alvo da câmera, roteador, âncora dos pés, perímetro, HUD, sprite de estado incorreto, grupo inativo, renderer/ordenação desabilitados e peça rotacionada. Restaurar tudo, sem salvar mutações.
- [ ] Verificar reexecução equivalente sem mudar bytes/GUID/quantidades, recusa de cena temporária suja, divergência da revisão e autoria histórica. Exercitar rejeições antes de considerar as guardas prontas; remover somente objetos/cenas criados pela verificação.
- [ ] Executar suites completas EditMode/PlayMode pelo Editor, ler resultados concluídos e arquivar relatórios. Exigir contagem positiva e zero falhas/ignorados introduzidos; não contar submissão async como sucesso.
- [ ] Fazer primeiro ProbeInput num segmento livre: frames avançam, teclado virtual chega ao leitor/roteador e corpo se desloca à velocidade esperada; soltura interrompe. Se falhar, registrar uma causa verificável antes de repetir. Usar fixture e APIs já existentes quando necessário; não editar InputActions ou gameplay para contornar automação.
- [ ] Percorrer fonte, jardim, comércio, investigação, estar, saída e retorno em Play Mode, sem teleporte no roteiro. Capturar Game View real em 16:9 com HUD e objetos inteiros, incluindo frente/atrás de árvore e fachadas. Registrar precisamente qualquer verificação não executada; não alegar interação ou memória.
- [ ] Salvar, reabrir e repetir a inspeção de persistência; capturar overview com câmera temporária removida ao terminar. Mostrar comparação do resultado rejeitado, blockout e arte nas mesmas condições de enquadramento. Conferir repetição, escala, transições e hierarquia, além da navegação.
- [ ] Restaurar Game View, background, dispositivos, referências de input e cenas de teste; deixar a cena alvo limpa em Edit Mode. Arquivar Console final e comparação dos hashes/stage/metas, com lista exata das alterações autorizadas e movimentações de ambiente.
- [ ] Solicitar uma única revisão independente final no fluxo nativo; corrigir achados materiais com regressão RED→GREEN e validação afetada, sem redistribuir implementação. Atualizar evidências/README/ADR com fatos, limitações de assets, teclado físico pendente e transformação narrativa ausente. Não marcar sprint como concluída nem versionar pela equipe.

**Entregável:** praça revisada com comparação visual, cena persistente, testes concluídos e limitações registradas. Conclusão depende de composição efetivamente inspecionada, não do preenchimento dos Tilemaps.

## Auto-revisão

- LD-01: blockout/agrupamentos na tarefa 1, composição na 2 e comparação na 3.
- LD-02: camadas e caminhos na 1, materiais/emendas na 2, inspeção sem repetição dominante na 3.
- LD-03: catálogo/PPU e escala em contexto na 2; oclusão/contornos na 3.
- LD-04: backup/referências/rotas na 1; geometria e preservação na 3.
- LD-05: estado Before e preservação After na 2; dependências narrativas explicitadas na entrega.
- LD-06: gate visual entre blockout e arte; suites, Play Mode, reabertura e evidências na 3.

Os cinco pontos de Review Focus têm verificação nas tarefas correspondentes. Os validadores históricos não serão ajustados para certificar silenciosamente outro contrato: a revisão tem marcador, manifesto e validador próprios. A alteração dos testes acompanha a spec aprovada, preservando os critérios de largura, contato e controle.

**Comandos:** descobrir parâmetros no Editor conectado; autoria por `unity command run_script --file ... --entry ...`, testes por `unity command run_tests --mode editor` e `--mode playmode --async_tests true`. Todas as chamadas incluem `--caller plugin --skill unity-cli --format json`. Não atualizar CLI/Pipeline como preparação.
