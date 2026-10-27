# Passagem — branch `codex/aurora-large-map`

Data: 2026-10-26. Para continuar o trabalho em outro agente (Codex). Leia também `AGENTS.md`: as regras de spec, aprovação, Git e Unity valem aqui.

## Onde está tudo

| Item | Local |
|---|---|
| Branch | `codex/aurora-large-map`, criada a partir de `codex/aurora-terrain-v2` (255e2f0). **Só local, sem push.** |
| Commits desta branch | `7c1ff92` fase 2 (hierarquia do chão, completa) · `6b0d0b8` fase 3a em andamento (WIP) |
| Pasta de trabalho (worktree) | `C:\Users\Eduar\OneDrive\Documentos\GitHub\A ultima chamada\.claude\worktrees\large-map-sprites-unity-3be9be` |
| Checkout principal | `C:\Users\Eduar\OneDrive\Documentos\GitHub\A ultima chamada`, em `codex/aurora-terrain-v2`, **sem** estas mudanças e com mudanças locais do usuário (`ProjectSettings`, `Assets/Scripts/New Sprite.png`). Não usar `reset`, `clean` ou `checkout` destrutivo nele. |
| Cena com o mapa | `Assets/Scenes/PlazaTerrainV2Prototype.unity` (salva no estado Before). `PlazaExplorationPrototype` é a cena original e não foi alterada. |
| Unity | 6000.5.9f1, URP 2D, pacote `com.unity.pipeline` 0.8.0-exp.1 |

A branch está em uso no worktree, então o Git não deixa fazer checkout dela no checkout principal ao mesmo tempo. Para continuar, trabalhe na pasta do worktree, ou remova o worktree antes de usar a branch em outro lugar (decisão do usuário).

## Estado por fase

| Fase | Situação | Documentos |
|---|---|---|
| 2 — hierarquia do chão | Concluída e revisada | [spec](../specs/aurora-ground-hierarchy.md), [plano](../superpowers/plans/2026-10-23-aurora-ground-hierarchy.md), [ADR-005](../decisions/ADR-005-hierarquia-do-chao.md), [evidências](../aurora-ground-hierarchy-evidence.md), [peças faltantes](../aurora-ground-hierarchy-missing-assets.md) |
| 3a — prédios no norte e no comércio NE | Task 1 de 6 concluída; Task 2 parada antes de rodar | [spec](../specs/aurora-buildings-3a.md), [plano](../superpowers/plans/2026-10-23-aurora-buildings-3a.md), manifesto `docs/plaza-buildings-slices.json`, pranchas em `docs/evidence/buildings-3a/` |
| 3b, 3c, 3d — jardins, mobiliário, entrada sul | Não iniciadas; cada uma precisa de spec própria aprovada | — |

### Fase 2 (pronta)

- O chão `Plaza/Grid/TerrainV2Ground` tem cor por célula: periferia, caminho, pátio e anel (raio 6,5). As cores por estado ficam em `docs/aurora-ground-hierarchy-layout.json`.
- Auxiliar: `AgentScripts/AuroraGroundHierarchy.cs`, com `Apply()`, `Tint(state)`, `Validate(state)`, `Capture(...)` e `PavedCells()`.
- Testes: `Assets/Tests/PlayMode/AuroraGroundHierarchyTests.cs`, 7 testes.
- Os 24 assets `Assets/Tiles/AuroraTerrainV2/{Before,After}/Stone/*.asset` usam `TileFlags.None` (antes era `LockColor`).

### Fase 3a (em andamento) — próximo passo exato

Task 1 feita: 71 propostas de recorte e pranchas de contato. **O usuário aprovou esta seleção, que ainda não foi gravada no manifesto** (todas as decisões estão `pending`):

- lojas: `storefront00`–`storefront04`
- telhados: `roof01`, `roof03`, `roof05`, `roof08`, `roof10`, `roof13`
- chaminés: `roof11`, `roof12`, `roof15`
- placa da Cafeteria: `extra04`
- lanternas: `extra07`, `extra08`, `extra11`
- estandartes: `extra00`, `extra02`, `extra09`
- remover fragmentos soltos das bordas (aprovado)

Task 2 do plano: os testes `Assets/Tests/EditMode/PlazaBuildingAssetsTests.cs` já foram escritos e estão **RED de propósito** (3 de 4 falham por não haver peça aceita). `Decide` e `Extract` estão escritos em `AgentScripts/PlazaBuildingAssets.cs`, mas **nunca foram executados**. Próximos comandos, com um Editor do worktree aberto:

```bash
unity command run_script --file AgentScripts/PlazaBuildingAssets.cs --entry PlazaBuildingAssets.Decide --args '[["storefront00","storefront01","storefront02","storefront03","storefront04","roof01","roof03","roof05","roof08","roof10","roof13","roof11","roof12","roof15","extra04","extra07","extra08","extra11","extra00","extra02","extra09"]]' --project-path "<worktree>"
unity command run_script --file AgentScripts/PlazaBuildingAssets.cs --entry PlazaBuildingAssets.Extract --project-path "<worktree>"
```

Depois: feche o Editor, rode `unity test --mode EditMode --filter PlazaBuildingAssetsTests` (esperado 4/4) e confira `docs/evidence/buildings-3a/review-*.png` antes e depois do tratamento de franja. Em seguida, Tasks 3 a 6 do plano: prefabs, posicionamento com 6 testes PlayMode, portão de capturas com o usuário, regressão, evidências e ADR-006.

As pranchas de contato são geradas por `AgentScripts/tools/plaza_contact_sheet.py` (Python com PIL, só lê a prancha de origem).

## Ordem combinada com o usuário

1. Terminar a 3a (prédios).
2. **Spike: água da fonte em Unity puro**, só no estado After: brilho na superfície com shader URP 2D mascarado na água e gotas com partículas 2D. Sem serviço externo. Apresentar pergunta e teste em poucas frases e obter o «ok» antes; o resultado é uma recomendação, e o que for construído fica marcado como descartável até nova aprovação.
3. **Spike: PixelLab MCP para o personagem**: ciclo de caminhada em 4 direções, comparado lado a lado com a arte atual numa cena de teste. Pré-requisitos do **usuário**: ler os termos (preço, uso comercial, tamanhos) e configurar o token ele mesmo (`claude mcp add pixellab ...`). O agente não digita chaves de API. A spec da 3a proíbe geração de imagem, então isso não entra nos prédios.
4. Se a água em Unity não agradar, testar o PixelLab animando **só a camada de água**, sem redesenhar a fonte.
5. Depois: 3b (jardins e vegetação), 3c (mobiliário), 3d (entrada sul), cada uma com spec.

## Como rodar o Unity neste worktree

- **Editor residente em batch** (para `run_script`): `"C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe" -batchmode -projectPath "<worktree>" -logFile "<worktree>/Logs/editor.log"`, sem `-quit`. Espere `unity command editor_status --project-path "<worktree>"` responder `ready`.
- **Os auxiliares rodam com `unity command run_script`.** Ele compila **um arquivo por vez**, então cada auxiliar em `AgentScripts/` precisa ser autocontido e não pode chamar outro.
- **Testes PlayMode:** use `unity test --mode PlayMode --filter <Classes>` **com o Editor residente fechado**. O `run_tests` assíncrono num Editor batch residente nunca entra em Play Mode.
- **As suítes `*VisualTests`** (teclado virtual) falham em batch (`key: 0`, `deviceCount: 1`) e precisam de Editor com janela. O percurso pelas regiões ainda está pendente por isso.
- **Nunca abra dois Editors no mesmo projeto.** Se o usuário estiver com o worktree aberto no Unity Hub, use o Editor dele (`--project-path`) ou peça para fechar.
- **Processos:** antes de encerrar qualquer `Unity.exe`, confirme pela linha de comando que ele pertence ao worktree. O PID 20536 é o Editor do usuário no checkout principal. Uma vez, encerrar processos sem conferir derrubou os import workers dele.

## Armadilhas conhecidas

- **Arquivos que o Editor reescreve sozinho:** abrir o Editor altera `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/EditorBuildSettings.asset`, `.vscode/settings.json` e cria `ProjectSettings/SceneTemplateSettings.json`. Não entram em commit. O checkout principal tem a mesma deriva.
- **`Paint` apaga as cores do chão:** `AuroraTerrainV2World.Paint(state)` e `CheckStates()` apagam as cores por célula. Depois de qualquer `Paint`, rode `AuroraGroundHierarchy.Tint(state)` e, na 3a, `PlazaBuildings.Present(state)`.
- **`Guard()` bloqueado:** `docs/evidence/aurora-terrain-v2/world/authoring-state.json` guarda o hash antigo da cena. Por isso `ApplyZone`, `IntegrateObjectStates` e `CheckStates` recusam rodar, e falta o baseline `Logs/AuroraTerrainV2World/protected-files.json`.
- **Troca de estado em runtime:** `AuroraTerrainV2VisualTests.Present` troca o estado com `SetTile`, o que provavelmente zera as cores (não verificado).
- **Franjas nas metades After:** as metades After das pranchas têm franja vermelha e amarela. O tratamento previsto só pode ser aplicado nos derivados, com limiar registrado.
- **Escala:** a escala da 3a é 48,5 PPU para todas as peças da prancha de estruturas, com pivô na base.

## Decisões do usuário registradas

- **Fase 2:**
  - D1–D5 aprovadas, com cor por célula no lugar de tint por camada (ADR-005);
  - D5: sem arte nova na fase 2;
  - blockout aprovado com o caminho do comércio começando no ponto 2;
  - cores finais aprovadas;
  - ramificações aceitas com 4 células, e a faixa de GROUND-01 passou para 2–4.
- **3a:**
  - peças recortadas das pranchas existentes, abordagem A (lojas inteiras com telhado);
  - comércio no nordeste voltado para o sul, com 5 lojas;
  - norte com 6 prédios e a Cafeteria colada à saída;
  - remoção só das `NorthTree8/10/12/14` e dos gradis cobertos.
- **Commits** sem PR e sem push, autorizados pelo usuário. Push, PR e merge continuam exigindo nova autorização.

## Pendências fora dos planos

- Rodar `AuroraTerrainV2VisualTests` e `PlazaLevelDesignVisualTests` num Editor com janela e registrar o percurso pelas regiões.
- Achados menores adiados da revisão da fase 2:
  - anel ligado só pela diagonal;
  - pontas arredondadas dos caminhos;
  - oráculo fraco em alguns testes;
  - cores sem uso na paleta da cena;
  - `SaveAssets` amplo;
  - `fromPoint` obrigatório;
  - `IsGreen` decidido por prefixo.
- Fase 1 (escala de pixel e grade escura dos tiles) e peças de chão com material próprio, conforme a lista de faltantes.
- O ledger detalhado do agente anterior está em `.superpowers/sdd/` dentro do worktree. Essa pasta é ignorada pelo Git e não vai na branch; o essencial está neste documento.
