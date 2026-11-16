# Protótipo visual da Praça — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans para execução nativa, ou superpowers:subagent-driven-development se o usuário escolher delegação. Executar tarefa por tarefa e registrar evidências nos checkboxes.

**Goal:** Extrair uma amostra rastreável de arte e apresentar BEFORE/AFTER numa cena Unity independente.

**Architecture:** Originais imutáveis em Source; derivados separados por responsabilidade. Um auxiliar de Editor cria importações e cena usando APIs do Unity, sem componentes novos de gameplay. A comparação é estática e a validação visual decide quais candidatos entram na cena.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, SpriteRenderer, Tilemap, APIs UnityEditor e Unity Pipeline já instalado.

**Spec:** `docs/specs/plaza-art-prototype.md`, aprovada em 2026-10-22.

Status: plano aprovado e executado nativamente em 2026-10-22. Evidências: docs/plaza-art-prototype-evidence.md. Entrega local, sem commit; integração pela equipe pendente.

## Global Constraints

- Usar Unity 6000.5.9f1, URP 2D e os pacotes instalados.
- Não impor grade 16×16.
- Não alterar PlayerMovement, InputActions, câmera de SampleScene ou configurações globais.
- Manter a lista de cenas de build existente.
- Não apagar a duplicata original.
- Nenhuma declaração de validação visual sem executar o Editor.
- Preservar alterações locais e stage do usuário; não fazer commit, push ou merge como parte desta execução sem autorização correspondente.
- Não escrever YAML de cena, prefab ou `.meta` manualmente. Não instalar dependências nem atualizar Editor/pacotes.
- Redesenho ou geração de substitutos exige decisão do usuário; candidato inviável deve ser registrado como rejeitado.

## Review Focus

1. Alpha parcialmente transparente pode revelar franjas sobre piso claro: revisar fundos branco, preto e piso na tarefa 1.
2. Bordas irregulares de piso podem produzir frestas: mosaico 3×3 e teste no Tilemap nas tarefas 1 e 2.
3. BEFORE/AFTER podem mudar de escala ou posição: medir ponto de apoio e comparar sobreposição das bases na tarefa 2.
4. Reexecutar o auxiliar pode sobrescrever trabalho: abortar se houver derivados/cena divergentes e confirmar GUIDs na tarefa 2.
5. Screenshot pode mostrar um frame parado sem Play Mode útil: verificar avanço de frames e Console na tarefa 3.

## Estado técnico observado

CLI disponível: `unity 1.0.0-beta.5`. `unity status --format json` retornou `STATUS_NO_INSTANCES` no sandbox e fora dele. `unity pipeline list --format json` reconhece este projeto com Pipeline 0.8.0-exp.1, mas servidor inacessível. Isso não certifica Editor fechado nem diagnostica Safe Mode.

O comando `unity self-update --check --format json` não existe nessa versão. Não atualizar ferramentas como efeito colateral; descobrir a sintaxe suportada com `unity --help`/`unity command --help`. Se necessário usar o Unity instalado diretamente com APIs de Editor, sem mudar a versão do projeto e sem abrir uma segunda instância sobre um projeto já aberto.

Antes de executar auxiliares: confirmar conexão ao projeto certo, descobrir o comando de execução de C# (`run_script` usado por `AgentScripts/FoundationSetup.cs`) e consultar sua ajuda. Não assumir parâmetros ou comandos de versões novas do CLI.

## Arquivos e responsabilidades

| Arquivo | Responsabilidade |
| --- | --- |
| `docs/plaza-art-slices.json` | Registro por candidato: ID, origem, SHA256, retângulo, tratamento, dimensões, PPU, pivô e decisão visual |
| `docs/plaza-art-prototype-evidence.md` | Evidências por requisito, resultados, capturas e limitações |
| `docs/evidence/plaza-art/` | Capturas e painéis de revisão utilizados; criar somente arquivos efetivos |
| `AgentScripts/PlazaArtSetup.cs` | Auxiliar executado no Editor para extração/importação, criação e inspeção da cena |
| `Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.png` | Piso selecionado; criar apenas se aprovado |
| `Assets/Art/Environment/Plaza/Props/PlazaBenchBefore.png` e `PlazaBenchAfter.png` | Par de bancos |
| `Assets/Art/Environment/Plaza/Props/StreetLampBefore.png` e `StreetLampAfter.png` | Par de postes |
| `Assets/Art/Environment/Plaza/Vegetation/CherryTreeBefore.png` e `CherryTreeAfter.png` | Par de árvores |
| `Assets/Art/Environment/Plaza/Structures/PlazaFountainBefore.png` e `PlazaFountainAfter.png` | Par de fontes |
| `Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset` | Tile que referencia o sprite de piso aprovado |
| `Assets/Scenes/PlazaArtPrototype.unity` | Comparação estática e câmera própria |

Todos os arquivos/pastas sob Assets recebem `.meta` do Editor. Candidatos rejeitados não entram na cena nem exigem uma pasta vazia. Não criar prefabs sem reutilização demonstrada nesta amostra.

### Tarefa 1 — Preparar e aprovar tecnicamente a amostra

**Requisitos:** PLAZA-ART-01 e PLAZA-ART-02.

**Interfaces:** Consome `docs/plaza-source-manifest.json` e as duas primeiras pranchas de peças do inventário. Produz `docs/plaza-art-slices.json` e PNGs derivados aprovados; a tarefa 2 consome apenas entradas com decisão `accepted`.

- [x] Conferir SHA256 dos 7 originais com `Get-FileHash -Algorithm SHA256` contra o manifesto e registrar o estado inicial de Git, SampleScene, scripts de movimento e ProjectSettings.
- [x] Restabelecer acesso ao Editor e confirmar projeto/versão. Se a conexão continuar indisponível, registrar a limitação e não inventar assets serializados ou resultados de importação.
- [x] Medir retângulos individuais em pixels na primeira prancha para piso e na segunda para os quatro pares. Registrar coordenadas com origem no canto superior esquerdo; converter para coordenadas do Unity por `unityY = sourceHeight - top - height`. Garantir todos os retângulos dentro da fonte e sem interseção com peças vizinhas.
- [x] Implementar `public static string ExtractCandidates()` em `AgentScripts/PlazaArtSetup.cs`. Executar no Editor: ler cada fonte sem modificar seu importador, decodificar em Texture2D temporária, copiar somente o retângulo registrado e salvar PNG no destino indicado. Liberar texturas temporárias. Recusar sobrescrita de destino divergente. Nenhuma correção global de alpha ou alteração de cor nesta passagem.
- [x] Revisar recortes em fundos branco, preto e no piso, incluindo bordas em tamanho real de exibição. Registrar por candidato `accepted` ou `rejected`, motivo e captura. Se precisar tratar halos, registrar antes o procedimento específico, produzir um derivado separado e repetir a revisão; sem redesenho automático.
- [x] Montar mosaico 3×3 do piso candidato para avaliar frestas, continuidade e variações de alpha; registrar captura e decisão.
- [x] Conferir novamente os hashes originais. Só liberar tarefa 2 com piso aceito e no mínimo dois pares aceitos. Sem piso viável, parar a composição e apresentar opções de tratamento ao usuário, conforme a spec.

**Resultado verificável:** catálogo com até 9 candidatos, rastreabilidade completa e decisão visual para cada um. Não escrever testes que apenas repitam os retângulos escolhidos; a aprovação da arte exige inspeção das imagens.

### Tarefa 2 — Importar a amostra e montar a cena

**Requisitos:** PLAZA-ART-03 e PLAZA-ART-04, além da rastreabilidade de PLAZA-ART-01.

**Interfaces:** Consome derivados aceitos da tarefa 1. Produz cena `Assets/Scenes/PlazaArtPrototype.unity`, Tile e relatório retornado por `public static string ValidatePrototype()` no mesmo auxiliar.

- [x] Implementar `public static string ConfigureImports()` no auxiliar. Usar AssetDatabase e TextureImporter para Sprite Single, Point, compressão desativada, mipmaps desativados e tamanho máximo suficiente para cada recorte. Configurar pivôs individuais a partir da base física registrada, sem cortar o glow aceito. Gerar `.meta` pelo Editor.
- [x] Medir altura visual de banco, poste, árvore e fonte em relação a uma silhueta neutra de personagem de 1 unidade de altura. Determinar PPU e registrar por sprite, mantendo transform localScale uniforme; ajustar pivôs dos pares à mesma linha de apoio. A silhueta é referência de escala identificada, sem controlador e sem extração do personagem das pranchas com legendas.
- [x] Implementar `public static string CreatePrototype()` usando EditorSceneManager e AssetDatabase. Se SampleScene ou outra cena aberta tiver mudanças não salvas, abortar sem descartar alterações. Se o destino já existir, validar e preservar; não sobrescrever silenciosamente.
- [x] Criar raiz Plaza, Grid/Ground com Tilemap e TilemapRenderer, Environment/BeforeObjects e AfterObjects. Usar um único Tile de piso aprovado nas duas áreas, objetos aprovados em posições correspondentes e câmera ortográfica própria que enquadre o conjunto. Criar rótulos estáticos em português «ANTES» e «DEPOIS» e referências neutras de escala. Ordenar piso atrás dos objetos e copas acima dos elementos correspondentes.
- [x] Salvar com EditorSceneManager.SaveScene sem modificar EditorBuildSettings. Não criar runtime controllers, luzes dinâmicas, animações ou colisões.
- [x] Implementar `ValidatePrototype()` para verificar câmera, Tilemap, Tile/sprites não nulos, contagem de pares igual ao catálogo aceito, configurações de importação e ausência de componentes com scripts ausentes. Retornar falhas explícitas; não reportar sucesso visual a partir desses checks.
- [x] Executar validação e inspecionar o mosaico de piso e bases dos pares dentro do Editor. Conferir GUIDs após uma segunda execução de configuração, que deve preservar assets existentes. Comparar hashes dos arquivos preservados com a linha de base da tarefa 1.

**Resultado verificável:** cena abre sem referências ausentes detectadas pelo auxiliar; escala, emendas e ordenação revisadas visualmente. Se auxiliares introduzirem regras determinísticas além dessas verificações de ferramenta, escrever testes relevantes antes de implementar essas regras.

### Tarefa 3 — Validar e registrar a entrega

**Requisitos:** PLAZA-ART-01 a PLAZA-ART-05.

**Interfaces:** Consome cena, catálogo e `ValidatePrototype()`. Produz `docs/plaza-art-prototype-evidence.md` com resultados reais por requisito.

- [x] Abrir a cena no Editor correto, executar o validador e entrar em Play Mode pelo comando descoberto. Confirmar avanço de frames em duas observações, seguindo a referência `unity-cli/references/playmode-verification-loop.md`; não usar somente o estado `playing` como prova.
- [x] Capturar a Game View, observar rótulos, enquadramento, silhuetas, escala, halos, emendas e posição de apoio dos pares. Conferir Console e registrar erros preexistentes separadamente dos introduzidos.
- [x] Sair de Play Mode, reabrir a cena salva e repetir a validação e a inspeção em Play Mode. Não salvar alterações transitórias de Play Mode na cena.
- [x] Conferir hashes dos originais, SampleScene, scripts protegidos e configurações contra a linha de base; investigar qualquer diferença em vez de revertê-la cegamente. Verificar `.meta` de todos os novos assets e pastas.
- [x] Registrar Editor, data, revisão-base, estado de trabalho testado, comandos, capturas, pares rejeitados e limitações em `docs/plaza-art-prototype-evidence.md`. A fonte Before continua com água desenhada: não declarar fonte inativa nem animação implementada.
- [x] Atualizar `docs/plaza-source-import.md` e `docs/plaza-art-inventory.md` com os resultados comprovados. Marcar apenas os checkboxes efetivamente executados. Não concluir backlog de gameplay nem a sprint 1.

**Resultado verificável:** aceite visual e técnico documentado ou pendências específicas, sem alegar integração que não foi executada.

## Revisão do plano

Cobertura: tarefa 1 atende preservação/extração; tarefa 2 atende importação/escala/cena; tarefa 3 atende evidências e reabertura. Os cinco riscos de Review Focus possuem verificação nas tarefas indicadas. As APIs públicas do auxiliar são ferramentas de autoria, sem dependências novas no runtime. Nenhum parâmetro de câmera/player compartilhado é alterado.

Execução autorizada após apresentação deste plano: usuário iniciou o Pipeline na porta 7801 e reiterou «Vamos implementar». Três tarefas executadas; árvores rejeitadas dentro dos critérios aprovados. Refinamento registrado: câmera exclusiva com Orthographic Size 8,5 após corte observado na Game View, e silhuetas de referência corrigidas após revisão independente. Verificação final e pendências em docs/plaza-art-prototype-evidence.md.

## Continuação autorizada — PLAZA-ART-06

Escopo escolhido pelo usuário: tratar as árvores, incluindo reconstrução das copas cortadas conforme a proposta apresentada. Execução nativa, sem mudar arquitetura ou comportamento de gameplay.

- [x] Editar o par com image_gen usando os painéis originais como alvos; salvar novos PNGs em `Assets/Art/Environment/Plaza/Vegetation/CherryTreeBeforeRestored.png` e `CherryTreeAfterRestored.png`. Preservar alvos e fontes.
- [x] Inspecionar transparência e contornos; registrar prompts e hashes em `docs/plaza-tree-treatment.md`. Atualizar as duas entradas do catálogo mantendo a rejeição histórica documentada e distinguindo edição de recorte literal.
- [x] Ajustar o auxiliar de autoria para preservar derivados editados e inseri-los de forma idempotente na cena salva, recusando cena suja. Configurar importadores pelo fluxo existente; medir base e PPU conforme tamanho real do resultado.
- [x] Salvar/reabrir pelo Editor, executar ValidatePrototype e CheckPresentation, revisar painéis e captura em Play Mode com avanço de frames e Console. Registrar a evidência e limites; não declarar árvores tratadas aceitas sem essa revisão.


