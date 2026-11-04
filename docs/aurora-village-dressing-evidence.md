# Jardins e luzes da vila — evidências

2026-10-27. Alvo exclusivo: `Assets/Scenes/PlazaTerrainV2Prototype.unity`. Spec VILA aprovada e fonte aprovada visualmente pelo usuário na captura `after-source.png`. Não houve commit, push, PR ou merge.

## Entrega e preservação

- 71 arbustos floridos: 20 compõem quatro setores da fonte; 51 complementam bordas dos jardins existentes. Vinte apoios baixos de pedra dão suporte aos setores sobre o pavimento.
- Três floreiras, duas famílias de vegetação com pares Before/After e dois postes novos. Sem árvores novas ou alteração do terreno.
- Os 12 postes atuais do usuário receberam luzes filhas, junto dos dois novos: 14 `Light2D` locais. Antes apagadas, After acesas. Componentes e posições originais preservados.
- A cena foi protegida ainda dirty em `Assets/_Recovery/BeforeVillageDressing-20261027.unity`. O baseline desta etapa tem 290 objetos e 550 hashes de arte/configurações/pacotes. A fonte atual está em (-0,11; -2,05); nenhuma restauração histórica foi aplicada.
- `final-preservation.json` registra a conferência do conteúdo original e o hash mais recente da cena salva em Before. Tilemaps são comparados por dados usados de cada célula, porque o Editor reindexa caches internos ao alternar apresentação.

## Apresentação e arte

`VillageDecorPresentation` usa referências serializadas à fonte After, pares de sprites e luzes. Fonte ausente/desabilitada, par incompleto ou proprietário desabilitado apagam as luzes. Desabilitar o componente restaura Before. Não altera Transforms, materiais, colisores ou estado global do jogo.

A arte existente `Shrub_00` foi reaproveitada. Dois recortes de recipientes foram rejeitados por conter vizinhos/fundo, preservados em `asset-review`. Uma floreira After limpa foi gerada no PixelLab usando o recipiente Before como referência, custo confirmado de uma geração. Saldo final MCP: 39/40 gratuitas; 19 ainda disponíveis para objetos e 20 reservadas ao personagem. Nenhum crédito pago consumido. Origem e tratamentos em `village-dressing-assets.json`; consumo em `pixellab-generation-budget.md`.

## Iluminação real e medição

Materiais existentes `Sprite-Lit-Default` respondem à luz; água/shaders e HUD preservados. Luz branca global local à cena, intensidade 1, mantém o ambiente anterior. Luzes pontuais usam o estilo Additive já existente, cor (1; 0,66; 0,3), intensidade 0,28, raio externo 3,2 e falloff 0,7. Sem sombras ou pós-processamento novos.

Comparação real em Play Mode, câmera ortográfica 7,5, 1280×720, jogador parado e água temporariamente desabilitada para isolar a luz:

- Frames distintos 36040, 37700 e 39253, com zero/zero/duas luzes locais ligadas.
- Sem luzes versus somente ambiente branco: diferença máxima **zero**.
- Somente ambiente versus dois postes: 71.935 pixels alterados, diferença máxima 119/255; **zero pixels alterados fora dos dois raios**, com margem de quatro pixels. A água e a apresentação foram restauradas depois.
- `lighting-comparison.json` e os três PNGs registram a comparação. A tentativa anterior no mesmo frame de Edit Mode foi descartada por caches de luz/água; não é evidência de funcionamento.

Medição na mesma câmera/resolução 1920×1080, 90 frames de aquecimento e 240 amostras por estado: luzes off média 3,72 ms, mediana 3,48 ms, p95 5,10 ms; on média 3,34 ms, mediana 3,26 ms, p95 4,36 ms. São tempos `Time.unscaledDeltaTime` do Editor, sujeitos a ruído e ordem da amostra; não isolam CPU/GPU, não demonstram ganho e não equivalem ao FPS de um build. Dados em `frame-times.json`.

## Validação

| Requisito | Evidência atual |
| --- | --- |
| VILA-01 | 290 objetos originais e 550 hashes preservados; backup do estado editado |
| VILA-02 | Fonte aprovada pelo usuário; `after-source.png`, `after-overview.png`; jardins revisados pelo agente |
| VILA-03 | Duas famílias utilizáveis, apoios próprios; uma geração PixelLab e orçamento registrado |
| VILA-04 | Comparação de pixels em Play Mode; 14 luzes reais; ambiente equivalente |
| VILA-05 | Quatro testes do controlador e transição real After→Before com água; cena salva Before |
| VILA-06 | 493 caixas de circulação 2×2 livres, cinco sólidos com colisão na base, contato/afastamento e ordem frente/trás no jogador real |
| VILA-07 | Testes restritos à V2, hashes e tempos medidos; revisão final e percurso registrados abaixo |

Play Mode: **9/9 Village**, **7/7 FountainWater**, **7/7 AuroraGroundHierarchyTests**. Incluem carregamento da cena salva, referências, transições, materiais/Transforms originais, física 2D e iluminação real. RED inicial do controlador 4/4 ausente, RED inicial da integração 4/4 sem raiz; relatórios de desenvolvimento no ledger da etapa. Relatórios finais duráveis em `docs/evidence/village-dressing/tests-*.json`.

Percurso e revisão final: em conclusão. Não foram executadas regressões em mapas antigos nem a suíte integral, conforme pedido do usuário. Não houve build de plataforma; aceite com teclado físico não foi alegado.

## Capturas

As imagens Before/After são estados da composição nova; o backup/snapshot registra o estado anterior à etapa.

![Before da fonte](evidence/village-dressing/before-source.png)
![After aprovado da fonte](evidence/village-dressing/after-source.png)
![Visão geral After](evidence/village-dressing/after-overview.png)

## Para editar

Abra somente `PlazaTerrainV2Prototype`. Novos grupos: `Plaza/Environment/VillageDressing/{FloralBorders,Planters,FountainLamps}`. Mova as raízes dos objetos; `LowStoneBed` acompanha seu arbusto e `VillageLight` acompanha seu poste. Prefabs próprios em `Assets/Prefabs/Environment/VillageDressing`. Edite fora de Play Mode. As ligações Before/After ficam no componente da raiz VillageDressing; o mecanismo continua local ao protótipo.
