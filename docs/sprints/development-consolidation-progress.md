# Consolidação da development — registro e limites

Data: 2026-11-12. Branch `development`. Plano: [development-consolidation](../superpowers/plans/2026-11-12-development-consolidation.md). Desenho aprovado: [development-consolidation-design](../superpowers/specs/2026-11-12-development-consolidation-design.md).

## Mudanças

- Aposentadas por `AssetDatabase.DeleteAsset` no Unity Editor: `Assets/Scenes/Foundation.unity` e `Assets/Scenes/NarrativaTeste.unity`, incluindo seus `.meta`.
- Mantidas `SampleScene` e `Title`. Build Settings permaneceu com `Title`, `PlazaTerrainV2Prototype` e `CafeteriaEmBreve`; `SampleScene` permanece como `templateDefaultScene`.
- Removidas as oito verificações de integração exclusivas de `FoundationSceneTests` e as três verificações geométricas de `FoundationRoomTests`, com seus `.meta`. Removida a asserção de instâncias de cena de `FoundationPrefabTests`; os três contratos reutilizáveis de prefabs/controles/diálogo foram mantidos em `ReusablePrefabTests.cs`, preservando o GUID no `.meta` renomeado.
- Removido pelo Editor o asset de tile `Assets/Art/Placeholders/FoundationWall.asset`, após a auditoria confirmar que não havia dependências reversas. Material, prefabs, controles e conteúdo de diálogo foram preservados.
- Mantidos `FoundationInputTests` e testes independentes de cena para player, câmera, diálogo e interação, pois os comportamentos e os controles continuam compartilhados.
- Não havia testes ou fixtures com dependência direta de `NarrativaTeste`. Removido de `NarrativeContentSetup` apenas o fluxo de autoria que recriava essa cena; atualização de diálogos e importação de sprites foram preservadas.
- Removidos os auxiliares de autoria exclusivos da Foundation (`FoundationSceneSetup` e `FoundationRoomUpgrade`). `PracaTesteSetup` deixou de copiar a Foundation e preserva a importação de sprites; `Ui02Setup` deixou de configurar a cena Foundation e ainda configura `PracaTeste`/Build Settings.
- Atualizado o README e os registros de sprint/QA para separar o uso atual da evidência histórica. BUG-014/015 foram encerrados como verificações exclusivas da cena aposentada. Não houve alteração dos critérios de layout V2 que ainda exigem confirmação normativa.

## Verificações realizadas

- Unity `6000.5.9f1`, Editor conectado e em estado `ready`; Play Mode parado.
- Cena aberta antes/depois: `PlazaTerrainV2Prototype`, sem alterações não salvas.
- Auditoria por `AssetDatabase.GetDependencies` antes da remoção: nenhum asset serializado tinha referência reversa para `Foundation` ou `NarrativaTeste`.
- Build Settings lido pelo Editor antes da remoção: `Title`, `PlazaTerrainV2Prototype`, `CafeteriaEmBreve`, todas habilitadas. Nenhuma dessas configurações foi modificada.
- Unity `recompile`: concluído com `failed=false`, sem erros de compilação. Dry-run `run_script` compilou `NarrativeContentSetup.cs` e `PracaTesteSetup.cs` com sucesso. O dry-run do `Ui02Setup.cs` apontou `CS0234` em `UnityEditor.OSXStandalone` (linha 69); a mesma referência já existe em `HEAD` (linha 71), e a alteração desta tarefa apenas removeu a configuração da Foundation. É uma limitação preexistente do helper fora do escopo.
- `list_tests` enumerou 399 testes sem executá-los; a busca na pasta de testes não encontrou as classes `FoundationSceneTests` e `FoundationRoomTests`, nem referências a `NarrativaTeste`. A antiga classe `FoundationPrefabTests` foi renomeada para `ReusablePrefabTests` e mantém três casos.
- Verificação estática pelo Editor: nenhuma referência de MonoBehaviour ausente nas cinco cenas retidas (`SampleScene`, `Title`, V2, `PracaTeste`, `CafeteriaEmBreve`).
- Console final: compilação sem falha e 0 erros; há dois avisos não relacionados ao código desta consolidação: serialização `UAC1001` em `EliasWalkTests.physics` e indisponibilidade da API de conta do Unity AI Toolkit. O Project Auditor não tinha módulos de regras instalados.
- Busca estática posterior: nenhum caminho da Foundation em código ativo, testes ou configurações; ocorrências remanescentes de `Foundation`/`NarrativaTeste` são referências históricas, nomes dos controles/componentes compartilhados ou a nota da própria consolidação.
- `git diff --check` foi aplicado aos arquivos de texto alterados.

## Limitações e pendências

- Na execução inicial da consolidação, o Test Runner e o fluxo manual ainda não haviam sido executados. Depois, o usuário informou na conversa que executou o Test Runner e verificou o fluxo normal. Essa confirmação permite marcar essas duas verificações na PR, mas não inclui contagens de testes, log da execução nem roteiro detalhado; esses números não são declarados aqui.
- A análise automática do Project Auditor não estava disponível: nenhum módulo de regras estava instalado. O Console e as dependências serializadas foram verificados separadamente.
- BUG-001/002 (rotas), BUG-003 (grama na rota), BUG-006 (inventário de árvores), BUG-007 (par de muro), BUG-008 (largura normativa), BUG-009 (colisores de prédio), BUG-010 (baseline de posições) e BUG-011 (pares de mobília/muro) mantêm os estados e critérios vigentes; não foram removidos nem marcados como corrigidos.
- `git status` completo continua indisponível porque o clean filter LFS falha ao criar temporário local em `.git/lfs/tmp`. Os caminhos alvo foram conferidos individualmente antes das mudanças. A alteração local não relacionada em `ProjectSettings/SceneTemplateSettings.json` foi preservada.
- A consolidação foi commitada em `e867e46` e enviada para `development`. A PR #14 de `development` para `main` foi aberta como rascunho. A integração em `main` continua dependente do fluxo da equipe.
