# UI03 — Sprint 3 do eixo UI / Áudio / Integração: execução e evidências

Data: 2026-11-02. Unity 6000.5.9f1. Spec: [UI03](../specs/ui-03-s3.md). Plano: [2026-11-02-ui-03-s3](../superpowers/plans/2026-11-02-ui-03-s3.md). Branch `feature/ui-s3-audio-pausa`.

| Requisito | Tarefa | Entrega | Verificação |
| --- | --- | --- | --- |
| UI03-AUDIO | S4-MA-01 (adiantada) | `AudioManager`: música em dois `AudioSource` com crossfade linear e `keepPosition`, ambiente com fade, efeitos com `PlayOneShot`, volume por canal e `MusicDuck`; fades em tempo não escalado | EditMode `Ui03AudioLogicTests.FadeProgress*`; PlayMode `AudioManagerTests` (9 testes) |
| UI03-MUSIC | S3-MA-05 | `PlazaMusic`; `MUS_plaza_base`, `MUS_plaza_recovered` (mesma base, amostra a amostra, mais a camada de sinos) e `AMB_plaza` (vento), sintetizados por `generate_placeholder_sfx.py` | PlayMode `PlazaMusicTests` (5) e `PlazaAudioSceneTests` na `PracaTeste` real |
| UI03-SFX | S3-MA-04 (restante) | `FootstepCadence` + `FootstepSfx` (velocidade do `Rigidbody2D`), `InteractionSfx` (ação Interact + alvo do `PlayerInteraction`), `GateSfx` (transição do `MemoryGate.IsOpen`); `SFX_step_1/2`, `SFX_interact`, `SFX_gate_open`. O `InvestigationSfx` passou a tocar no canal de efeitos | EditMode `Ui03AudioLogicTests` (cadência); PlayMode `WorldSfxTests` (4), `InteractionSfxTests` (3, teclado simulado com reader e router reais) |
| UI03-PAUSE | S3-MA-03 | `PauseMenu` (Continuar, Sair) no `PauseCanvas`; `EventSystem` com `InputSystemUIInputModule` na `PracaTeste` | PlayMode `PauseMenuTests` (8, teclado simulado) e `PlazaAudioSceneTests` |
| UI03-PLAYTEST | S3-MA-06 (preparação) | [Roteiro](s3-playtest-roteiro.md) e builds novos | Ver "Builds" |
| UI03-SILENCE | Adendo (ponto 2 combinado com o Theo) | A praça começa só com o vento (ambiente a 0,35); na recuperação, `MUS_plaza_recovered` entra do silêncio em 4 s, junto com a fonte. `PlazaMusic.baseTrack` virou opcional e o `AudioManager` passa a fazer fade de entrada também na primeira música | PlayMode `AudioManagerTests.FirstMusicWithAFadeEntersFromSilence`, `PlazaMusicTests.WithoutABaseTrack*` (2), `PlazaAudioSceneTests.OnlyTheWindPlaysFromTheStart` |
| UI03-ALIGN | Adendo (textos do Theo, S2-TH-02) | Textos do cartão do Theo; ambiente com a fonte (`AMB_plaza_recovered`) em crossfade no lugar; badalada (`SFX_bell_toll`) como som de memória recuperada; rangido do portão 1,5 s depois | PlayMode `AudioManagerTests.AmbienceCrossfadesInPlace`, `PlazaMusicTests`, `WorldSfxTests.GateCreaksOnceShortlyAfterItOpens`, `PlazaAudioSceneTests`, `InvestigationFlowTests` (cartão) |

Cabeamento: `AgentScripts/Ui03Setup.cs` (`ConfigureScene`), idempotente, executado depois do `Ui02Setup.ConfigureScenes`.

## Resultados

- **EditMode:** 87/87.
- **PlayMode:** 193 de 194 testes executáveis depois do adendo UI03-ALIGN (antes dele, 192 de 193) (`MemoryCardCaptures` é explícito). A única falha é `FoundationSceneTests.CameraFollowsScenePlayerAndKeepsDepth`, que já falhava na `development` (ver [ui-01-progress](ui-01-progress.md)).
  - Em uma das rodadas, cinco outros testes da `FoundationSceneTests` (cena `Foundation`, que esta branch não altera) falharam por entrada não recebida. Na rodada seguinte, sem nenhuma mudança de código, passaram. Indica instabilidade de foco da janela durante o PlayMode, e não regressão.
- **Adendo UI03-SILENCE (2026-11-04):**
  - EditMode 87/87;
  - PlayMode 196 de 197 executáveis; a única falha continua sendo a `CameraFollowsScenePlayerAndKeepsDepth`;
  - builds de macOS (164 MB) e Windows (162 MB) com `Result: Success`. Ficaram cerca de 10 MB menores porque o `MUS_plaza_base` saiu do build;
  - o app de macOS abriu e o `Player.log` não tem erro nem exceção;
  - o Marcos jogou o build novo em 2026-11-04 e aprovou a praça só com vento e a música entrando na recuperação ("Soou bem").
  - **TDD:** os testes foram escritos antes do código, mas rodaram pela primeira vez já com a implementação, então o vermelho não foi observado.
- **Builds:** refeitos depois do adendo, macOS universal (174 MB) e Windows x64 (172 MB), ambos com `Result: Succeeded` e 0 erros. O app de macOS abriu e o `Player.log` não tem erro, exceção nem aviso. O de Windows não foi aberto (máquina macOS).
- **Playtest:** o Marcos jogou o build de macOS em 2026-11-02 e confirmou: música e vento, passos, clique, pausa (inclusive o ESC com diálogo aberto), a camada de sinos entrando e o rangido do portão. Esse playtest foi feito **antes** das correções da revisão. Depois dele, a música passou a ser importada sem normalização e o volume padrão do canal subiu de 0,5 para 0,7. O nível percebido deve ficar parecido, mas não foi reouvido. Depois do adendo UI03-ALIGN, o Marcos jogou o build refeito em 2026-11-02 e aprovou a sequência nova (sino, fonte e rangido atrasado) e o nível da música ("Soou bem").

- **Merge da `development` (2026-11-04), depois do PR #7 da Fernanda (S2-FE-02):**
  - o conflito foi só na `PracaTeste`. A cena da `development` foi mantida e o `Ui03Setup.ConfigureScene` rodou de novo por cima, sem edição manual de YAML. As referências ao `ClueManager` continuam na cena;
  - EditMode 89/89 e PlayMode 213 de 214 executáveis. A única falha continua sendo a `CameraFollowsScenePlayerAndKeepsDepth`.

## Decisões e limitações

- **Decisões do Marcos na aprovação:** música e ambiente seguem a 50% na pausa e os efeitos param; Sair fecha o jogo; vento sintetizado incluído.
- **Música importada como PCM, pré-carregada e sem normalização** (`Ui03Setup.ConfigureMusicImport`). A normalização padrão do Unity escalaria cada arquivo por um ganho diferente, e a base deixaria de ser idêntica nas duas faixas, o que quebra o crossfade "no lugar". O pré-carregamento evita travar o jogo ao decodificar a faixa nova exatamente no clímax. Custo: cerca de 4,7 MB de PCM no build.
- **Pitch dos passos gravado nos arquivos:** o canal de efeitos é um único `AudioSource`, e mudar o pitch dele alteraria os outros sons em curso. A spec foi ajustada.
- **Passada de 0,9 unidade** em vez dos 0,6 do rascunho: com 3 unidades/s, 0,6 dava 5 passos por segundo.
- **TDD:** os testes foram escritos antes do código, mas a primeira compilação já incluiu ambos, então a falha inicial (vermelho) não foi observada separadamente. O único teste que falhou na primeira rodada tinha a expectativa errada (cadência com tempo congelado) e foi corrigido para distinguir "não zera" de "zera".
- **Ordem dos scripts de setup:** rodar `Ui02Setup.ConfigureScenes` e depois `Ui03Setup.ConfigureScene`. Se o Ui02 rodar sozinho depois, o `InvestigationSfx` volta a ter `AudioSource` próprio e ignora o volume do canal até o Ui03 rodar de novo. Isso é necessário quando o PR #8 trocar o mapa.
- **Efeitos colaterais do Unity descartados:** a cada execução, `Assets/Settings/*` (pré-filtragem de shaders do URP), `ProjectSettings/EditorBuildSettings.asset` (`com.unity.dt.app-ui`), `ProjectSettings/ProjectSettings.asset` (símbolo `APP_UI_EDITOR_ONLY`), `UnityConnectSettings.asset` e `SceneTemplateSettings.json`.

## Revisão final

Um revisor independente leu a branch inteira, sem achados críticos. A ordem de eventos entre o `performed` das ações e o flush do `PlayerInputReader` foi conferida para os três casos do ESC.
- **Importantes, corrigidos:**
  - faltavam testes de "Continuar despausa e recebe a seleção", "recuperar de novo não faz nada" e "o jogador não anda na pausa"; foram adicionados;
  - a música, comprimida e sem pré-carregamento, podia travar o jogo ao recuperar a memória; foi pré-carregada em PCM. Na correção apareceu um problema que o revisor não apontou, a normalização do import, também corrigida.
- **Menores, corrigidos:**
  - E e ESC na mesma atualização com o jogo pausado interagiam ao continuar; agora o ESC despausa depois do flush;
  - desabilitar o `AudioManager` no meio de um crossfade deixava as duas faixas a 50%;
  - reabilitar o `PlazaMusic` não recuperava a camada;
  - o `AssignDefaultActions()` embutia uma cópia das ações de UI na cena (cerca de 2.000 linhas); agora a cena referencia o asset do pacote;
  - o comentário do `InteractionSfx` foi corrigido;
  - a spec foi ajustada quanto ao pitch.
- **Aceito:** o `InteractionSfx` lê o alvo do frame anterior. Virar e apertar E no mesmo frame pode dar clique sem interação, ou o contrário. É raro e aceitável para um som provisório.
- **Adendo UI03-ALIGN:** feito depois da revisão independente e não passou por ela. A mudança mais sensível é a refatoração do `AudioManager` para um `Channel` reaproveitado por música e ambiente, coberta pelos testes de crossfade dos dois canais.
- **Theo (Narrativa):** os textos do cartão vêm do documento dele, aplicados pelo `MemoryCardSetup`, que é do eixo UI. Os assets `Clue_*` e `Memory_friendship` não estão no PR #6 dele.
- **Outros eixos:** este PR altera a `PracaTeste` (objetos `AudioManager`, `PlazaAudio`, `PauseCanvas`, `EventSystem` e `InvestigationAudio` sem `AudioSource` próprio), cena do eixo Mundo. É preciso avisar o Eduardo. O `PauseMenu` desabilita o `FoundationInputRouter` e o `PlayerInteraction` (eixo Gameplay, da Fernanda) durante a pausa, sem alterar o código deles.
