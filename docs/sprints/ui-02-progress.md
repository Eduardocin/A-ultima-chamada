# UI02 — Pendências de S1/S2: execução e evidências

Data: 2026-11-02. Unity 6000.5.9f1. Spec: [UI02](../specs/ui-02-s1-s2-pendencias.md). Plano: [2026-11-02-ui-02-s1-s2-pendencias](../superpowers/plans/2026-11-02-ui-02-s1-s2-pendencias.md). Branch `feature/ui-s1-s2-pendencias`.

| Requisito | Tarefa | Entrega | Verificação |
| --- | --- | --- | --- |
| UI02-PR | S1-MA-01, S1-MA-02 | [`docs/process/git-e-prs.md`](../process/git-e-prs.md) e `.github/pull_request_template.md` | Os arquivos existem; o template aparece no próximo PR |
| UI02-TYPE | S1-MA-03 | `DialogueReveal` (função pura); `DialogueView` revela a 40 caracteres/s; `DialogueController.TryCompletePresentation` faz o E completar a fala antes de avançar | EditMode `DialogueRevealTests`; PlayMode `DialogueRevealPresentationTests` (revelação, E completa e depois avança, fechamento pelo controller durante a revelação, view desabilitada não bloqueia) e `DialogueInputRoutingTests.KeyboardCompletesRevealBeforeAdvancingAndEscCloses` (teclado real: E completa, E avança, Esc fecha, nenhum E chega ao mundo) |
| UI02-SFX | S2-MA-03 | `InvestigationSfx` com 3 sons sintetizados em `Assets/Audio/SFX/`, gerados por `AgentScripts/generate_placeholder_sfx.py`, ligados na `PracaTeste`, que ganhou um `AudioListener` na câmera (a cena não tinha nenhum) | PlayMode `InvestigationSfxTests` (um som por evento, pista repetida em silêncio, componente desabilitado, clipe ausente) e `InvestigationFlowTests.SceneHasExactlyOneActiveAudioListener`. O Marcos abriu o build e ouviu os sons na praça em 2026-11-02 |
| UI02-BUILD | S1-MA-06, S2-MA-05 | Build Settings só com a `PracaTeste`; `productName` "Última Chamada"; builds macOS (universal) e Windows x64 em `Builds/`, fora do Git | Os dois builds terminaram com `Result: Success`. O app de macOS abriu e o `Player.log` registra o carregamento da cena, sem erros e sem aviso de áudio; o único aviso é `TouchGestureResponder`, do próprio macOS (conferido de novo depois de entrar o listener; os dois builds foram refeitos) |

## Resultados

- **EditMode:** 76/76.
- **PlayMode:** 159 de 160 testes executáveis depois da revisão (`MemoryCardCaptures` é explícito).
  - A única falha é `FoundationSceneTests.CameraFollowsScenePlayerAndKeepsDepth`, que já falhava na `development` antes desta branch (ver [ui-01-progress](ui-01-progress.md)).
- **Tamanho dos builds:** cerca de 160 MB cada.

## Decisões e limitações

- **Diálogo instantâneo onde já era:** a `Foundation` e a cena temporária `DialogueTestScene` dos testes ficam com `charactersPerSecond = 0`, para não mudar o comportamento de referência da Sprint 1. A revelação vale na `PracaTeste`, que é a cena do build.
- **Sons provisórios:** são sintetizados e serão trocados na Sprint 6. Sem licença envolvida.
- **Efeitos colaterais do build:** o build reescreve a pré-filtragem de shaders do URP (`Assets/Settings/UniversalRP.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `DefaultVolumeProfile.asset`) e acrescenta `com.unity.dt.app-ui` ao `EditorBuildSettings`. Essas mudanças foram descartadas. Depois de cada build, confira o `git status` antes de commitar.
- **Distribuição:** o build de Windows não foi aberto aqui, porque esta máquina é macOS. A distribuição para o grupo, por Drive ou outro meio, fica a cargo do Marcos.
- **Mensagem de erro inofensiva no log do build:** "Unable to upload symbols to Unity Cloud Diagnostics" é só o envio opcional de símbolos e não afeta o jogo.

## Revisão final

Um revisor independente leu a branch inteira.
- **Crítico, corrigido:** a `PracaTeste` não tinha `AudioListener`, então nenhum som seria ouvido. O listener foi colocado na câmera pelo `Ui02Setup`, com teste.
- **Importantes, corrigidos:** a evidência de áudio estava imprecisa e faltava teste de teclado com a revelação ativa. Ambos foram resolvidos.
- **Menores, adiados:**
  - o hook `TryCompletePresentation` aceita uma só view por controller;
  - `ForceMeshUpdate` sem `ignoreActiveState`;
  - o tempo da revelação não tem limite depois de um travamento;
  - `Hide()` deixa `maxVisibleCharacters` parcial;
  - `InvestigationSfx.Configure` não reassina os eventos com o componente ativo;
  - `PlayOneShot` com `AudioSource` desabilitado;
  - o volume dos sons precisa ser conferido contra a música da S3.
- **Outros eixos:** este PR altera a `PracaTeste` (câmera com listener, objeto `InvestigationAudio`) e a `Foundation` (velocidade do diálogo), cenas do eixo Mundo. É preciso avisar o Eduardo.
