# Aurora Terrain v2 — desenho proposto para expansão

Desenho aprovado em 2026-10-23 pela instrução «Vamos aplicar só as partes que ficaram boas os arbustos que ainda tem recortes ruins deixamos para uma próxima fase». Executar na cópia PlazaTerrainV2Prototype. Terreno modular aprovado; pares de vegetação com contorno ruim ficam excluídos desta aplicação.

## Ancoragens existentes

Coordenadas de mundo da cena local, sem converter os envelopes do guia em novos Transforms: fonte (0,0), cerejeira principal (-21,11), fachadas (15.5,11) e (24.5,11), recanto de investigação próximo de (-18,-15), estar sudeste (18,-10), spawn (0,-18), aproximação do portão norte (0,21). Câmera 7,5, Grid de uma unidade e velocidade 5. Nenhum Caio, carta, fotografia, gatilho de memória ou MemoryGate existe nesta cópia; não serão inventados nesta revisão.

## Terreno e sete canteiros

| Zona | Envelope inicial em coordenadas de mundo | Composição |
|---|---|---|
| Centro | faixa em torno da fonte e quatro acessos | Pedra contínua até o apoio da fonte; retirar da variante o disco verde e os cinco arbustos equidistantes. Preservar marco e mobiliário útil. |
| NW principal | x=-24..-17, y=10..14 | Canteiro recortado em torno da cerejeira, banco próximo e dois pequenos grupos assimétricos. |
| NW externo | x=-30..-26, y=8..14 | Canteiro estreito junto à árvore e muro existentes; hedge apenas se seu par tiver contorno aceitável. |
| SW superior | x=-28..-22, y=-12..-8 | Borda vegetal/grama sob as árvores, sem ocupar aproximação do banco reservado. |
| SW inferior | x=-29..-24, y=-17..-13 | Núcleo menor emoldurando banco e vaso, mantendo a rota de retorno pelo sul. |
| SE superior | x=11..16, y=-10..-6 | Canteiro junto às árvores e banco; abrir ligação com o anel e a lateral. |
| SE inferior | x=24..29, y=-20..-16 | Canteiro de borda, separado da barraca e seus apoios. |
| NE pontual | x=11..16, y=7..9 | Floreiras/vegetação baixa junto ao comércio; frente pavimentada e corredor central livres. |

Os sete envelopes verdes não são retângulos a preencher. Cada forma deve ter reentrâncias e ser recortada contra os trajetos reais: preservar pelo menos duas unidades livres e os acessos de aproximação. A pedra é predominante. Os quatro eixos têm leitura de 4–6 tiles quando o espaço existente comportar; ramificações de 2–3, sem apertar o corredor de duas unidades já validado.

Stone_00..03 compõem a maior parte da base com variação determinística discreta; as outras variantes aparecem esparsamente. Curbed/GrassOnStone usam a máscara NESW; centros usam Grass e overlays ficam em camada separada, localizados. Não tintar o mapa inteiro de preto. Não esticar os sprites.

## Ordem e gates

Fonte → jardim NW → comércio NE → sul/SW → SE e bordas. Em cada zona: captura do chão antes da decoração, conferir continuidade/cantos, colocar somente vegetação revisada e capturar novamente. Antes e depois conservam células, pontos críticos, pivôs e footprints. Nenhuma integração narrativa nova nesta etapa.

Decisão aprovada: expandir o terreno; não multiplicar os pares de vegetação rejeitados. Shrub_00 é o par de contorno aceitável para uso pontual; Shrub_01..05 e Hedges não entram nesta fase. Os agrupamentos antigos de arbustos soltos e o anel de arbustos da fonte saem apenas da cópia; árvores, vasos, bancos, fachadas, portão e pontos de acesso são preservados. Contagem de arquivos e importação válida não certificam qualidade artística.

Correção posterior solicitada pelo usuário: fonte e todas as árvores acompanham seus pares Before/After na comparação. Seus apoios, Transforms e colliders permanecem. A [spec FULL-05](specs/aurora-terrain-v2-expansion.md) registra o ajuste de importação da árvore maior/fonte, sem modificar os PNGs/metas originais.
