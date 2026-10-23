# Praça — segunda seleção de imagens

Status: triagem visual realizada; candidatos ainda não extraídos nem aprovados como sprites. Não constitui evidência de integração no Unity.

## Direção solicitada

Após ver a captura do mapa 64×48, o usuário identificou que a composição artística ainda estava incompleta e pediu o próximo passo: preparar e integrar os demais elementos das pranchas existentes. O objetivo é tornar jardim, comércio, investigação e saída reconhecíveis pela arte do cenário.

## Fontes inspecionadas novamente

Fontes preservadas em `Assets/Art/Environment/Plaza/Source/`:

- **Objetos:** `ChatGPT Image Oct 22, 2026, 06_00_36 PM-2.png` — portão fechado, jardineiras, vasos, mesa, cadeiras, barris e caixas na metade Before.
- **Arquitetura:** `ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png` — fachadas na fileira inferior, muros e arcos na metade Before.
- **Vegetação e limites:** `ChatGPT Image Oct 22, 2026, 06_02_42 PM-2.png` — arbustos secos, sebes, pedras, muros e cercas na metade Before.
- **Terreno:** `ChatGPT Image Oct 22, 2026, 06_00_35 PM-1.png` — bordas, variações de pavimento e folhas na metade Before.

## Candidatos por função

| ID proposto | Localização visual na prancha | Destino de composição | Condição de aceite |
| --- | --- | --- | --- |
| PlazaBoardedStorefrontBefore | Arquitetura, primeira fachada inferior esquerda | Comércio | Contorno completo; porta e toldo legíveis na escala do player; nenhuma peça vizinha |
| PlazaShutteredStorefrontBefore | Arquitetura, segunda fachada inferior esquerda | Comércio | Mesma família de escala/perspectiva da primeira fachada |
| PlazaDryPlanterBefore | Objetos, jardineira retangular abaixo dos postes, à esquerda | Jardim e entorno da fonte | Base completa e sem corte; colisão somente no recipiente |
| PlazaDryUrnBefore | Objetos, vaso/pedestal seco ao lado das jardineiras | Fachadas e investigação | Silhueta isolável, base identificável |
| PlazaDryShrubBefore | Vegetação, arbusto redondo superior esquerdo | Jardim | Não confundir borda da copa com footprint físico |
| PlazaDryHedgeBefore | Vegetação, pequeno bloco de sebe na segunda fileira | Canteiros do jardim | Recorte independente e comprimento coerente; repetição só após testar junção |
| PlazaStoneWallBefore | Vegetação, trecho horizontal de muro na metade esquerda | Jardim e saída | Bases completas; sem juntas presumidas por grade 16×16 |
| PlazaIronFenceBefore | Vegetação, trecho reto de cerca abaixo dos muros | Saída e limite do jardim | Barras completas, sem invadir arco/trecho vizinho |
| PlazaClosedGateBefore | Objetos, portão fechado com pilares à direita dos postes Before | Saída norte | Dois pilares completos e contorno isolável; fechamento apenas visual nesta entrega |
| PlazaWoodenCrateBefore | Objetos, caixa junto à barraca fria | Comércio | Contorno independente; não incluir poste/toldo de outra peça |
| PlazaWoodenBarrelBefore | Objetos, barril isolado na fileira de mesas | Comércio | Base e tampa completas; proporção coerente com fachada |
| PlazaCafeTableBefore | Objetos, mesa redonda no canto inferior esquerdo | Comércio, se houver espaço livre | Contorno sem cadeira incorporada involuntariamente |
| PlazaGroundLeavesBefore | Terreno, pequena mancha de folhas na metade fria | Jardim e bordas dos caminhos | Transparência utilizável e nenhuma moldura retangular aparente sobre o piso |
| PlazaPavingBorderBefore | Terreno, borda reta de pedra sob o medalhão circular | Delimitação de canteiro/caminho | Junções revisadas; usar como segmento independente se não repetir bem |

Identificações acima são visuais. Os retângulos finais em pixels, PPU, pivôs, hashes e decisões serão medidos/registrados no catálogo durante a extração aprovada. Não usar coordenadas estimadas como recortes aceitos.

## Problemas a verificar

- As metades After têm flores, brilho e franjas muito diferentes; o conjunto desta entrega parte das metades frias Before.
- Fachadas são peças frontais completas, não um kit de edifícios automaticamente encaixável. Usar peças independentes com escala uniforme.
- Há peças próximas ou encostadas. Um recorte retangular pode incluir fragmentos vizinhos; rejeitar ou escolher outro candidato quando isso ocorrer.
- Transparência parcial e cores de borda exigem composição sobre branco, preto e o piso real; a visualização isolada não certifica o alpha.
- Caminhos existentes são tint no piso atual. Uma variação adicional de piso só pode substituí-lo depois de um mosaico real sem frestas; isso não bloqueia a integração dos objetos acima.
- Portão e fachadas não acrescentam transição ou interação. A saída continua fechada e o player continua com silhueta provisória.

## Resultado desta triagem

Há candidatos suficientes para propor uma segunda rodada de extração e composição. Nenhum sprite novo foi importado nesta revisão, nenhuma cena foi alterada e nenhuma aceitação visual no Editor foi antecipada. Critérios propostos em [PLAZA-DRESS](specs/plaza-visual-dressing.md).
