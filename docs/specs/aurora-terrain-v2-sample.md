# AURORA-V2 — Importação e amostra de terreno

Data: 2026-10-23. Preparação/importação e primeira amostra experimental autorizadas pelo pedido «importe eles para dentro do projeto e siga o plano enviado». Expansão para o mapa inteiro depende do gate visual e da aprovação do desenho final; não é consequência automática da importação.

## Requisitos desta etapa

- V2-01: copiar os 146 PNGs de Before/After do pacote fornecido para Assets/Art/Environment/AuroraTerrainV2, mantendo nomes, categorias, pixels e hashes. Não instalar automaticamente o importador recebido.
- V2-02: sprites Single, Point, 64 PPU, sem compressão/mipmaps. Terreno 64×64 = 1 unidade; Shrub 128×128 = 2 unidades; Hedge 256×128 = 4×2. Pivot central no terreno e apoio compartilhado no par de vegetação. Tiles sem colisão, vegetação independente.
- V2-03: preservar PlazaExplorationPrototype e seus assets/metas; criar PlazaTerrainV2Prototype pelo Editor. Na cópia, sobrepor somente amostra 12×10 no acesso oeste da fonte, x=-17..-6, y=-5..4. Fonte (0,0), spawn (0,-18), portão norte, câmera 7,5, movimento 5 e ancoragens existentes permanecem.
- V2-04: pedra com distribuição determinística de variantes; canteiro pequeno de 13 células, com reentrâncias e transições Curbed por vizinhança N=1 E=2 S=4 W=8; poucos overlays e dois arbustos de silhuetas diferentes. Sem arbustos no entorno circular da fonte nesta amostra.
- V2-05: comparar Before/After somente pela apresentação da amostra, mantendo células, posições e footprints. Não criar gatilho de memória ou afirmar transformação narrativa; esses componentes não existem neste checkout.
- V2-06: validar importação/pares, máscaras, continuidade visual, alpha e escala; capturar Game View real com player e fonte próximos. Registrar limitações antes de propor a expansão.

## Expansão proposta, ainda não executada

Preservar o mapa 64×48, fonte central, jardim NW, comércio NE, recanto SW, estar SE, entrada sul e saída real ao norte. O esquema do pacote usa coordenadas de planejamento; não autoriza deslocar o portão atual. Pedra até a fonte, removendo o círculo de solo/arbustos apenas na futura variante aprovada. Sete canteiros distribuídos em dois núcleos NW, dois SW, dois SE e uma faixa comercial NE, respeitando percursos livres de duas unidades. Vegetação em grupos assimétricos de 2–4; densidade maior nas bordas e menor nos corredores. Capturas por zona antes de prosseguir.

O pacote é material de referência. O importador foi revisado; faltava configurar pivôs de apoio e validar resultados. A adaptação fica em AgentScripts, sem MenuItem, AssetPostprocessor ou componentes de gameplay.

Isolamento desta etapa: cópia de cena e novos assets; manter o checkout existente e as alterações locais. Nenhum commit, push, merge, pacote ou ajuste global autorizado/necessário.
