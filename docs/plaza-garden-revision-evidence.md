# Casa e dois jardins — evidências de 2026-10-30

Implementação local na branch `codex/aurora-large-map`, cena `PlazaTerrainV2Prototype`. [Requisitos e plano](specs/plaza-garden-revision.md). Sem commit, push ou merge; aceite visual do usuário pendente.

## Resultado

- **JAR-01:** `TerraceMarketStall` mantém o sprite original no Before e troca para a construção restaurada no After, pelo painel e pela memória Amizade. Posição (24, -13), escala, apoio e parâmetros físicos do collider preservados. Variante gerada com image_gen a partir do original; segunda versão corrigiu transparência excessiva. Importação Point, sem mipmaps/compressão, dimensão importada 256×182 com PPU proporcional ao sprite original 257×183. GUID final `3211356aa1eec554cb77012093005ea5`.
- **JAR-02:** jardim de 21 tiles ao redor da árvore isolada (26.06, -1.05), com quatro arbustos floridos/secos existentes.
- **JAR-03:** jardim de 38 tiles no trecho escuro oeste, abaixo do banco de Caio, com quatro arbustos existentes. Banco, Caio e fotografia mantêm posição e acesso pelo piso à direita/norte.
- **JAR-04:** sem novos colliders, sem alterações externas de terreno, sem mudanças de controles, animação, portão, pacotes ou renderização global. Cena salva fora do Play com a prévia **After** encontrada no início; a partida continua começando Before.

## Verificação executada

Uma checagem final localizada no Editor alternou Before→After→Before, conferiu os pares dos 59 tiles e da construção e registrou capturas dos três locais. `verification.json`: zero scripts ausentes, zero tiles externos alterados, zero colliders novos; referências dos novos tiles presentes na apresentação narrativa. Comparação de Transforms e parâmetros físicos dos colliders com o baseline preservada. Na comparação são normalizados apenas o nome do marcador de prévia Before/After e o cache interno `m_SpriteTilingProperty`, que o Unity atualiza quando o sprite muda; tamanho, offset e demais parâmetros físicos continuam comparados.

Observação real em Play, sem Test Runner: frame 542 no Before e frame 3966 após reconstrução da memória. Os dois registros confirmam construção, 59 tiles e oito plantas no estado esperado. A reconstrução foi acionada diretamente pelo helper de observação; não equivale ao percurso completo com teclado. A correção final alterou somente os pixels do novo sprite, mantendo GUID, dimensões e referências; a captura da casa foi refeita após a correção.

Console final: zero erros e compilação sem falha. Nenhuma suíte ampla nem fixture nova foi executada. `git diff --check` aponta espaços finais em campos vazios do YAML regravado pelo próprio Unity; o arquivo não foi editado manualmente para limpar a serialização. Stage do usuário preservado.

## Capturas e registros

- Casa: [Before](evidence/plaza-garden-revision/house-before.png) / [After final](evidence/plaza-garden-revision/house-after.png).
- Jardim da árvore: [Before](evidence/plaza-garden-revision/tree-garden-before.png) / [After](evidence/plaza-garden-revision/tree-garden-after.png).
- Jardim oeste: [Before](evidence/plaza-garden-revision/west-garden-before.png) / [After](evidence/plaza-garden-revision/west-garden-after.png).
- [Comparação técnica](evidence/plaza-garden-revision/verification.json), [Play Before](evidence/plaza-garden-revision/runtime-before.json), [Play After](evidence/plaza-garden-revision/runtime-after.json), [Console](evidence/plaza-garden-revision/console-final.json).

As imagens são renders reais da cena pelo Editor usando câmera temporária, sem alterar a câmera de jogo; não são capturas do Game View. Backup da cena imediatamente anterior em `Logs/PlazaGardenRevision/before.unity`, não versionado.

Pendente: aceite visual da nova construção e dos jardins pelo usuário e percurso manual de interação com Caio/pistas. A integração narrativa anterior mantém seu próprio roteiro e suas evidências, sem marcar a sprint como concluída.
