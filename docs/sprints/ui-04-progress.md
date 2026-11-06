# UI04 — Fluxo principal na praça V2: execução e evidências

Data: 2026-11-05 e 06. Unity 6000.5.9f1. Spec: [UI04](../specs/ui-04-fluxo-v2.md). Plano: [2026-11-05-ui-04-fluxo-v2](../superpowers/plans/2026-11-05-ui-04-fluxo-v2.md). Branch `feature/ui-s4-fluxo-v2`, a partir da `development` em `1607eaa`.

**Status: em andamento.** O código e o cabeamento estão prontos. Ainda faltam:
- explicar uma regressão nos testes de teclado da `FoundationSceneTests`;
- builds;
- revisão independente;
- playtest do Marcos.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI04-BASE | Testes rodados na `development` antes das mudanças | Ver "Base" |
| UI04-AUDIO | `Ui04Setup.ConfigurePlaza`, aplicado à V2 e à `PracaTeste`. O `Ui03Setup` virou só um ponto de entrada | PlayMode `Ui04SceneTests.V2StartsWithTheWindAloneAndHasTheFlow` |
| UI04-FADE | `SceneFader`, um por cena, sem singleton | PlayMode `SceneFaderTests` (2) |
| UI04-TITLE | Cena `Title` com `TitleMenu` (Jogar, Sair) | PlayMode `Ui04SceneTests.TitlePlaysTheIntroThenEntersTheV2` |
| UI04-VIDEO | `VideoInterlude` e `MemoryPresentation`. `PlazaMusic`, `InvestigationSfx` e `GateSfx` esperam o vídeo da memória (decisão 8). Vídeos provisórios em `Assets/Video`, gerados por `generate_placeholder_videos.sh` | PlayMode `VideoInterludeTests` (5), `VideoInterludeEndTests`, `MemoryPresentationTests` (4), `Ui04SceneTests.V2RecoveryWaitsForTheVideoThenRewards` |
| UI04-EXIT | `SceneExit` logo depois do portão norte, levando à `CafeteriaEmBreve` enquanto a cena `Cafeteria` não estiver no build. `SceneButton` volta à tela de início | EditMode `Ui04LogicTests` (3); PlayMode `Ui04SceneTests.ComingSoonGoesBackToTheTitle` |
| UI04-BUILD | Build Settings: `Title`, V2 e `CafeteriaEmBreve` (`Ui02Setup`) | Builds ainda não gerados |
| Pausa (decisão 7) | O Sair da pausa volta à tela de início | PlayMode `Ui04SceneTests.PauseQuitReturnsToTheTitle` |

## Base (`development` em `1607eaa`, antes das mudanças)

- **EditMode:** 111/114. As 3 falhas são de `PlazaPresentationTests` (eixo Mundo).
- **PlayMode:** 242 de 258 executáveis. As 16 falhas são testes do mundo V2 do Eduardo (layout, prédios, mobília, caminhada do Elias), mais a falha antiga `FoundationSceneTests.CameraFollowsScenePlayerAndKeepsDepth`.

## Resultados com a UI04

- **EditMode:** 116/119. As 3 falhas são as mesmas da base.
- **PlayMode:** 255 de 275 executáveis. Todos os testes novos da UI04 passam.
  - **Corrigido em relação à base:** `EliasWalkTests.FourDirections…` passa.
  - **Regressão em aberto:** 5 testes de teclado da `FoundationSceneTests` falham nas 4 rodadas completas com esta branch. Isolados, passam.
  - **O que já se sabe sobre a regressão:**
    - com a V2 da `development` e o código desta branch, uma rodada completa passa. A causa está no conteúdo novo da cena V2, não no código;
    - em subconjuntos (os testes da V2 do Eduardo seguidos da Foundation), o resultado oscila entre passar e falhar na mesma configuração, tanto com a V2 da `development` quanto com a desta branch. Por isso, a bissecção por objetos não foi conclusiva. Ela apontou o `PauseCanvas`, mas uma repetição com ele presente passou;
    - com log de diagnóstico, o `PauseMenu` da V2 nunca pausou nem recebeu Cancel nesses testes.
- **Corrigido no caminho:** o `PauseMenu` e o `InteractionSfx` ligavam a ação compartilhada e nunca a desligavam. Agora cada um desliga só o que ele mesmo ligou, o mesmo padrão do `VideoInterlude`. Isso resolveu a falha da `AuroraTerrainV2VisualTests.TerrainV2InputProbe` após a `AuroraGroundHierarchyTests`.

## Incidentes

- **Pasta `Assets/Editor` apagada e restaurada:** um comando de limpeza apagou a pasta versionada `Assets/Editor`, com as ferramentas de editor do Eduardo. Ela foi restaurada com `git checkout`, idêntica ao `HEAD`. Agora a limpeza remove só `Assets/Editor/_AgentTemp`.
- **Cena V2 recriada:** uma bissecção interrompida salvou a V2 sem os objetos da UI04. A cena foi recriada pelo `Ui04Setup.ConfigureV2`.
- **Disco:** a pedido do Marcos, foram apagados os builds antigos e os caches regeneráveis da Unity, cerca de 0,9 GB. A Unity e a `Library` do projeto continuam, porque ainda são necessárias.
