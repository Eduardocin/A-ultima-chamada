# Aurora Terrain v2 — expansão seletiva

2026-10-23. Autorização: aplicar as partes boas; adiar arbustos com recortes ruins. Requisitos FULL-01..06 em [spec](specs/aurora-terrain-v2-expansion.md), executados na cópia `Assets/Scenes/PlazaTerrainV2Prototype.unity`.

A amostra 12×10 foi substituída por 3.072 células de terreno modular, origem (-32,-24), célula de uma unidade. A fonte agora apoia no pavimento contínuo. As três camadas históricas de Tilemap têm renderers desabilitados e SurfaceGeometry ficou inativa apenas nesta cópia. Não existem colliders no chão V2.

São sete canteiros separados, com 138 células no total: NW principal 19, NW externo 15, NE 13, SW superior 24, SW inferior 23, SE superior 22 e SE inferior 22. O manifesto contém os envelopes em linhas; a autoria recorta as células a menos de duas unidades dos eixos dos trajetos aprovados. Bordas usam máscaras NESW de GrassOnStoneCurbed; interiores usam Grass. Detalhes esparsos ficam numa camada própria.

Foram removidos 99 arbustos/hedges antigos junto com seus 99 colliders. Somente dois exemplares do par Shrub_00 foram acrescentados aos canteiros NW e SW. Shrub_01..05 e todos os Hedge permanecem importados para avaliação futura e não são usados na cena revisada. PNGs e metas existentes não foram alterados.

Os 224 objetos restantes da hierarquia Environment foram comparados com a origem: transformações, componentes e referências preservados. A única normalização adicional é a lista de filhos dos pais que perderam arbustos; cada filho retido continua sendo conferido individualmente. Player, câmera, perímetro e HUD foram comparados integralmente com snapshot da cópia anterior. Fonte, árvores, fachadas, bancos e portão conservam seus apoios.

## Verificações e capturas

- [Estados](evidence/aurora-terrain-v2/world/states.json): Before/After têm as mesmas células, colliders e componentes protegidos. A comparação foi descartada ao reabrir Before.
- [Integração e guardas](evidence/aurora-terrain-v2/world/integration-validation.json): 73 pares com dimensões/pivôs/64 PPU iguais; Point sem mipmaps/compressão; recusa de cena suja, cena salva divergente e manifesto divergente; reaplicação sem mudança nos bytes da cena; nenhum collider da vegetação removida sobreviveu.
- Contrato PlayMode: três testes falharam na amostra pela ausência da expansão e passaram após a autoria. Conferem 64×48 células, sete componentes verdes, centro pavimentado, referências e rotas livres 2×2 a cada 0,5 unidade, conectadas ao spawn.
- [Overview Before](evidence/aurora-terrain-v2/world/overview-before.png) e [After](evidence/aurora-terrain-v2/world/overview-after.png): câmera temporária 1600×1200 para inspeção global. Não são Game View.
- Capturas regionais Base/NW/NE/SW/SE foram geradas e inspecionadas em ordem de aplicação. A cópia foi salva e reaberta entre a autoria e os testes.

Regressão final pelo Editor: [50/50 PlayMode](evidence/aurora-terrain-v2/world/playmode-final.json) e [17/17 EditMode](evidence/aurora-terrain-v2/world/editmode-final.json), zero falhas. O [percurso virtual](evidence/aurora-terrain-v2/world/tour-before.json) concluiu 41/41 apoios, frames 286→32389, 70,40 s, aspect 1,77778; WASD virtual passou pela entrada, física e câmera reais. As capturas Game View Before/After da [fonte](evidence/aurora-terrain-v2/world/after-fountain.png) e do [jardim](evidence/aurora-terrain-v2/world/after-garden.png) incluem a troca dos 66 sprites; um teste separado verifica a reversão para os mesmos Before. Comparações esperam a parada do player e conferem câmera imóvel.

[Hashes finais](evidence/aurora-terrain-v2/world/protected-files.json): 765 arquivos existentes conferidos, zero divergências; stage original vazio. Cena original/meta, arte/metas, prefabs, controles, scripts existentes, ProjectSettings e pacotes preservados. Cena V2 reaberta limpa em Edit Mode/Before; runInBackground=false e preset Game View restaurados. [Console atual](evidence/aurora-terrain-v2/world/console-final.json) sem erros/warnings e compilationFailed=false; o histórico do Pipeline continua contendo erros/avisos anteriores, sem ser apagado. [Revisão independente](evidence/aurora-terrain-v2/world/final-review.md): sem achados materiais, incluindo a correção fonte/árvores.

## Limites

Esta etapa integra o terreno selecionado e a apresentação dos pares da fonte/árvores. Os demais objetos antigos continuam com a aparência anterior também durante a comparação After; não há transformação automática, memória, diálogos ou portão funcional novos. O percurso virtual não substitui o aceite com teclado físico, que o usuário deixou para depois. A composição permanece um protótipo, com espaços abertos e objetos provisórios. Não conclui a sprint nem a revisão completa do level design.

Correção durante a execução: o usuário observou que fonte e árvores continuavam iguais nas duas apresentações. FULL-05 foi atualizado para conectar os pares existentes. O teste de regressão reproduziu a falha na CentralFountain antes da correção. A apresentação agora troca uma fonte, uma árvore maior e 64 árvores menores; a reversão precisa recuperar os mesmos sprites Before.

O [mapa dos pares](aurora-terrain-v2-object-states.json) registra caminhos, contagens e hashes. Dois derivados são cópias de bytes das artes After existentes: LDHeroTreeAfter usa PPU 235 e pivô (0,5; 0), iguais à árvore maior Before; LDFountainAfter usa PPU 74,25 e pivô (0,5; 0), mantendo largura de quatro unidades. A altura da fonte varia de aproximadamente 3,77 para 3,91 unidades por causa das dimensões diferentes do desenho original. Nenhum Transform ou collider varia. A diferença de altura é explícita; não houve esticamento de imagem nem mudança nos importadores originais.

Os auxiliares em AgentScripts são de autoria/validação pelo Editor; a cena salva não depende deles nem dos JSONs para rodar. O usuário autorizou posteriormente registrar e enviar o trabalho numa branch distinta. A [branch codex/aurora-terrain-v2](https://github.com/Eduardocin/A-ultima-chamada/tree/codex/aurora-terrain-v2) foi enviada com o commit de implementação `d50c0bf`; SHA remoto conferido e 390 objetos/132 MB enviados pelo Git LFS. O registro inclui os protótipos anteriores e as dependências da praça, que ainda não estavam versionados. [Registro de publicação](evidence/aurora-terrain-v2/world/publication.json).

As alterações locais anteriores de ProjectSettings/ProjectSettings.asset, EditorBuildSettings.asset e SceneTemplateSettings.json ficaram fora do commit, preservadas no checkout. Nenhum merge ou PR foi realizado. O stage original do usuário estava vazio.
