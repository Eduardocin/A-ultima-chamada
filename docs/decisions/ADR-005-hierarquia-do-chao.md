# ADR-005 — Hierarquia do chão por cor de célula

Data: 2026-10-23. Status: aceita pela aprovação da spec GROUND (D1–D5), do blockout («Aprovo o blockout. Corrija as saliências do comércio») e das cores finais («As cores estão boas»).

Contexto: na cópia `PlazaTerrainV2Prototype`, o chão era uma pedra uniforme até as bordas. Os 12 `Stone` V2 são quase idênticos e não há peça de caminho, anel ou meio-fio no conjunto. D5 proibiu arte nova nesta fase.

Escolha: manter os 3.072 tiles e dar a cada célula de pedra uma cor por classe (periferia, caminho, pátio, anel), calculada a partir das linhas centrais das rotas LD01 e de um pátio de raio 6,5 com anel de uma célula. Os parâmetros ficam em `docs/aurora-ground-hierarchy-layout.json`; as cores são gravadas por célula no `TerrainV2Ground` com `TileFlags.None`. Para que a cor sobreviva ao carregamento, os 24 assets `Tile` de pedra (Before/After) passaram de `LockColor` para `None`; eles só são usados nesta cena e continuam brancos em qualquer outro uso. O auxiliar `AgentScripts/AuroraGroundHierarchy.cs` é autocontido porque o `run_script` do Pipeline compila um arquivo por vez; depois de qualquer `AuroraTerrainV2World.Paint(state)`, é preciso rodar `AuroraGroundHierarchy.Tint(state)`.

Alternativas consideradas:
- Tint por camada de Tilemap (redação original de D1): tint só escurece e os canteiros vivem no mesmo Tilemap; a cor por célula dá o mesmo resultado sem camada nova.
- Derivados de importação com RGB ajustado ou recortes da prancha de origem: adiados por D5; registrados na lista de faltantes.
- Reativar as malhas `SurfaceGeometry` da revisão PLAZA-LD: rejeitada; são geometria de blockout desativada pelo ADR-004.

Consequências: o eixo de entrada, o pátio e as ligações se leem na vista geral, em Before e After; de perto, a diferença é só de tom. A grade de contorno por célula continua (D4). Os canteiros não foram recortados (os envelopes já excluíam 2 unidades em torno das linhas centrais). Transforms, colliders, player, câmera e HUD não mudaram. Peças que resolveriam o material estão em `docs/aurora-ground-hierarchy-missing-assets.md`.

Cuidados para as próximas etapas:
- `AuroraTerrainV2World.Paint(state)` e `CheckStates()` reconstroem os tiles e apagam as cores, e `AuroraTerrainV2World.Validate()` continua passando sem elas. Depois de qualquer `Paint`, rodar `AuroraGroundHierarchy.Tint(state)` e `Validate(state)`.
- `docs/evidence/aurora-terrain-v2/world/authoring-state.json` guarda o hash da cena anterior. Com isso, `ApplyZone`, `IntegrateObjectStates` e `CheckStates` (que passam pelo `Guard()`) recusam rodar com «Saved scene diverged». Neste worktree também falta o baseline `Logs/AuroraTerrainV2World/protected-files.json`. `CheckStates` não foi executado; o ciclo manual de estados está nas evidências.
- A troca de estado em runtime dos testes visuais (`AuroraTerrainV2VisualTests.Present`, via `SetTile`) provavelmente devolve as células ao branco; não foi verificado. Qualquer troca Before→After fora do Editor precisa reaplicar a cor por célula.
- Larguras pintadas: 6 células nos eixos e 4 nas ramificações. Por decisão do usuário, a faixa das ramificações em GROUND-01 passou de 2–3 para 2–4.

Requisitos: GROUND-01..06. [Spec](../specs/aurora-ground-hierarchy.md), [plano](../superpowers/plans/2026-10-23-aurora-ground-hierarchy.md) e [evidências](../aurora-ground-hierarchy-evidence.md).
