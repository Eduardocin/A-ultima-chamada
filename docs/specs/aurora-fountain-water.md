# Água animada integrada à praça

Data: 2026-10-26. Status: **aprovada pelo usuário nesta sessão, com execução autorizada sem outra pausa de aprovação do plano**, derivada do pedido do usuário de aumentar os respingos e adicionar o efeito ao cenário.

## Intenção e abordagem

Levar o efeito Unity já experimentado à fonte de `Assets/Scenes/PlazaTerrainV2Prototype.unity`, com respingos mais legíveis. Manter os quatro filetes, brilho na água e respingos no recebimento. O GIF continua sendo somente demonstração; não serão gerados novos desenhos ou animações externas.

Uma única abordagem é necessária: promover shaders, materiais e emissores para assets próprios da praça e acrescentar uma apresentação local da fonte, com referências explícitas. O experimento permanece separado para comparação.

## Requisitos e aceite

- **WATER-01 — Respingos maiores:** gotas entre 0,07 e 0,13 unidade (dobro da versão anterior) e anéis de impacto com escala 1,6. Manter as taxas dos emissores e os quatro filetes. Aceite visual na escala da câmera de jogo e em detalhe.
- **WATER-02 — Somente After:** a água animada aparece quando a fonte usa seu sprite After existente. Before e qualquer outro sprite mantêm os efeitos ocultos e os emissores parados. A cena é salva em Before. Verificar Before→After→Before em Play Mode.
- **WATER-03 — Apresentação local:** componente `UltimaChamada.World.FountainWaterEffect` com referências serializadas à fonte, sprite After, grupo visual e emissores. Acompanha a apresentação no Editor e em runtime; não implementa memória, progressão ou um estado global de partida.
- **WATER-04 — Composição e profundidade:** overlays e partículas acompanham a posição e a ordenação da fonte, com agrupamento de renderização local para respeitar a passagem do player pela frente e por trás. Sem collider novo; manter o sprite, material-base e footprint físico da fonte.
- **WATER-05 — Independência do spike:** shaders, materiais e prefab próprios, sem referências de produção a `Assets/Experiments/`. Referências ausentes e erros de compilação/Console impedem concluir a integração.
- **WATER-06 — Preservação:** não alterar pixels/metas de arte existente, PPU, câmera, movimento, HUD, perímetro, cores do chão, prédios, pacotes ou configurações globais. Fazer backup pelo Editor das alterações não salvas antes de salvar a cena com a integração; preservar essas alterações.
- **WATER-07 — Evidências:** testes das transições e desativação dos emissores, validação das referências e dependências, regressão de prédios/chão/rotas e comparação em movimento dentro da praça. Não declarar uma suíte integral aprovada sem relatório final.

## Fora do escopo

Estado After controlado por memória, áudio, alterações no Before, mudanças na fonte desenhada, geração de imagens, PixelLab, interiores e desbloqueios. Sem push, PR ou merge.

## Decisões de execução propostas

O tamanho exato dos respingos é uma escolha inicial do agente para tornar o pedido concreto, a revisar visualmente. A ativação segue o sprite da própria fonte porque o projeto ainda não tem um sistema de transformação de gameplay. O agrupamento de renderização e os assets próprios evitam levar dependências da cena de comparação ao cenário.
