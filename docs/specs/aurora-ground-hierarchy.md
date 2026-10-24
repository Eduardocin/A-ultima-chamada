# GROUND — Hierarquia do chão da praça (fase 2)

Status: **aprovada pelo usuário em 2026-10-23**, incluindo as recomendações D1–D5 (D5: sem assets novos nesta fase; resolver com os existentes e listar o que faltar). Plano aprovado e executado na mesma data; blockout e cores finais aprovados pelo usuário. Ver «Registro de execução» no fim.
Data: 2026-10-23. Branch: `codex/aurora-large-map`, criada a partir de `codex/aurora-terrain-v2` (255e2f0).
Contexto: continua [aurora-terrain-v2-expansion](aurora-terrain-v2-expansion.md) e [plaza-level-design-revision](plaza-level-design-revision.md). Esta é a fase 2 de quatro propostas pelo usuário; as demais não fazem parte desta spec.

## Intenção e sucesso

O usuário quer que o chão da praça deixe de ser uma pedra uniforme até as bordas e passe a ter leitura espacial: um caminho de entrada claro, um anel em volta da fonte e canteiros que se encaixam nesses trajetos. A referência de acabamento é o «Guia de Preenchimento — Praça de Aurora»; a organização espacial vem do esquema funcional (Início ao sul, Fonte central, Jardim NO, Comércio NE, Banco/Pistas SO, Cafeteria ao norte). Conforme PLAZA-LD-01, o esquema funcional prevalece sobre a ilustração.

Sucesso é avaliado na Game View 16:9 pelo usuário. Contagens e testes verdes não demonstram qualidade visual.

## Base verificada

- Cena `Assets/Scenes/PlazaTerrainV2Prototype.unity`: 64×48 células de uma unidade, origem (-32,-24), pedra uniforme, sete canteiros GrassOnStoneCurbed (138 células), overlays esparsos e três Tilemaps históricos com renderer desabilitado. Câmera 7,5, player a 5 unidades/s, spawn (0,-18), aproximação do portão norte (0,21).
- `Stone_00..11` (After) foram inspecionados em montagem: têm a mesma cor e a mesma estrutura, com contorno escuro por célula e medalhão central; diferem pouco entre si. Não há peça de caminho nem de anel no conjunto V2. Isso é leitura visual, sem medição.
- `StoneDetail_00..07` são overlays esparsos (folhas, pétalas, rachaduras) sobre fundo transparente.
- A prancha de origem do tileset mostra peças circulares, medalhão e bordas, mas o inventário não certifica nenhuma como seamless. `PathStone`, `CircleCourt`, `CircleBorder`, `CircleInnerBorder` e `PathBorders` existem em `Plaza/LevelDesign` da etapa anterior; seu estado de qualidade na cópia V2 não foi reverificado.
- Rotas do manifesto LD01 exigem caixa livre 2×2, amostrada a cada 0,5 unidade.

## Requisitos e critérios de aceite

### GROUND-01 — Caminho de entrada e eixos

- O eixo sul liga o spawn (0,-18) ao anel da fonte, com 4–6 tiles de largura onde o espaço permitir. O eixo norte liga o anel à aproximação do portão (0,21) com a mesma largura.
- Eixos leste e oeste e as ramificações secundárias (2–4 tiles; faixa alterada de 2–3 por decisão do usuário em 2026-10-23) ligam o anel ao jardim NO, ao comércio NE, ao recanto SO e à área de estar SE.
- O caminho é legível na Game View sem rótulos e sem depender de objetos.

Aceite: da posição do spawn, o caminho até a fonte é identificável sem ler texto; cada região tem ao menos uma ligação visível ao anel; o fluxo de células de caminho a partir do spawn alcança o anel e cada região.

### GROUND-02 — Anel da fonte

- Um anel de pavimentação em torno de (0,0) com forma circular discretizada, raio interno compatível com o apoio da fonte e raio externo proposto de 6–7 unidades, a confirmar no blockout.
- Os quatro eixos de GROUND-01 entram no anel sem emendas abertas.
- Nenhum sprite retangular é esticado para fingir o círculo; sem peças compatíveis, usa-se geometria proporcional até haver peça certificada (PLAZA-LD-02).

Aceite: as células do anel formam uma região simétrica em torno da fonte, sem buracos; a vista geral e a Game View perto da fonte mostram um círculo reconhecível.

### GROUND-03 — Canteiros encaixados

- Os sete canteiros existentes são recortados contra os caminhos e o anel: o contorno segue as bordas dos caminhos, com bordas `GrassOnStoneCurbed` contínuas (máscara N=1 E=2 S=4 W=8) e `Grass` no interior.
- Nenhum canteiro invade as caixas livres de rota; nenhum retângulo grande e plano.
- Posições de árvores, bancos, floreiras e demais objetos não mudam nesta fase. Onde um objeto se sobrepõe a um canteiro, isso é registrado como pendência da fase 3.

Aceite: toda célula de grama tem máscara de borda coerente com seus vizinhos; não há célula de grama isolada; conferido por teste sobre o Tilemap salvo e por inspeção visual em cada região.

### GROUND-04 — Distinção entre superfícies

- Três níveis de leitura: base da praça (periferia), caminho e anel/pátio. O método de distinção depende de D1.
- Variações de pedra e overlays continuam discretos e deliberados; nada de tingir o mapa inteiro.

Aceite: na Game View, a periferia, o caminho e o anel são distinguíveis lado a lado sem rótulos; a diferença não depende de objetos.

### GROUND-05 — Preservação e estados

- Player, câmera, perímetro, HUD, Transforms e colliders de todos os objetos permanecem inalterados. O chão não ganha colliders.
- Rotas do LD01 conservam a caixa 2×2 livre, amostrada a cada 0,5 unidade; spawn e destinos continuam acessíveis.
- Os estados Before e After usam as mesmas células, pivôs e footprints (FULL-05); toda peça nova tem par nos dois estados.
- PNGs e metas existentes não são editados; derivados novos são cópias com tratamento registrado.
- Velocidade 5, câmera 7,5 e física 2D permanecem. Pixel perfect, PPU e filtro não são alterados nesta fase.

### GROUND-06 — Etapas e evidências

1. **Blockout:** camadas de caminho, anel e canteiros com cores lisas; capturas de vista geral e Game View 16:9 (spawn, fonte, jardim, comércio). Só segue para a arte se a leitura espacial estiver boa.
2. **Arte:** aplicar os tiles escolhidos, bordas e overlays; inspecionar emendas em mosaicos reais e na Game View.
3. **Integração:** testes existentes (hoje 17 EditMode, 50 PlayMode), novos testes de GROUND-01..03, salvar/reabrir a cena e percurso pelas regiões. Evidências em `docs/aurora-ground-hierarchy-evidence.md`; sem declarar funcionamento no Unity sem execução no Editor.

## Decisões pendentes

- **D1 — Como distinguir caminho/anel/periferia, já que `Stone_00..11` são quase iguais.** Recomendação: tint por camada de Tilemap mais bordas, testado primeiro em mosaico, sem criar arte. Alternativas: derivados de importação com RGB ajustado (cópias registradas) ou peças novas da prancha de origem (exigem certificação de emenda). Se o tint ficar chapado, escalo para derivados.
- **D2 — Onde aplicar.** Recomendação: editar `PlazaTerrainV2Prototype` nesta branch (o histórico preserva o anterior e os testes continuam apontando para ela). Alternativa: nova cópia da cena.
- **D3 — Geometria do anel.** Raio externo 6–7, a confirmar pela medição do apoio da fonte no blockout, ou fixar agora.
- **D4 — Contorno por célula do `Stone`.** Cada peça tem contorno escuro próprio, o que forma uma grade visível. Tratar isso é escopo da fase 1 (importação/escala) ou da escolha de tiles; aqui só medimos se atrapalha a leitura dos caminhos. Confirmar que fica fora desta fase.

- **D5 — Assets novos.** Recomendação: nenhum nesta fase; resolver com os assets existentes (D1) e listar as peças que faltarem (caminho, anel, bordas). Se o usuário quiser gerar peças, é um spike separado: um único tileset de transição pedra↔caminho gerado com PixelLab MCP, no mesmo tamanho de célula da arte atual, avaliado numa cena de teste antes de qualquer uso. O pack Village Top Down (PixelJad) fica como referência, não como fonte, por escala de pixel e licença (CC BY-ND 4.0 com texto que permite modificar; ambíguo). Nenhum serviço externo é conectado nem token configurado sem decisão do usuário.

## Fora desta fase

PPU, filtro, mipmaps, pixel perfect e câmera (fase 1); reposicionar árvores, bancos, fachadas, novas construções, Banco e Cafeteria (fase 3); Tile Palette/RuleTiles como fluxo permanente de edição (fase 4); estados narrativos, memória, diálogo, portão; PNGs originais; arbustos rejeitados; commit, push e merge sem autorização.

## Registro de execução

2026-10-23. Decisão em [ADR-005](../decisions/ADR-005-hierarquia-do-chao.md); evidências em [aurora-ground-hierarchy-evidence](../aurora-ground-hierarchy-evidence.md).

- D1 foi aplicada como cor por célula no `TerrainV2Ground`, e não como tint por camada: tint só escurece e os canteiros vivem no mesmo Tilemap. O efeito pedido (tom por superfície, sem arte nova) é o mesmo.
- D3: o raio do pátio ficou em 6,5, com anel de uma célula (5,5 < r ≤ 6,5), dentro da faixa proposta de 6–7. Não houve medição do apoio da fonte; o valor foi aprovado pela vista do blockout. O anel discretizado tem 8 arcos ligados só pela diagonal.
- GROUND-01: o manifesto usa largura 5 nos eixos `Fonte` e `Saida` (trecho norte) e 3 nas ramificações. Como os centros das células ficam em meio-inteiro e as linhas centrais em inteiro, a cena pinta **6 células nos eixos** (dentro de 4–6) e **4 células nas ramificações**, fora da faixa original 2–3. **Decisão do usuário (2026-10-23):** aceitar 4 células e alterar a faixa das ramificações para 2–4. O teste `BranchesAreTwoToFourCellsWide` verifica a largura. Correção aprovada no blockout: `Comercio` começa no ponto 2 da rota, para eliminar duas células salientes no pátio.
- GROUND-03: nenhum canteiro precisou de recorte. Os envelopes já excluíam células a menos de 2 unidades das linhas centrais; em relação à borda pintada dos caminhos, a folga mínima é 1 unidade e há canteiros encostados no caminho.
- GROUND-05: além da cena, mudaram os 24 assets `Tile` de pedra (`m_Flags` 1 → 0), necessários para a cor por célula sobreviver ao carregamento. Eles só são usados nesta cena. Nenhum PNG ou `.meta` existente mudou.
- Cores finais aprovadas pelo usuário; valores em `docs/aurora-ground-hierarchy-layout.json`.
