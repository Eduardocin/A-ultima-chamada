# UI04 — Fluxo principal na praça V2: execução e evidências

Data: 2026-11-05 e 06. Unity 6000.5.9f1. Spec: [UI04](../specs/ui-04-fluxo-v2.md). Plano: [2026-11-05-ui-04-fluxo-v2](../superpowers/plans/2026-11-05-ui-04-fluxo-v2.md). Branch `feature/ui-s4-fluxo-v2`, a partir da `development` em `1607eaa`.

**Status no momento da entrega (2026-11-06): pronta para PR.** O código, o cabeamento, os builds, a revisão e o playtest do Marcos estavam feitos. A falha intermitente da `FoundationSceneTests` foi registrada à época; essa suíte exclusiva da Foundation foi aposentada em 2026-11-12 junto com a cena. O registro abaixo é histórico, não uma pendência atual de regressão.

**Playtest:** em 2026-11-06, o Marcos jogou o build de macOS seguindo o roteiro abaixo e confirmou: "Joguei, tudo certo".

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI04-BASE | Testes rodados na `development` antes das mudanças | Ver "Base" |
| UI04-AUDIO | `Ui04Setup.ConfigurePlaza`, aplicado à V2 e à `PracaTeste`. O `Ui03Setup` virou só um ponto de entrada | PlayMode `Ui04SceneTests.V2StartsWithTheWindAloneAndHasTheFlow` |
| UI04-FADE | `SceneFader`, um por cena, sem singleton | PlayMode `SceneFaderTests` (2) |
| UI04-TITLE | Cena `Title` com `TitleMenu` (Jogar, Sair) | PlayMode `Ui04SceneTests.TitlePlaysTheIntroThenEntersTheV2` |
| UI04-VIDEO | `VideoInterlude` e `MemoryPresentation`. `PlazaMusic`, `InvestigationSfx` e `GateSfx` esperam o vídeo da memória (decisão 8). Vídeos provisórios em `Assets/Video`, gerados por `generate_placeholder_videos.sh` | PlayMode `VideoInterludeTests` (5), `VideoInterludeEndTests`, `MemoryPresentationTests` (4), `Ui04SceneTests.V2RecoveryWaitsForTheVideoThenRewards` |
| UI04-EXIT | `SceneExit` logo depois do portão norte, levando à `CafeteriaEmBreve` enquanto a cena `Cafeteria` não estiver no build. `SceneButton` volta à tela de início | EditMode `Ui04LogicTests` (3); PlayMode `Ui04SceneTests.ComingSoonGoesBackToTheTitle` |
| UI04-BUILD | Build Settings: `Title`, V2 e `CafeteriaEmBreve` (`Ui02Setup`) | Builds de macOS (177 MB) e Windows (175 MB) com `Succeeded` e 0 erros. O app de macOS abriu e o `Player.log` não tem erro nem exceção do Unity, só avisos `TouchGestureResponder` do sistema de janelas do macOS. O de Windows não foi aberto (máquina macOS) |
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

## Revisão independente (2026-11-06)

Um revisor leu o código C# da branch. Não encontrou defeitos de alta confiança. Ele conferiu:
- a restauração do `timeScale` e dos componentes em todos os caminhos do vídeo;
- a ordem entre o flush do input, o pulo e a pausa;
- a sequência diálogo → vídeo → recompensa;
- a simetria das inscrições em eventos;
- a idempotência do `Ui04Setup`.

Das 5 observações de menor confiança, 4 foram aplicadas:
1. A pausa não abre durante o fade de saída.
2. O `SceneFader` recusa, com erro no Console, uma cena fora do build, em vez de deixar a tela preta sem input. O teste foi atualizado.
3. O `VideoInterlude`, ao ser desligado com a cena saindo, restaura o jogo sem chamar o callback.
4. O teste do fim natural do vídeo exige que o vídeo exista.

Não aplicada: o tamanho da `RenderTexture` é fixado pelo primeiro vídeo. Só importaria se a mesma instância tocasse vídeos de resoluções diferentes.

Depois das correções:
- EditMode 116/119, com as 3 falhas da base;
- os 62 testes PlayMode de UI e áudio passaram;
- os builds foram refeitos com `Succeeded`;
- o app de macOS abriu sem erros no `Player.log`.

## Roteiro do playtest do Marcos (build de macOS)

1. **Tela de início:** "Última Chamada" com Jogar selecionado. Setas e Enter funcionam.
2. **Introdução:** Jogar abre o vídeo provisório de introdução. Deixe acabar uma vez; na outra, pule com E, Enter ou ESC.
3. **Entrada na praça:** a tela clareia na praça V2, só com vento e sem música. Ande e ouça os passos; ESC abre a pausa.
4. **Pistas:** junte carta, bilhete e fotografia, com o som de cada pista.
5. **Recuperação:** fale com o Caio para recuperar a memória. Durante o diálogo, nada de sino nem música. Ao fechar o diálogo, toca o vídeo da memória. Ao acabar, vêm o sino, a música e a fonte, e o portão range cerca de 1,5 s depois.
6. **Saída:** atravesse o portão norte. A tela escurece e aparece "A Cafeteria chega na próxima versão". "Voltar ao início" leva à tela de início.
7. **Sair pela pausa:** na praça, ESC e depois Sair voltam à tela de início.

## Incidentes

- **Pasta `Assets/Editor` apagada e restaurada:** um comando de limpeza apagou a pasta versionada `Assets/Editor`, com as ferramentas de editor do Eduardo. Ela foi restaurada com `git checkout`, idêntica ao `HEAD`. Agora a limpeza remove só `Assets/Editor/_AgentTemp`.
- **Cena V2 recriada:** uma bissecção interrompida salvou a V2 sem os objetos da UI04. A cena foi recriada pelo `Ui04Setup.ConfigureV2`.
- **Disco:** a pedido do Marcos, foram apagados os builds antigos e os caches regeneráveis da Unity, cerca de 0,9 GB. A Unity e a `Library` do projeto continuam, porque ainda são necessárias.
