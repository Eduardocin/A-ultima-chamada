# Praça — inventário de arte

Inspeção: 2026-10-22. Escopo: Etapa A do texto fornecido pelo usuário. Fontes em `Assets/Art/Environment/Plaza/Source`. Os 7 PNGs representam 6 imagens únicas; a duplicata permanece preservada. Inspeção visual das 6 imagens únicas com leitura técnica das 7.

## Catálogo

Os nomes abreviados abaixo identificam os nomes completos existentes em Source; nenhum original foi renomeado.

| Arquivo | Dimensões | Elementos identificados | Uso recomendado |
| --- | --- | --- | --- |
| ChatGPT Image Oct 22, 2026, 06_00_35 PM-1.png | 1448×1086 | Pisos, caminhos, medalhão circular, bordas, escadas, pedras, partes de fonte; variantes frias/quentes | Candidatos a Terrain e Structures; testar emendas antes de Tilemaps |
| ChatGPT Image Oct 22, 2026, 06_00_36 PM-2.png | 1448×1086 | Fonte completa e peças, árvores, bancos, postes, fotografia, bilhetes, portão, vasos, barraca, mesas, caixas, barris e muros | Principal fonte de Props e pares Before/After para a amostra |
| ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png | 1448×1086 | Telhados, chaminés, paredes, colunas, janelas, portas, arcos, balaustradas, banners, escadas e fachadas comerciais | Structures; segunda rodada após validar escala e perspectiva |
| ChatGPT Image Oct 22, 2026, 06_02_42 PM-2.png | 1448×1086 | Arbustos, cercas vivas, flores, pedras, muros, cercas, portões, arcos, pontes, escadas, postes e desníveis | Vegetation e Structures; manchas de terreno exigem atenção ao alpha |
| Pixel Art Plaza Before and After-2.png | 1536×1024 | Duas composições da Praça, catálogo com legendas, personagem de referência e paleta | Referência de composição; fundos e textos impedem extração direta limpa |
| Tileset da Praça de Aurora.png | 1536×1024 | Duas composições, catálogo, objetos, construções, vegetação e efeitos ilustrados | Referência artística; não contém animações prontas |
| Tileset da Praça de Aurora-1.png | 1536×1024 | Duplicata binária do arquivo anterior | Preservar original; não duplicar derivados |

## Constatações técnicas

- PNGs lidos como RGBA. Amostragem a cada 4 pixels nos dois eixos encontrou pixels totalmente transparentes nas quatro pranchas de peças, com muitos pixels parcialmente transparentes inclusive dentro dos desenhos.
- Nas três pranchas com legendas não houve pixels totalmente transparentes na amostra. Isso não prova ausência em todos os pixels.
- Amostragem adicional a cada 8 pixels encontrou alpha frequente entre 249 e 251 em três pranchas de peças; na de vegetação, entre 247 e 250. Nas referências com legendas, entre 244 e 249. Valores variam: não tratar os desenhos como opacos nem aplicar um limiar global sem revisão.
- A visualização mostra franjas vermelhas, amarelas e rosas principalmente nas metades restauradas. É necessário testar os recortes sobre fundos claros e escuros para distinguir RGB residual transparente de halos realmente visíveis.
- Peças têm espaçamento, tamanhos e contornos irregulares. Os rótulos 16×16 nas referências não demonstram grade utilizável. Não foi certificada nenhuma peça como tile seamless.
- Pares BEFORE/AFTER têm diferenças de silhueta, dimensões e iluminação. Não assumir retângulos e pivôs idênticos sem conferir o ponto de apoio no chão.
- A fonte BEFORE da prancha de objetos já contém água desenhada. Não atende literalmente ao estado seco/inativo do anexo sem tratamento ou escolha de outra peça. A água AFTER é estática, sem frames comprovados de animação.

## Triagem inicial

| Categoria | Candidato | Condição antes de uso |
| --- | --- | --- |
| Piso | Bloco quadrado simples da primeira prancha | Medir recorte e testar mosaico 3×3; rejeitar emendas evidentes |
| Banco | Primeiro banco frio e primeiro banco florido da segunda prancha | Recorte individual, revisão de bordas e alinhamento da base |
| Poste | Poste simples apagado/aceso da segunda prancha | Preservar ou tratar glow separadamente; testar halo |
| Árvore | Duas árvores da segunda prancha | Conferir recorte sem corte da copa, base e diferença de escala |
| Fonte | Duas fontes completas da segunda prancha | Testar contorno; registrar que água estática não representa a transformação final |
| Vegetação | Arbustos e vasos isolados | Selecionar contornos separados; manchas de pétalas não são tiles prontos |
| Construções | Fachadas e muros da terceira prancha | Adiar até validar módulo e perspectiva com o personagem |
| Portão | Fechado/aberto da segunda prancha | Adiar comportamento; imagens não constituem um sistema de bloqueio |

Os candidatos ainda não são sprites aprovados. A extração e o tratamento não foram executados. Não houve execução do Unity nem certificação de escala, colisões ou integração visual.

## Resultado posterior da amostra — 2026-10-22

A afirmação anterior registra o estado ao final do inventário. Após aprovação da spec e do plano, sete derivados foram extraídos e revisados no Unity: piso e pares banco/poste/fonte. As árvores foram rejeitadas por corte de copa e fragmentos vizinhos. Não foi necessário alterar RGB/alpha dos derivados aceitos: as franjas chamativas da visualização inicial não se apresentaram como contaminação evidente nos painéis compostos e na escala da cena. Recortes das fontes foram ajustados para excluir fragmentos vizinhos.

Retângulos, dimensões, decisões, PPU, pivôs e hashes em [catálogo de recortes](plaza-art-slices.json). Cena separada e verificações reais em [evidências](plaza-art-prototype-evidence.md). A escala foi conferida contra silhueta neutra de uma unidade; o personagem artístico definitivo permanece pendente. Colisões e integração de gameplay não fazem parte desta amostra.

Tratamento posterior autorizado: as árvores têm agora derivados reconstruídos por image_gen e integrados na cena; os recortes originais continuam historicamente rejeitados. [Processo, prompts e validação do par](plaza-tree-treatment.md). Os nove derivados atuais estão no catálogo, que distingue edição por IA de recorte literal.
