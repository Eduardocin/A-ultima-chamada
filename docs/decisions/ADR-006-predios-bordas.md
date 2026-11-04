# ADR-006 — Prédios das bordas norte e nordeste

Data: 2026-10-26. Status: **aceita** pela spec BLD aprovada em 2026-10-23, pela decisão de encaixe e pelo aceite visual do usuário em 2026-10-26.

## Contexto

A fase 3a substitui as duas fachadas cinza do comércio e as árvores cobertas no norte, usando exclusivamente recortes da prancha de estruturas existente. A cena de trabalho é `PlazaTerrainV2Prototype`; a praça original permanece preservada.

## Decisão

- Usar lojas inteiras com toldo, módulos de telhado e complementos em sete variantes de prefab para onze instâncias: cinco lojas voltadas ao sul no nordeste e seis prédios no norte, incluindo a fachada da Cafeteria junto ao portão.
- Recortar os 21 pares aprovados; importar os 42 derivados a 48,5 PPU, Point, sem mipmaps/compressão e pivô central na base. Igualar larguras com margens transparentes. Os IDs After são resolvidos pelo campo `pair`, pois a numeração nem sempre coincide com a do Before.
- Remover franja somente nos derivados, com limiar medido até 64 e contagens/hashes registrados no manifesto. Manter comparações sobre três fundos.
- Criar apenas um collider 2D na faixa da base de cada prédio; filhos visuais usam `WorldDepthOrder` ancorado na raiz. Variar loja, telhado e complemento entre vizinhos.
- Colocar o norte em **y≈16,8**, decisão expressa do usuário após medir a altura das peças. A base anterior em 19,5 não comportava fachada + telhado até y=24. Escala, topo do mapa e espaço de pelo menos três unidades de cada lado do eixo do portão foram preservados.
- Assentar os telhados pelo contato opaco (alpha≥128 na coluna central do módulo), usando um offset fixo válido nos dois estados e pequena sobreposição de 0,025 unidade. O retângulo do sprite inclui transparência sob as empenas.
- Manter Before/After como apresentação de Editor nesta fase. O ciclo de comparação não adiciona troca de estado ao gameplay; a cena é salva e reaberta em Before.

## Alternativas consideradas

Arte nova e packs externos foram excluídos pelo escopo aprovado. Manter a base norte em 19,5 e recompor os telhados sobre as fachadas foi apresentado como alternativa; o usuário escolheu deslocar a fileira. Alterar PPU, câmera ou limites do mapa não foi necessário.

## Consequências

Os manifestos de recortes e layout registram as peças, os pares e as instâncias. Prefabs podem ser reutilizados sem sobrescrever conteúdo divergente. A alteração visual da montagem atual foi aprovada pelo usuário nas seis capturas de norte, comércio e visão geral, em Before/After.

As duas fachadas cinza incluem `Environment/Landscape/WestHouseVolume` e `EastHouseVolume`, além dos sprites antigos `Environment/Dressing/Commerce/WestStorefront` e `EastStorefront`; essa identificação foi corrigida na spec por inspeção no Editor. Foram removidas somente as seis árvores e os gradis já previstos. O registro de estados do terreno passou a contar 58 cerejeiras e uma árvore hero.

Requisitos afetados: **BLD-01 a BLD-06**. Sem interiores, abertura do portão, geração de imagens, alteração de pacotes ou mudança nas configurações globais do projeto.

As quatro falhas conhecidas das suítes de teclado virtual continuam registradas nas evidências; o aceite visual não substitui o percurso com entrada real. Integração e versionamento pela equipe permanecem necessários.
