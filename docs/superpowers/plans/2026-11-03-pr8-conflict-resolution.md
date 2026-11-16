# PR 8 — Plano de resolução dos conflitos com development

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Conciliar development na branch codex/aurora-large-map, mantendo a interface atual do PR 8 conforme decisão do usuário nesta sessão.

**Architecture:** Preservar HUD/layout do PR 8, carta + bilhete + fotografia como três pistas e as saídas próprias de cada cena. Conciliar contratos de conteúdo e código de development sem substituir a apresentação aprovada pelo cartão de memória. A resolução é local; push e merge do PR no GitHub não estão autorizados nesta tarefa.

**Tech Stack:** Unity 6000.5.9f1, C#, uGUI, Git e Git LFS existentes.

**Spec:** docs/superpowers/specs/2026-11-01-plaza-narrative-assets-design.md; docs/specs/aurora-narrative-integration.md; decisão do usuário nesta sessão: “Manter a interface atual do PR 8”.

## Global Constraints

- Não executar Test Runner, Play Mode, build ou playtest; o usuário fará a validação no próprio Unity.
- Preservar alterações locais de .vscode/settings.json, Packages/manifest.json e Packages/packages-lock.json e o stage preexistente (vazio na inspeção).
- Sem atualização de Editor, pacotes ou renderização; sem YAML inventado manualmente. Selecionar versões completas de assets existentes pelo Git; se necessária autoria adicional, usar o Editor.
- Não alterar a apresentação Before/After por causa do achado anterior: o usuário informou que o percurso ocorreu bem; essa correção não integra o pedido de conflitos.
- Registrar que o playtest aprovado precede esta integração, sem tratá-lo como validação da resolução.

## Review Focus

- Conteúdo mantém as três pistas e não reverte para os dois requisitos de development.
- HUD atual mantém suas referências: InvestigationHudView e meta não podem desaparecer durante a conciliação.
- Campos OpeningFragment/ReconstructedText/MemoryFragment exigidos pelos consumidores de development permanecem disponíveis.
- PracaTeste continua com portão sul; V2 continua com portão norte e mapa preservado.
- Nenhuma alteração local de configuração entra acidentalmente na resolução ou no stage.

### Task 1: Conciliar código e assets existentes

**Files:** Assets/Scripts/Investigation/{ClueData,MemoryData,InvestigationHudView}.cs e metas; Assets/ScriptableObjects/Investigation/{Clue_fragment,Clue_note,Clue_photo,Memory_friendship}.asset; Assets/Scenes/PracaTeste.unity; Assets/Tests/PlayMode/InvestigationFlowTests.cs; README.md; docs/decisions/README.md. Revisar também as conciliações automáticas, sobretudo InvestigationObjective.cs e scripts de autoria.

**Interfaces:** Manter MemoryFragment e ReconstructedText; acrescentar/preservar OpeningFragment e parâmetros opcionais compatíveis em Initialize. MemoryPickup mantém a configuração opcional de ClueManager/ClueData. InvestigationHudView continua sendo o apresentador do PR 8.

- [x] Guardar cópia e hashes das alterações locais fora do repositório.
- [x] Iniciar integração local de origin/development com --no-commit, sem autostash.
- [x] Conciliar classes de conteúdo preservando os consumidores de ambos os lados.
- [x] Selecionar assets de conteúdo e PracaTeste do PR 8 para conservar três pistas e HUD; preservar os scripts/metas necessários.
- [x] Revisar mudanças automáticas para impedir que scripts de autoria reintroduzam o cartão nas cenas que devem manter o HUD; conservar mudanças independentes compatíveis.
- [x] Conciliar testes existentes e documentação com a decisão, sem executar testes.

### Task 2: Conferência estática e entrega

**Files:** docs/sprints/pr-08-conflict-resolution.md e arquivos resolvidos da Task 1.

**Interfaces:** Registro com revisões integradas, decisão de UI, lista de arquivos e roteiro humano posterior à resolução.

- [x] Conferir ausência de arquivos não resolvidos e marcadores de conflito, diff --check e consistência estática das referências tocadas; não declarar compilação ou runtime validados.
- [x] Comparar hashes das configurações locais e conferir o stage, excluindo mudanças preexistentes.
- [x] Registrar evidências e limitações, incluindo o playtest pré-integração informado pelo usuário.
- [x] Entregar resolução preparada para revisão; sem commit/push ou merge remoto automático.

## Auto-revisão

O plano cobre os conflitos identificados em 3fef6b6 (development) contra e6fd7af (PR 8), preserva os IDs e referências do fluxo já aprovado e separa conferência estática de testes do usuário. A atualização de UI01/S02 deve registrar a decisão desta sessão para as cenas afetadas, sem apagar o histórico das entregas anteriores.
