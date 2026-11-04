# Painel de apresentação da V2 — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Alternar a apresentação da V2 na Scene com dois botões, sem duplicar/reconstruir mapa.

**Architecture:** EditorWindow UI Toolkit aciona serviço Editor `PlazaPresentation.Apply(Scene,bool after)`. Configuração JSON em Assets/Editor registra pares aprovados e tints; bindings explícitos dos controladores existentes têm prioridade. O serviço prepara/valida todas as trocas antes de aplicar, registra Undo e atualiza os controladores. Nenhum componente runtime novo.

**Tech Stack:** Unity 6000.5.9f1, UnityEditor/UI Toolkit/Tilemap, bibliotecas existentes.

**Spec:** docs/superpowers/specs/2026-10-27-plaza-presentation-panel-design.md — aprovada «adicione».

## Global Constraints

- Somente V2 em Edit Mode; preservar posições, células, cores personalizadas, física, Elias e câmera.
- Sem reconstrução de layout, duplicação do mapa, autosave ou abertura de outras cenas.
- Sem pacote/imagem/crédito/commit/push/merge e sem regressão em mapas antigos.
- Worktree isolado atual codex/aurora-large-map; preservar stage e alterações anteriores.

## Review Focus

- Edição/adição de células e cores personalizadas sobrevive à ida/volta.
- Objetos duplicados com pares inequívocos alternam; peças sem par não desaparecem.
- Undo não desfaz posições editadas entre trocas e restaura luzes/água junto da arte.
- Estado inválido/pareado ausente falha antes de qualquer troca parcial.
- Recompilação/reabertura da janela conserva alvo V2, callbacks e estado exibido, sem trocar cena.

### Task 1 — Contrato e baseline (PAINEL-02..06)

- [ ] Registrar backup/hash da cena e transformações/componentes protegidos em `docs/evidence/presentation-panel`.
- [ ] Criar `Assets/Tests/EditMode/PlazaPresentationTests.cs`: cópias via OpenPreviewScene da V2; testar roundtrip/células/cores/matrix/flags/novas posições, duplicação de banco, Undo/Redo e rejeição atômica de contexto inválido. Descobrir serviço por reflexão para RED sem dependência circular de assembly Editor.
- [ ] Executar filtro PlazaPresentationTests em modo editor. Expected: falha pela ausência do serviço, não compilação.

### Task 2 — Serviço, configuração e janela (PAINEL-01..05)

- [ ] Criar `Assets/Editor/Aurora/PlazaPresentationPairs.json` com pares aprovados de objetos/prédios/arbusto e tints, sem copiar imagens. Gerador de configuração fora de Assets, somente lê manifestos existentes.
- [ ] Criar `Assets/Editor/Aurora/PlazaPresentation.cs`: FindOpenScene/GetState/Apply(Scene,bool); preflight, binding por renderer, pares genéricos inequívocos, troca de células presentes sem perder matrix/flags/cor personalizada, Undo atômico e refresh dos controladores.
- [ ] Criar `Assets/Editor/Aurora/PlazaPresentationWindow.cs`, menu Aurora/Mapa/Before e After, CreateGUI com botões e estado, disabled em Play/sem V2; erros úteis no painel, sem autosave.
- [ ] Executar os testes filtrados. Expected: todos passam sem tocar a cena aberta nem arquivos de mapas antigos.

### Task 3 — Conferência e entrega (PAINEL-01/06)

- [ ] Abrir a janela no Unity, conferir botões Before/After reais e capturar Scene nos estados; restaurar estado inicial. Validar baseline/posições/Elias/câmera e Console sem erros novos.
- [ ] Uma revisão independente somente do escopo alterado; resolver achados importantes.
- [ ] Atualizar evidências/handoff e deixar janela aberta, fora de Play, sem salvar alterações visuais automaticamente.
