# Passagem da Praça para a Torre — plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Corrigir P1 do PR #22 com acesso jogável Praça → Torre após recuperar Música e posicionar o início da Praça entre Caio e a fonte.

**Architecture:** Reutilizar `MemoryGate`, `Door`/`SceneExit` e `SceneTravelSession`; a diferença é a configuração serializada das cenas. Um portão novo no sul da Praça usa `Memory_music`, enquanto o portão norte e a porta da Cafeteria conservam as rotas atuais. A Torre ganha um `SceneArrival.from_plaza`; o player da Praça muda apenas seu spawn padrão.

**Tech Stack:** Unity `6000.5.9f1`, URP 2D, Unity Test Framework, Unity CLI/Pipeline.

**Spec:** `docs/specs/sprint-06-tower.md` (S06-ENTRY), `docs/superpowers/specs/2026-11-25-plaza-tower-passage-design.md`, `docs/decisions/ADR-014-plaza-tower-passage.md`.

## Restrições globais

- Editar `.unity`, `.prefab` e `.asset` somente pelo Unity Editor ou ferramenta Unity suportada; preservar GUIDs e `.meta`.
- Preservar alterações locais do usuário, sobretudo `Packages/*`, `ProjectSettings/EditorBuildSettings.asset` e a imagem de evidência da Torre. Não modificar pacotes, pipeline nem configurações globais.
- C# e identificadores em inglês; diálogo e evidências em português. Física 2D.
- Não fazer push, merge ou publicação. Não afirmar validação visual/Play Mode sem executá-la e registrá-la.

## Arquivos e responsabilidades

- `Assets/Tests/EditMode/S06EntrySceneAuthoringTests.cs` (+ `.meta`): vínculos de gate/saída/chegada, spawn e integridade das cenas.
- `Assets/Tests/PlayMode/S06EntryFlowTests.cs` (+ `.meta`): bloqueio, abertura por Música, transição real e persistência.
- `Assets/Tests/PlayMode/Ui04SceneTests.cs`, `Ui05SceneTests.cs`, `CafeteriaJourneyTests.cs`: substituir apenas as buscas de `MemoryGate`/`SceneExit` que pressupõem um único portão/saída na Praça por seleção de `ClosedGate`/`GateExit`.
- `Assets/Scenes/PlazaTerrainV2Prototype.unity`: portão sul, `Door` para Torre, abertura controlada da borda e spawn padrão entre Caio/fonte.
- `Assets/Scenes/Tower.unity`: `SceneArrival.from_plaza` ligado ao player e a um marcador seguro na entrada sul.
- `Assets/ScriptableObjects/Investigation/Tower/PlazaTowerGateLocked.asset` (+ `.meta`): fala curta para o portão sul fechado, caso nenhum diálogo existente comunique corretamente a falta de Música.
- `docs/evidence/s06-entry-2026-11-25.md`: resultados observados, percurso, Console, lacunas e coordenadas finais.

## Foco da revisão

- Amizade recuperada sem Música: o portão sul continua fechado; PlayMode cobre a condição.
- Música recuperada por sessão de viagem: o portão sul abre após o retorno à Praça; PlayMode cobre a condição.
- Chegada na Torre não toca o gatilho da soleira: teste de transição observa permanência na Torre após o próximo FixedUpdate.
- Spawn padrão da Praça não sobrepõe colisores nem aciona saídas; EditMode inspeciona posição e PlayMode verifica ausência de transição.
- Rotas preexistentes Praça ↔ Cafeteria: teste de regressão existente roda com seleção explícita do portão norte.

---

### Task 1: Passagem sul, chegada à Torre e regressões

**Arquivos:** criar `S06EntrySceneAuthoringTests.cs`, `S06EntryFlowTests.cs` e seus `.meta`; modificar `Ui04SceneTests.cs`, `Ui05SceneTests.cs`, `CafeteriaJourneyTests.cs`, `PlazaTerrainV2Prototype.unity` e `Tower.unity`; criar o diálogo de bloqueio apenas se necessário.

**Interfaces:** consome `MemoryGate`, `SceneExit`, `SceneArrival`, `InvestigationState` e os nomes `ClosedGate`, `GateExit`, `TowerGate`, `TowerExit`. Produz testes que exigem o novo grafo de cenas sem alterar essas classes de runtime.

- [ ] Escrever testes EditMode em cenas abertas pelo Editor: Praça tem `TowerGate` vinculado a `Memory_music`, bloqueador, sprite fechado/aberto e diálogo válido; `TowerExit` é instância de `Door`, aponta a `Tower`, ao novo gate, fader, estado e `from_plaza`; `GateExit` continua em `Cafeteria`; Torre tem `SceneArrival` com `from_plaza`; spawn padrão da Praça fica entre Caio/fonte e distinto do marcador `from_cafe`; todos os componentes têm scripts presentes.
- [ ] Escrever testes PlayMode para: sem Música, inclusive com Amizade, o blocker permanece ativo e a saída não inicia fade; com Música restaurada após viagem da Cafeteria, o blocker desativa e a saída inicia fade para Torre; a chegada usa `from_plaza`, mantém pistas/memórias e não retorna automaticamente; início direto na Praça usa o spawn novo sem transição; o restante da borda sul bloqueia e a abertura só permite passagem com o portão aberto.
- [ ] Rodar somente `S06EntrySceneAuthoringTests` e `S06EntryFlowTests` no Editor e confirmar falhas por ausência de `TowerGate`/`TowerExit`/chegada, antes de editar cenas.
- [ ] Trocar nos três testes legados de Praça as buscas globais `One<MemoryGate>()` e `One<SceneExit>()` pelas instâncias nomeadas `ClosedGate` e `GateExit`; preservar as mesmas asserções de Amizade/Cafeteria.
- [ ] Salvar cursor do Console e verificar Editor pronto e fora de Play Mode; inspecionar com Unity Editor os colisores do sul, as distâncias do portão e o spawn proposto. Não sobrescrever alterações de cena que já estejam abertas e não salvas.
- [ ] No Editor, criar a passagem visual e física no eixo sul com o portão fechado/aberto, abrir somente a largura necessária na borda, posicionar `TowerExit` além do bloqueador e ligar suas referências. Mover o `PlazaPlayer` para posição caminhável entre Caio/fonte sem alterar `SceneArrival.from_cafe`.
- [ ] No Editor, criar o marcador seguro `from_plaza` dentro da Torre e ligá-lo a `SceneArrival`/player; salvar as duas cenas e o diálogo, se criado.
- [ ] Rodar `S06EntrySceneAuthoringTests` novamente e confirmar aprovação. Corrigir qualquer vínculo, colisão ou falha indicada antes de avançar.
- [ ] Executar `S06EntryFlowTests` em PlayMode; corrigir a configuração no Editor e rodar de novo até verde.
- [ ] Rodar os testes existentes de Praça↔Cafeteria, inclusive `S4FeCafeteriaFlowTests`, e confirmar que ambas as direções e o marcador `from_cafe` seguem válidos.

### Task 2: Verificação final e evidência

**Arquivos:** criar `docs/evidence/s06-entry-2026-11-25.md`; completar a documentação S06-ENTRY apenas com evidências observadas.

- [ ] Rodar suites EditMode e PlayMode completas pelo Editor aberto (Pipeline `run_tests`), guardar contagens e falhas; verificar scripts/referências ausentes e Console a partir do cursor salvo.
- [ ] Percorrer no Play Mode a Praça inicial, portão sul fechado, recuperação de Música na Cafeteria, retorno à Praça, abertura do portão e chegada à Torre. Conferir enquadramento, colisões, rotas caminháveis e permanência na Torre; registrar coordenadas finais e limitações.
- [ ] Revisar `git diff --check`, diff de arquivos da tarefa e status; preservar os arquivos já alterados pelo usuário. Registrar no documento as evidências, falhas e passos que não puderem ser executados. Não publicar nem marcar o requisito concluído sem a integração verificada.
