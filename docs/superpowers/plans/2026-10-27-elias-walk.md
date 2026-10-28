# Elias no mapa — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Colocar a caminhada aprovada de Elias no player existente da PlazaTerrainV2Prototype.

**Architecture:** Um SpriteWalkAnimator apresenta sprites a partir do deslocamento do Rigidbody2D existente, sem controlar movimento. Referências serializadas explícitas para corpo, renderer e quatro conjuntos de idle/caminhada. PNGs derivados novos e overrides somente na cena V2, aplicados pelo Editor.

**Tech Stack:** Unity 6000.5.9f1, URP 2D, C#, Unity Test Framework e Pipeline já instalados.

**Spec:** docs/superpowers/specs/2026-10-27-elias-walk-design.md (aprovada: «Pode por no mapa»).

## Global Constraints

- Somente Assets/Scenes/PlazaTerrainV2Prototype.unity; não abrir mapas antigos para regressão.
- Preservar velocidade 5, collider, controles, câmera, posições do usuário e Before/After do cenário.
- 4 quadros por direção, sem espelhamento; equivalente a 8 quadros/s a 5 unidades/s; idle mantém última direção.
- Novos PNGs e metas pelo Editor; não alterar prancha/metas originais nem prefab compartilhado.
- Nenhuma geração adicional, commit/push/merge ou atualização de pacote/configuração global.
- Reutilizar o worktree isolado atual codex/aurora-large-map; preservar stage e alterações anteriores.

## Review Focus

- Empate diagonal conserva o eixo anterior sem inverter acessórios; testar ida diagonal depois de lateral.
- Encostar na parede para o deslocamento e a caminhada; testar contato sustentado e afastamento.
- Desabilitar/reabilitar o objeto não transforma intervalo parado em salto de animação; testar reset do estado de apresentação.
- Idle/caminhada usam desenhos ligeiramente diferentes: observar troca no Editor e alinhamento visual dos pés.
- Referências e câmera permanecem ligadas ao mesmo player; comparar snapshot antes/depois e Console.

### Task 1: Fixar contrato no teste e preservar baseline (ELIAS-01/02/06)

**Files:** Create Assets/Tests/PlayMode/EliasWalkTests.cs; AgentScripts/EliasWalkIntegration.cs; docs/evidence/elias-walk-integration/baseline.json.

- [x] Registrar cena limpa, transforms, referências, configurações do player e hashes dos arquivos protegidos; cópia de segurança da cena fora de Assets.
- [x] Escrever três testes PlayMode: quatro direções/quadros/idle; empate diagonal e reativação; bloqueio real em parede e retomada. Carregar só a V2 em física local.
- [x] Executar filtro EliasWalkTests e registrar RED por ausência de SpriteWalkAnimator no player. Expected: testes falham pela integração ausente, sem erro de compilação.

### Task 2: Arte, apresentação e integração (ELIAS-01/02/03/05/06)

**Files:** Create Assets/Scripts/Player/SpriteWalkAnimator.cs; Assets/Art/Characters/Elias/GeneratedWalk/{Down,Left,Right,Up}-{Idle,01,02,03,04}.png; AgentScripts/EliasWalkIntegration.cs; modify somente Assets/Scenes/PlazaTerrainV2Prototype.unity.

**Interfaces:** SpriteWalkAnimator contém enum FacingDirection, propriedades Facing/IsWalking/FrameIndex e referências privadas serializadas body/targetRenderer/down/left/right/up. Conjuntos DirectionSprites contêm idle e walk[4]. Animator observa body.position em FixedUpdate, acumula distância ×1.6 e apresenta em LateUpdate; não escreve no corpo. Direção pelo eixo predominante, empate conserva o eixo anterior. OnEnable reinicia amostragem sem animar intervalo desabilitado.

- [x] Implementar o componente mínimo para o contrato; copiar literalmente 20 PNGs nativos (idle=index0, passos=1–4), registrar proveniência/hashes sem redesenho.
- [x] Pelo Editor: conferir capacidades de editar pivô; import Single/Point/256PPU/sem compressão com perda e pivô consistente nos pés. Abort se capacidade ausente. Guardar resultados de import.
- [x] Adicionar componente e configurar referências no player existente da V2 com Undo e overrides de prefab; renderer Simple. Preservar IDs, material, câmera, física e prefab compartilhado.
- [x] Executar EliasWalkTests. Expected: 3 passam com movimento real, sprites válidos e sem flip; corrigir causas antes de continuar.

### Task 3: Conferência em movimento, revisão e entrega (ELIAS-03/04/06)

**Files:** AgentScripts/EliasWalkCapture.cs; docs/evidence/elias-walk-integration/*; docs/elias-walk-evidence.md; handoff e ledger desta tarefa.

- [x] Confirmar V2 ativa antes de Play, autotick e frameCount avançando; observar/capturar caminhada nas quatro direções, paradas e obstáculos. Capturas somente de quadros reais em Play; câmera temporária de detalhe pode ser usada sem salvar mudanças.
- [x] Conferir Console, referências ausentes, baseline do cenário e hashes protegidos. Expected: sem erros novos, terreno/cenário/física/câmera/controles preservados.
- [x] Uma revisão independente do escopo alterado e evidências; corrigir achados importantes. Não revisar/regredir mapas antigos.
- [x] Salvar V2 em Before, fora de Play, e registrar testes/limitações. Entregar com captura e sem commit.
