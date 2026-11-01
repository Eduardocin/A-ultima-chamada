# Barris, caixas e cercas restaurados — 2026-11-01

VAR-01..03, ampliação expressamente solicitada pelo usuário após a revisão dos pares. Três imagens After produzidas por imagegen usando os próprios sprites Before como alvos de edição. Os PNGs e metas Before permanecem intactos.

- `Assets/Art/Environment/Plaza/Props/PlazaWoodenBarrelAfter.png`: madeira quente recuperada e ferragens limpas; três instâncias.
- `Assets/Art/Environment/Plaza/Props/PlazaWoodenCrateAfter.png`: tábuas reparadas e ferragens preservadas; três instâncias.
- `Assets/Art/Environment/Plaza/Structures/PlazaIronFenceAfter.png`: ferro limpo, pilares claros e folhagem verde com flores discretas; duas instâncias. Não altera o portão ou suas regras.

Importação pelo TextureImporter, com transparência, Point e compressão desativada. Largura visível e apoio alinhados aos originais por PPU/pivô, considerando o redimensionamento automático de textura do Unity. Nenhum transform ou collider foi ajustado para acomodar a imagem. Os oito renderers receberam referências explícitas na PlazaNarrativePresentation e os três pares entraram na configuração usada pelo painel Before/After.

Evidências em `docs/evidence/plaza-restored-props/`:

- `authoring.json`: oito instâncias; transforms, campos físicos e renderers de telhados encontrados na cena preservados. Apenas cache derivado de tiling é excluído da comparação quando Auto Tiling está desativado.
- `visual-comparison.json`: oito instâncias no Before e no After, nenhuma no estado incorreto.
- `barrels-*.png`, `crates-*.png`, `fences-*.png`: capturas reais do contexto pelo Editor; visualizadas após a autoria.
- `barrel-isolated-*.png`, `crate-isolated-*.png`, `fence-isolated-*.png`: a mesma câmera renderizando somente uma peça representativa para conferir silhueta, tamanho e apoio. Ocultação transitória dos demais renderers restaurada imediatamente, sem mover objetos.

Alguns barris já ficam encobertos pelas fachadas no posicionamento atual, e parte das caixas também fica atrás dos prédios. Isso foi preservado; as imagens isoladas confirmam a arte e o pareamento mesmo onde o contexto encobre a peça. Não foi feita reorganização de cenário.

A cena aberta tinha alterações de autoria do usuário ainda não salvas. Um backup nativo foi preservado em `Assets/_Recovery/BeforeRestoredProps-20261101-123916.unity` antes da intervenção; essa pasta não é versionada. As autorias abertas foram conservadas no salvamento. A prévia capturada no início da aplicação era After e foi restaurada ao final. Não foram executados testes automatizados, Play Mode, percurso no jogo ou build nesta alteração, conforme preferência do usuário. O acabamento visual ainda pode receber o aceite do usuário.

Integração na mesma branch `codex/aurora-large-map`, [PR #8](https://github.com/Eduardocin/A-ultima-chamada/pull/8), base development. Nenhum merge remoto autorizado ou efetuado.
