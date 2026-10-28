# BLD — Prédios nas bordas norte e nordeste (fase 3a)

Status: **aprovada pelo usuário em 2026-10-23** («Aprovo a spec da 3a»). A aprovação autoriza escrever o plano; não aprova o plano nem inicia a implementação.
Branch: `codex/aurora-large-map`. Depende de [aurora-ground-hierarchy](aurora-ground-hierarchy.md) (fase 2) e mantém [aurora-terrain-v2-expansion](aurora-terrain-v2-expansion.md) e [plaza-level-design-revision](plaza-level-design-revision.md).

## Intenção e sucesso

O usuário quer a praça mais próxima do «Guia de Preenchimento — Praça de Aurora». A fase 3 foi dividida em 3a (recorte e bordas com prédios), 3b (jardins e vegetação), 3c (mobiliário) e 3d (entrada sul). Esta spec cobre só a 3a: trocar as fileiras de árvores e as duas fachadas cinza por prédios recortados das pranchas existentes, com o comércio no nordeste e casas com a Cafeteria no norte.

Decisões do usuário: peças vêm de recortes das pranchas em `Assets/Art/Environment/Plaza/Source` (sem geração nem pack externo); abordagem A, com prédios a partir das lojas inteiras com telhado; bordas norte e nordeste. Sucesso é avaliado pelo usuário na Game View 16:9, em Before e After.

## Base verificada

- Prancha de estruturas `ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png` (1448×1086): telhados, chaminés, paredes, janelas, portas, arcos, balcões, estandartes, lanternas e, na última fileira, 5 lojas com toldo, cada uma com metade Before (degradada) e After (iluminada, com flores). A metade After tem franjas vermelhas e amarelas no alpha.
- Já recortadas, só no Before: `PlazaBoardedStorefrontBefore` (148×205 px, 48,5 PPU) e `PlazaShutteredStorefrontBefore` (176×204 px, 49 PPU); `LDRoofLeft/Middle/Right` (45 PPU). As PPUs dos assets atuais variam de 45 a 125.
- Fluxo de recorte existente: manifestos `docs/plaza-*-slices.json` (fonte, hash, retângulo, PPU, pivô, decisão, tratamento, revisão) e `AgentScripts/PlazaLevelDesignAssets.cs`.
- Cena `PlazaTerrainV2Prototype`: fachadas `WestStorefront` (15,5; 11) e `EastStorefront` (24,5; 11); fileira de 12 `NorthTree` em y=21,2 (x=−29 a 29); `ClosedGate` em (0; 22,15) com gradis de x −12,6 a 12,6; coluna de `EastTree` em x=30; muros do jardim a noroeste.
- As peças são desenhadas de frente (fachada voltada para o sul). Não há arte de prédio visto de lado.

## Requisitos e critérios de aceite

### BLD-01 — Recorte e importação

- Peças: as 5 lojas com toldo (pares Before/After), módulos de telhado de duas águas (esquerda, meio, direita) e chaminé nos dois estados, placa de loja, lanterna de parede e estandarte nos dois estados. Janelas com floreira só se forem necessárias para variar os prédios.
- Retângulos propostos por ilhas de alpha numa região indicada da prancha; uma prancha de contato com as propostas é aprovada pelo usuário antes de qualquer recorte entrar no projeto.
- Manifesto novo `docs/plaza-buildings-slices.json`, no formato dos manifestos existentes, com a decisão de cada peça.
- Importação: **PPU única de 48,5 para todas as peças desta prancha**, Point, sem mipmaps, sem compressão, pivô no centro da base.
- PNGs de origem e derivados existentes não mudam; os recortes antigos permanecem sem uso nesta fase.

Aceite: teste confere PPU, filtro, compressão e pivô de cada derivado; pares Before/After têm mesma largura de mundo e mesmo pivô; o usuário aprovou a prancha de contato.

### BLD-02 — Tratamento de franjas

- Só nos derivados: zerar o alpha de pixels abaixo de um limiar medido nas peças (no máximo 64) e registrado no manifesto, com a quantidade de pixels alterados.
- Capturas antes e depois sobre branco, preto e o chão da praça para cada peça tratada.
- Peça que continuar com halo visível fica fora e é registrada como faltante.

Aceite: teste confirma que nenhum pixel do derivado tem alpha entre 1 e o limiar registrado; capturas registradas nas evidências.

### BLD-03 — Prédios como prefabs

- Cada variante de prédio é um prefab em `Assets/Prefabs/Buildings/` com loja, telhado e complemento como filhos; a cena só instancia e posiciona.
- `WorldDepthOrder` com o pé na base: o player passa atrás do telhado e na frente da fachada.
- `BoxCollider2D` só na faixa da base (cerca de 1 unidade de altura; largura do prédio menos 0,2). Telhado e complementos sem collider.
- Vizinhos não repetem a mesma combinação de loja, telhado e complemento.

Aceite: teste confere que cada prédio tem um único collider, na base, e que um ponto na altura do telhado não colide; prefabs sem referências ausentes.

### BLD-04 — Comércio no nordeste

- 5 lojas voltadas para o sul, base em y≈11, entre x≈12 e x≈29,5, com centros aproximados em x≈13,5 / 17 / 20,5 / 24 / 27,5. As lojas têm até cerca de 3,6 unidades de largura; o espaçamento final segue as larguras reais medidas no recorte, sem sobrepor prédios (vão mínimo de 0,1).
- A loja do meio fica na ponta do caminho do comércio (20; 8).
- Saem `WestStorefront`, `EastStorefront` (com seus colliders), os volumes das duas fachadas cinza `WestHouseVolume` e `EastHouseVolume` em `Environment/Landscape`, e `EastTree41`, `EastTree43`.

Aceite: teste confere as 5 instâncias, sem sobreposição e dentro do mapa, os objetos removidos ausentes e a ponta do caminho a no máximo 3,5 unidades da base da loja do meio.

### BLD-05 — Casas e Cafeteria no norte

- 3 prédios de cada lado do portão, base em y≈16,8: casas em x≈−4,5 / −8 / −11,5; Cafeteria em x≈4,5 (colada à saída bloqueada, com placa de loja) e casas em x≈8 / 11,5. Mesma regra de espaçamento do comércio (larguras reais, sem sobreposição); a borda interna dos dois prédios junto ao portão fica a pelo menos 3 unidades de x=0 (com loja de 3,6 de largura, o centro passa para |x|≈4,9; os outros se deslocam junto).
- Saem as `NorthTree` cobertas pelos prédios (`NorthTree8`, `NorthTree10`, `NorthTree12`, `NorthTree14`, em x=±9 e ±13) e os gradis cobertos (`Fence_±4.2` a `Fence_±12.6`); ficam o `ClosedGate`, `Fence_-2.1`, `Fence_2.1` e as outras 8 `NorthTree` (|x| ≥ 17), que são escopo da 3b. Correção de fato feita ao escrever o plano: a fileira tem 12 árvores em y=21,2, não 7.
- A Cafeteria é só fachada: sem interior, abertura ou desbloqueio.

Aceite: teste confere as 6 instâncias e a da Cafeteria identificada; topo dos prédios dentro do mapa (y ≤ 24); eixo norte livre até (0; 21).

### BLD-06 — Estados, preservação e evidências

- Manifesto de pares Before/After dos prédios e auxiliar autocontido em `AgentScripts/` com `Build()`, `Present(state)` e `Validate(state)`. Depois de qualquer `AuroraTerrainV2World.Paint(state)`, rodar também `AuroraGroundHierarchy.Tint(state)` e o `Present(state)` dos prédios. Cena salva em Before; sem troca em runtime nesta fase.
- Preservar player, câmera, perímetro, HUD, spawn (0; −18), portão, chão da fase 2 e rotas LD01 com caixa livre 2×2 amostrada a cada 0,5 unidade.
- Sem mudança de PPU de outros assets, de pixel perfect, de câmera, de pacotes ou de ProjectSettings.
- Etapas: (1) prancha de contato aprovada; (2) recorte, tratamento e prefabs; (3) posicionamento e capturas 16:9 do norte, do comércio NE e da visão geral, em Before e After, aprovadas pelo usuário; (4) regressão e evidências.

Aceite: testes novos e existentes passam; cena salva e reaberta em Before; evidências em `docs/aurora-buildings-3a-evidence.md`.

## Riscos

- Lojas grandes podem exigir limiar de franja diferente por peça; o manifesto registra cada um.
- A escala de 48,5 PPU vem da loja já aprovada; se a porta parecer desproporcional ao player na captura, a escala volta ao usuário antes do posicionamento final.
- Cinco modelos de loja para 11 prédios podem parecer repetidos; a variação de telhado e complemento reduz isso, mas o aceite é visual.
- As suítes visuais com teclado virtual só rodam num Editor com janela (achado da fase 2).

## Fora desta fase

Coluna de árvores a leste e jardins (3b); mobiliário da praça e mesas da Cafeteria (3c); entrada sul (3d); interiores; abertura da Cafeteria; memória, diálogo e portão funcional; geração de imagens; packs externos; commit, push e merge sem autorização.

## Decisão de encaixe aprovada em 2026-10-26

O usuário escolheu mover a fileira norte para y≈16,8, mantendo 48,5 PPU e telhados. A altura dos pares de fachada + telhado mede 6,247–7,072 unidades; a base anterior em 19,5 ultrapassava y=24. A faixa de teste da base norte passa a [16,55; 17,05]. Os demais critérios de BLD-05 permanecem. Evidência dimensional: docs/evidence/buildings-3a/north-height-conflict.json e .png.


Correção de identificação verificada no Editor em 2026-10-26: as duas fachadas cinza descritas na intenção também incluem os volumes WestHouseVolume/EastHouseVolume. Os nomes WestStorefront/EastStorefront identificavam apenas os sprites de loja antigos. A remoção dos volumes implementa a substituição já aprovada, sem ampliar para os móveis e recipientes vizinhos.


## Registro de execução — 2026-10-26

42 derivados, sete variantes de prefab e onze instâncias implementadas pelo Editor. O usuário aprovou as seis capturas Before/After (norte, comércio e visão geral) nesta sessão. Testes e limitações estão em docs/aurora-buildings-3a-evidence.md; decisão consolidada na ADR-006. A revisão independente terminou sem achados críticos ou importantes. O percurso V2 corrigido passou 47/47 pontos; uma nova execução integral ficou sem relatório final e permanece por repetir; não marca o backlog de gameplay como concluído.
