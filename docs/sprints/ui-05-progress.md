# UI05 — HUD com várias memórias e vitrola da Cafeteria: execução e evidências

Data: 2026-11-06. Unity 6000.5.9f1. Spec: [UI05](../specs/ui-05-memorias-cafeteria.md). Branch `feature/ui-s4-memorias`, a partir da `feature/ui-s4-fluxo-v2` (PR #11 ainda aberto, decisão 8).

**Status: ligada na Cafeteria do Eduardo em 2026-11-13** (ver "Integração com a Cafeteria"). O que ainda depende de outros eixos está em "Pendente".

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI05-HUD (S4-MA-04) | `InvestigationHudView` com lista de memórias (`Entry`): a primeira ainda não recuperada aparece completa, as anteriores em uma linha. Sem lista, os campos antigos valem como antes | EditMode `Ui05HudTests` (7), incluindo a saída idêntica com uma memória; PlayMode `Ui05CafeTests.TheHudFollowsBothMemories` |
| UI05-OBJ | Por memória: frase de exploração, de pronta e de recuperada, na configuração do HUD na cena | EditMode `Ui05HudTests.TheAreaUsesItsOwnObjectives` e `WithoutOwnObjectivesTheDefaultsStay` |
| UI05-MUSIC (S4-MA-02) | Sem componente novo: `PlazaMusic` com a memória `music`. Três áudios provisórios gerados por `generate_placeholder_sfx.py cafe`: `MUS_cafe_gramophone`, `AMB_cafe`, `AMB_cafe_recovered`. Importados como PCM sem normalização, como os da praça | PlayMode `Ui05CafeTests` (3): começa quieta, a vitrola entra com fade, outra memória não a dispara, e com vídeo ela espera o fim do vídeo |
| UI05-SETUP | `Ui04Setup.ConfigureCafeteria()`: o cabeamento da praça com a vitrola, o fluxo (fade, vídeo opcional, pausa voltando ao início) e o HUD com Amizade e Música | Teste de autoria numa cópia temporária da V2 (ver abaixo) |

## Resultados

- **EditMode:** 123/126. As 3 falhas são as mesmas da base (`PlazaPresentationTests`, eixo Mundo). Os 7 testes novos passam.
- **PlayMode, subconjunto de UI e áudio** (UI03, UI04, UI05, música, áudio, SFX e fluxo de investigação): 44/44.
- **Teste de autoria do `ConfigureCafeteria`**, em lote, sem versionar (`Ui05Smoke`, guardado fora do repositório):
  1. sem a cena `Cafeteria`, ele recusa com "UI05: scene not found … S4-ED-01" antes de abrir qualquer cena;
  2. sem `Memory_music`, ele recusa com "expected one MemoryData with id 'music', found 0", sem salvar;
  3. numa cópia da V2 com uma `Memory_music` temporária, o `PlazaMusic` ouve a `music`, sem faixa base, com a vitrola e os dois ambientes; ele espera o `MemoryPresentation`, que fica sem vídeo; o HUD tem Amizade e depois Música, com a frase "investigue a cafeteria"; e ele cria `AudioManager`, `PauseCanvas`, `VideoCanvas`, `FadeCanvas` e `MemoryFlow`;
  4. uma segunda execução deixa um de cada (idempotente). A cópia e a memória temporária foram apagadas.

**Áudio:** em 2026-11-06 o Marcos ouviu os três áudios provisórios e aprovou: "Soou bem".

## Corrigido no caminho

- **Memória trocada sem aviso no `ConfigureCafeteria`:** a primeira versão buscava as memórias antes de abrir a cena. Abrir a cena descarrega assets sem referência, e uma memória descarregada é igual a `null` para a Unity, então o cabeamento caía na memória do portão (a Amizade). O teste de autoria pegou isso. Agora as memórias são buscadas depois de abrir a cena.
- **Teste da vitrola:** a primeira versão conferia `IsFading`, que só vale para crossfade a partir de outra faixa. A entrada a partir do silêncio é conferida pelo volume, como no teste da UI03.

## Integração com a Cafeteria (S4-MA-02, S4-MA-04, S4-MA-05) — 2026-11-13

Branch `feature/ui-s4-cafeteria`, a partir da `development` em `77a12c0`, com merge do commit `788eef9` do Eduardo (`codex/cafeteria`: cena `Cafeteria` 32x24, sprites antes e depois, Dona Marta, três pistas e `Memory_music` com o ID `music`).

- **S4-MA-02 e S4-MA-04:** `Ui04Setup.ConfigureCafeteria` rodou na cena real sem erro. Ele só acrescentou objetos (`AudioManager`, `PlazaAudio`, `InvestigationAudio`, `PauseCanvas`, `VideoCanvas`, `FadeCanvas`, `MemoryFlow` e `EventSystem`) e configurou o HUD existente com Amizade e Música. Nenhum objeto do Eduardo foi removido (conferido pela lista de nomes antes e depois). A cena não tem vídeo da Música, então a vitrola entra quando o diálogo da Dona Marta fecha.
- **S4-MA-05:** `Ui02Setup.BuildScenes` passou a ter `Title`, V2, `Cafeteria` e `CafeteriaEmBreve`. Com a `Cafeteria` no build, o `SceneExit` do portão norte leva a ela. A `CafeteriaEmBreve` continua no build como fallback e para os testes do fader.
- **Testes novos** (PlayMode `Ui05SceneTests`, 3):
  - a Cafeteria começa sem música e com `AMB_cafe`, com o fluxo ligado e o HUD com as duas memórias;
  - recuperar a Música toca a vitrola e o ambiente com o disco depois que o diálogo fecha;
  - na V2, com o portão aberto, o jogador entra na saída e a cena troca para a `Cafeteria`.
- **Teste ajustado:** `Ui04SceneTests.V2StartsWithTheWindAloneAndHasTheFlow` agora espera que o portão leve à `Cafeteria`.
- **Resultados:**
  - PlayMode de UI, áudio e Cafeteria: 51/51;
  - EditMode: 122/125, e as 3 falhas são as de sempre, `PlazaPresentationTests` (BUG-012, eixo Mundo);
  - build de macOS: `Succeeded`, 0 erros. O app abriu e o `Player.log` não tem erro.
  - O caminho Praça → Cafeteria no build não foi jogado à mão; ele está coberto pelo teste de cena.

## Pendente

- **Playtest do Marcos** no build: entrar na Cafeteria pelo portão, recuperar a Música e ouvir a vitrola.
- **Edições na cena da Cafeteria:** se o Eduardo mudar a cena depois deste merge, rodar `Ui04Setup.ConfigureCafeteria` de novo (é idempotente).
- **A Amizade recuperada na Cafeteria** depende do estado entre cenas (Iasmin, S4-IA-02). Sem isso, a Cafeteria começa com a Amizade como memória ativa.
- **Theo:** vídeo da memória da Música (decisão 7). Se existir, basta salvá-lo como `Assets/Video/VID_memory_music.webm` e rodar o setup de novo.
- A rodada completa de PlayMode não foi refeita. As mudanças não tocam as cenas versionadas, só código usado por elas (o HUD, com saída idêntica para uma memória).
