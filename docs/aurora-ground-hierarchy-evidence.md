# Hierarquia do chão — evidências

2026-10-23. Branch `codex/aurora-large-map` (a partir de `codex/aurora-terrain-v2` 255e2f0), sem commit. Requisitos GROUND-01..06 da [spec](specs/aurora-ground-hierarchy.md); decisão em [ADR-005](decisions/ADR-005-hierarquia-do-chao.md); [plano](superpowers/plans/2026-10-23-aurora-ground-hierarchy.md).

## Ambiente

Unity 6000.5.9f1 em batch (`-batchmode`, sem `-quit`), controlado pelo Pipeline (`unity command run_script`) no worktree. O Editor de janela do checkout principal não foi usado. Testes PlayMode rodaram com `unity test` depois de parar o Editor residente, porque o runner de PlayMode não conclui num Editor batch residente. Capturas usam câmera temporária copiada da `PlazaCamera`; não são a Game View ao vivo.

## O que mudou

- Cena `Assets/Scenes/PlazaTerrainV2Prototype.unity`: só os dados de tile do `TerrainV2Ground` (`m_AllTileFlags` das 3.072 células, `m_TileColorIndex` e a paleta de cores). Nenhum Transform, componente ou referência fora do chão mudou; `Apply()` compara um snapshot de todo o resto antes de salvar.
- 24 assets `Assets/Tiles/AuroraTerrainV2/{Before,After}/Stone/Stone_NN.asset`: `m_Flags` 1 → 0 (sem `LockColor`). Usados só nesta cena.
- Novos: `docs/aurora-ground-hierarchy-layout.json`, `AgentScripts/AuroraGroundHierarchy.cs`, `Assets/Tests/PlayMode/AuroraGroundHierarchyTests.cs`, [lista de faltantes](aurora-ground-hierarchy-missing-assets.md), ADR-005 e capturas em `evidence/aurora-terrain-v2/world/ground-hierarchy/`.
- Não mudaram: PNGs, `.meta` existentes, prefabs, InputActions, pacotes, `AuroraTerrainV2World.cs`. Abrir o Editor reescrevia `ProjectSettings.asset`, `EditorBuildSettings.asset` e `.vscode/settings.json` (pacote app-ui); esses arquivos foram restaurados do HEAD após cada sessão do Editor.

Células por classe: periferia 2.128, caminho 682, pátio 88, anel 36, grama 138 (sem mudança nos canteiros).

## Verificações

| Verificação | Resultado |
|---|---|
| TDD: 6 testes `AuroraGroundHierarchyTests` antes da implementação | 5 falharam pelo motivo esperado; `GreenCellsStayOutOfPavedFootprints` passou, pois os canteiros já ficavam fora dos caminhos (guarda de regressão) |
| Mesmos 6 + `AuroraTerrainV2IntegrationTests` depois da implementação | 9/9 |
| `BranchesAreTwoToFourCellsWide` (após decisão do usuário: ramificações 2–4) | Falha com a faixa antiga 2–3 (Jardim mede 4); passa com 2–4; classe + integração V2: 10/10 |
| Regressão EditMode | 17/17 |
| Regressão PlayMode | 52/56; as 4 falhas estão abaixo |
| `Apply()` duas vezes | Hash da cena igual |
| Ciclo manual `Paint("After")` + `Tint` → `Validate`, depois reabrir Before (substitui `CheckStates()`, que não foi executado: o `Guard()` exige o baseline em `Logs/` e o hash de `authoring-state.json`, desatualizado após esta etapa) | `AuroraTerrainV2World.Validate` e `AuroraGroundHierarchy.Validate` passam nos dois estados; «protected components unchanged» |
| `Apply()` com a cena aberta e suja (achado da revisão final) | Antes da correção: salvava junto; depois: recusa com «Dirty scene preserved» e mantém a edição; com a cena limpa, hash igual |
| `Paint` sem `Tint` | `Validate` falha com «Stale tint», como esperado |
| Console | Sem erros de compilação; 2 erros de timeout do Pipeline na inicialização e 2 avisos CS0618 já existentes em testes antigos |
| `git diff` | Só a cena, os 24 tiles `Stone` e `docs/decisions/README.md`; o resto são arquivos novos |

### Falhas de PlayMode não resolvidas

`AuroraTerrainV2VisualTests.TerrainV2InputProbe`, `.TerrainV2LiveWalksRegionsAndCaptures`, `PlazaLevelDesignVisualTests.RevisedPlazaInputProbe` e `.RevisedPlazaLiveWalksRegionsAndCaptures`. O diagnóstico gravado pelos testes mostra `key: 0` e `deviceCount: 1`: a tecla virtual não chega ao Input System no Editor batch. Na execução anterior com Editor de janela, os mesmos campos registravam `key: 1` e `deviceCount: 7`. `PlazaLevelDesignVisualTests` usa `PlazaExplorationPrototype`, cena que esta etapa não tocou. Conclusão: limitação do ambiente batch, não regressão desta etapa. **O percurso nas regiões (GROUND-06, passo 3) continua pendente** até rodar essas suítes num Editor com janela. Os JSONs de diagnóstico sobrescritos foram restaurados.

## Capturas

- Blockout aprovado: `blockout-overview.png`, `blockout-overview-ground.png`, `blockout-spawn.png`, `blockout-fountain.png`, `blockout-garden.png`, `blockout-commerce.png`; correção do comércio em `blockout-fountain-fix.png`.
- Cores finais aprovadas: `final-before-{overview,spawn,fountain,garden,commerce}.png` e `final-after-{overview,fountain,garden}.png`.

## Revisão final

Revisor independente (modelo Opus), somente leitura: nenhum problema crítico. Achados importantes e destino:
1. Larguras com um a mais (eixos 6 células, ramificações 4, contra 2–3 em GROUND-01): registro corrigido na spec; o usuário aceitou 4 células e a faixa passou a 2–4; teste `BranchesAreTwoToFourCellsWide` adicionado.
2. `Apply()` sem proteção de cena suja quando ela já estava aberta: corrigido e verificado (tabela acima).
3. Armadilhas para as próximas etapas (`Paint` apaga as cores; `Guard()` bloqueado pelo hash antigo; troca de estado em runtime provavelmente perde as cores): documentadas no ADR-005.

Achados menores adiados: anel ligado só pela diagonal; pontas arredondadas (eixo norte com 4 células nas linhas 21–22, ponta de 2 células em (20,8)); oráculo dos testes fraco em alguns pontos (cor do caminho igual ao branco padrão, paleta After não testada, parse das rotas sem asserção); cores de blockout com `RefCount 0` na paleta da cena; células de grama destravadas sem necessidade; `SaveAssets()` amplo; `fromPoint` obrigatório; `IsGreen` por prefixo; raio não medido contra a fonte.

## Limites

- A diferença entre superfícies é de tom; o material é o mesmo. A grade do contorno por célula continua (D4).
- Percurso real com teclado e suítes visuais pendentes (Editor com janela).
- Teclado físico continua pendente, conforme decisão anterior do usuário.
- Composição, densidade e novas peças são a fase 3; nada de memória, diálogo ou portão foi implementado.
