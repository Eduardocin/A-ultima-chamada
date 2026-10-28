# Aurora Fountain Water Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement task-by-task. User approved the spec and inline execution without another plan approval pause.

**Goal:** Integrar os respingos maiores e a água descendente à fonte After da praça, mantendo Before sem efeitos.

**Architecture:** `FountainWaterEffect` acompanha o sprite da fonte por referências explícitas, controla o grupo visual e sincroniza sua profundidade por `SortingGroup`. Prefab visual, três shaders e três materiais próprios, sem dependência do spike. Auxiliar de Editor preserva a cena não salva, integra e valida.

**Tech Stack:** Unity 6000.5.9f1, URP 2D 17.6.0, ParticleSystem, SortingGroup e Test Framework existentes.

**Spec:** `docs/specs/aurora-fountain-water.md`, aprovada pelo usuário nesta sessão, incluindo execução do plano derivado sem nova pausa.

## Global Constraints

- Apenas `Assets/Scenes/PlazaTerrainV2Prototype.unity`, salva em Before; efeitos somente no sprite After.
- Gotas 0,07–0,13 unidade; anéis 1,6x; quatro filetes e taxas preservadas.
- Preservar arte, PPU, material-base, física, câmera, player, HUD, chão, prédios, configurações e pacotes.
- Cenas/prefabs/materiais editados pelo Editor. Backup pelo Editor da cena dirty antes de salvar a integração.
- Sem assets de produção referenciando `Assets/Experiments/`; sem push/PR/merge.

## Review Focus

1. Before ou sprite desconhecido não pode deixar partículas vivas: teste de reversão e referências ausentes na Task 1.
2. Desabilitar o controlador deve ocultar efeitos e liberar o agrupamento: teste na Task 1.
3. Ordenação da água não pode atravessar a faixa de profundidade do player: grupo acompanha fonte, ordenação interna explícita, teste na Task 1 e captura na Task 3.
4. `PaintObjects` e validação existentes não podem contar overlays como fontes adicionais: corrigir seleção e verificar restauração na Task 2.
5. Migração não pode carregar câmera/rótulos/material-base do experimento: dependências e snapshot de preservação na Task 2.

### Task 1: Controle local de apresentação

**Files:** create `Assets/Scripts/World/FountainWaterEffect.cs`, `Assets/Tests/PlayMode/FountainWaterEffectTests.cs` (+ metas).

**Interfaces:** `public void RefreshPresentation()`; campos serializados `sourceRenderer`, `afterSprite`, `sortingGroup`, `visualsRoot`, `overlayRenderers` (2) e `particles` (3). Componente no mesmo objeto do renderer principal, ExecuteAlways, LateUpdate após WorldDepthOrder. Sem buscas globais.

- [ ] Escrever quatro testes: Before oculta/para; After emite e Before limpa; sprite desconhecido/referência ausente/componente desabilitado falham fechado; SortingGroup acompanha a fonte e preserva a ordem interna. Fixture descobre o tipo por nome para observar ausência real antes de existir a implementação.
- [ ] Importar e executar a classe no Editor GUI. Esperado: falhas pela ausência do componente, não erro de compilação.
- [ ] Implementar o controle mínimo: referência After define visibilidade; parar/limpar ao ocultar; emitir em runtime; overlays sempre usam o After; grupo no sorting da fonte e filhos em offsets 1/2/3. Não alterar renderer-base nem colliders.
- [ ] Recompilar e executar. Esperado: 4/4.

### Task 2: Assets e integração na cena

**Files:** create `AgentScripts/FountainWaterIntegration.cs`, `Assets/Shaders/FountainWater/{WaterShimmer,FallingWater,WaterDrop}.shader`, `Assets/Materials/FountainWater/*.mat`, `Assets/Prefabs/Environment/FountainWaterEffects.prefab`, `Assets/Tests/PlayMode/FountainWaterIntegrationTests.cs`; modify cena, `AgentScripts/AuroraTerrainV2World.cs`, helper de apresentação em `AuroraTerrainV2VisualTests.cs`.

**Interfaces:** auxiliar autocontido `Backup()`, `Integrate()`, `Validate(string state)` e `Capture(...)`; camada visual `WaterEffects` filha de `Plaza/Environment/CentralFountain`. Produção usa sprite After existente e materiais próprios.

- [ ] Backup da cena dirty pelo Editor, snapshot de objetos/transformações/componentes e hashes de arquivos protegidos.
- [ ] Escrever testes da cena salva: bindings/Before/dependências; After com respingos maiores e retorno Before; nenhuma física ou material-base alterado. Rodar antes da integração: esperado falhar pela ausência dos bindings.
- [ ] Copiar shaders com nomes de produção e materiais referenciando esses shaders. Construir prefab visual com os dois overlays e três emissores do spike, sem câmera, rótulos ou sprite-base. Editar somente pelo Editor.
- [ ] Instanciar sob a fonte e ligar campos explicitamente; salvar Before, preservando alterações não relacionadas. Validar snapshot fora da nova apresentação e fonte original.
- [ ] Atualizar Paint/validação e helper de teste para ignorar overlays na contagem de fontes e chamar RefreshPresentation. Não alterar os critérios de quantidade de objetos.
- [ ] Rodar testes de integração, controlador, prédio/chão/rotas e restauração. Esperado: todos os selecionados passam; registrar números reais.

### Task 3: Comparação contextual, regressão e evidências

**Files:** create `docs/aurora-fountain-water-evidence.md`, evidências em `docs/evidence/fountain-water/`, ADR e atualização do handoff.

- [ ] Apresentar After com chão e prédios correspondentes, testar em Play Mode e gravar em contexto e detalhe; confirmar frames avançando, respingos maiores, profundidade e ausência de erros novos.
- [ ] Retornar à cena salva em Before e validar fonte/efeitos. Executar EditMode completa e regressão PlayMode apropriada, com relatório final; não contar execuções sem resultado.
- [ ] Registrar requisitos, preservação, referências, capturas e limitações; revisão independente da alteração inteira e um passe de correções importantes, se houver.
- [ ] Manter branch/worktree e alterações locais; sem integração Git externa. Commits somente se autorizados separadamente.

## Self-review

WATER-01/02/03 cobertos pelas Tasks 1/2; WATER-04/05/06 por assets, grupo, dependências e snapshot; WATER-07 pela Task 3. Interfaces têm os mesmos nomes em testes e auxiliar. Tamanho exato dos respingos foi uma escolha do agente aprovada na revisão da spec.
