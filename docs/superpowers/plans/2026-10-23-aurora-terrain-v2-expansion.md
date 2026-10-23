# Aurora Terrain v2 — expansão Implementation Plan

> **For agentic workers:** executar nativamente com superpowers:executing-plans; uma revisão independente final. Não redistribuir implementação nem mudar de checkout.

**Goal:** aplicar o terreno modular aprovado à cópia inteira da praça, adiando vegetação com recortes ruins.
**Architecture:** manifesto de sete canteiros e trilhas; autoria pelo Editor em Tilemaps V2; estados apresentados por auxiliares de Editor sem dependência runtime. Componentes de gameplay e origem preservados.
**Tech Stack:** Unity 6000.5.9f1, URP 2D, Tilemap, física 2D e Pipeline existentes.
**Spec:** docs/specs/aurora-terrain-v2-expansion.md, aprovada pela instrução atual do usuário.

## Global Constraints

64×48, origem (-32,-24), célula 1, câmera 7,5, velocidade 5. Corredores 2×2 a cada 0,5 unidade. Before/After sem alteração geométrica. Fonte (0,0), árvore (-21,11), fachadas (15.5,11)/(24.5,11), spawn (0,-18), saída (0,21). Somente Shrub_00; demais arbustos V2/hedges adiados. Sem alterações na origem, controles, pacotes ou render pipeline.

## Arquivos

AgentScripts/AuroraTerrainV2World.cs: manifesto, autoria e apresentação; AgentScripts/AuroraTerrainV2WorldValidation.cs: cena/rotas/guardas/estados; AgentScripts/AuroraTerrainV2WorldPlaytest.cs: percurso/capturas; Assets/Tests/PlayMode/AuroraTerrainV2IntegrationTests.cs: contrato real da cena salva; docs/aurora-terrain-v2-world-layout.json: dados de autoria; Assets/Scenes/PlazaTerrainV2Prototype.unity: cópia revisada; docs/evidence/aurora-terrain-v2/world e relatório/ADR: evidência e decisões.

## Task 1 — Terreno e seleção (FULL-01..04)

- [x] Registrar backup/hash da cópia e origem/stage; escrever testes de cobertura, sete componentes verdes, centro pavimentado e rejeição de vegetação ruim. Executar RED sobre a amostra.
- [x] Definir sete formas recortadas e remover células que invadam trajetos. Reaproveitar Tiles revisados; declarar seleção/rejeições no manifesto.
- [x] Aplicar regiões em ordem fonte → NW → NE → sul/SW → SE/bordas, capturando e inspecionando cada passagem. Desabilitar somente renderers de terreno anteriores; retirar da cópia arbustos/hedges soltos com seus colliders. Preservar demais objetos e componentes protegidos. Não salvar operação inválida.
- [x] Executar testes novos até GREEN; verificar escala/continuidade em contexto e fonte sem disco verde/anel de arbustos.

## Task 2 — Integração e entrega (FULL-04..06)

- [x] Correção pedida durante a execução: teste RED para fonte e 65 árvores ainda em Before; conectar pares After existentes na apresentação. Importar cópias de bytes da fonte/árvore maior com PPU/pivô próprios, sem alterar originais ou Transforms. Confirmar troca/reversão real e refazer capturas.
- [x] Validar máscaras, referências, importadores, colisões, componentes protegidos, reaplicação equivalente e recusa de dados divergentes/cena suja. Comparar estados reais sem salvar mutações.
- [x] Percorrer regiões em Play Mode, capturar Before/After, conferir avanço de frames e Game View; salvar/reabrir e verificar persistência/Console/restauração de opções.
- [x] Executar suítes afetadas e regressão existente pelo Editor, arquivar resultados concluídos e hashes. Contagem positiva e zero falhas introduzidas.
- [x] Uma revisão independente final; corrigir achados materiais numa passagem com RED→GREEN. Atualizar evidências, README e ADR; deixar a cópia limpa em Before. Não concluir sprint nem publicar.

Review Focus: distinguir terreno visível de camadas históricas ocultas; detectar verde central residual, colliders invisíveis de vegetação removida, pares rejeitados ativos, canteiros fragmentados por recorte de rota, geometria diferente ao alternar estados e guardas que sobrescrevam edições do usuário.

## Task 3 — Branch distinta (autorização posterior do usuário)

- [ ] Após revisão final, inspecionar alterações acumuladas da praça e dependências; excluir caches, logs e artefatos temporários. Confirmar stage original vazio e integridade de assets/metas.
- [ ] Criar `codex/aurora-terrain-v2` sem alterar os arquivos; registrar os arquivos pertinentes, incluindo os protótipos anteriores de que a cena depende. Usar Git LFS já configurado para imagens.
- [ ] Enviar somente a nova branch para origin, verificar SHA remoto/upstream e relatar link/commit. Não fazer merge nem criar PR sem solicitação.

