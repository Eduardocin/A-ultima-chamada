# S6 — Som das portas e conferência da Cafeteria de ponta a ponta

Data: 2026-11-16. Unity 6000.5.9f1. Branch `feature/ui-s6-portas`, a partir da `development` em `fc4abda`. Requisito: adendo de 2026-11-16 da UI04-EXIT ([spec](../specs/ui-04-fluxo-v2.md)), parte "porta" da S6-MA-03.

## Conferência de ponta a ponta (S4-MA-04 e S4-MA-05 com o PR #16)

PlayMode `CafeteriaJourneyTests`. O teste recupera a Amizade na praça, atravessa o portão e verifica, na Cafeteria:
- o HUD abre com "Memória: Amizade — recuperada", a Música como memória ativa e o objetivo "investigue a cafeteria";
- a sala começa sem música e com `AMB_cafe`;
- as pistas da praça vieram junto;
- recuperar a Música faz a vitrola entrar e o objetivo passar a "siga o caminho até a Torre".

Passou na primeira execução. Não foi preciso corrigir nada.

## Som das portas

- `SFX_door.wav`: rangido curto de madeira e trinco, de 0,55 s, gerado por `generate_placeholder_sfx.py door`.
- `SceneExit` ganhou o evento `Leaving`, disparado logo antes do fade de saída.
- O `DoorSfx`, no objeto `PlazaAudio`, que é do setup, ouve todas as saídas da cena e toca o som pelo canal de efeitos. Assim as instâncias do prefab `Door` da Fernanda não ganham overrides.
- O `Ui04Setup` liga o som na V2, no portão norte, e na Cafeteria, na porta de volta. Regerar as duas cenas não acrescentou nem removeu objetos.

## Resultados

- **EditMode:** 139/139.
- **PlayMode da Cafeteria, portas, UI e áudio:** 58/58. Entre eles, `CrossingADoorPlaysTheDoorSoundBothWays` atravessa as duas portas e confere um `SFX_door` em cada, no início do fade.
- **Build de macOS:** `Succeeded`, 0 erros. O app abriu sem erros no `Player.log`.

## Pendente

- Ouvir o som no build (Marcos).
- Os sons definitivos da Sprint 6 substituem o `SFX_door.wav` mantendo o nome.
