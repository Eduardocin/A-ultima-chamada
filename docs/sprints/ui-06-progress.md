# UI06 — Música provisória da Torre e do final: execução e evidências

Data: 2026-11-06. Unity 6000.5.9f1. Spec: [UI06](../specs/ui-06-musicas-torre-final.md). Branch `feature/ui-s5-musicas`, a partir da `feature/ui-s4-memorias` (PR #12 aberto, decisão 8).

**Status: implementada e testada sem a Torre.** O que depende da cena do Eduardo e da memória da Iasmin está em "Pendente".

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI06-TOWER | `AMB_tower` (vento forte e zumbido de 45/46 Hz) e `AMB_tower_recovered` (o mesmo vento, amostra a amostra, com a cidade ao fundo e um sino distante), em loops de 12 s. A Torre usa o `PlazaMusic` sem faixa base | PlayMode `Ui06TowerTests` (3): começa só com o vento, o tema entra com fade junto com a cidade, uma memória anterior não o dispara, e com vídeo ele espera o fim do vídeo |
| UI06-THEME | `MUS_final`, com 16 compassos de 3/4 a 80 BPM (36 s). Nos compassos 1–8, a progressão da praça com o arpejo de sinos. Nos 9–16, a valsa da Helena inteira, com os mesmos sinos. Pico 0,85, PCM sem normalização | PlayMode `Ui06TowerTests.TheThemeLoopsOnWholeBarsWithoutClipping` |
| UI06-SETUP | O `ConfigureCafeteria` virou um caso de `ConfigureArea`. O `ConfigureTower()` usa `Assets/Scenes/Tower.unity`, a memória `final` e o HUD com Amizade, Música e Final, com a frase "suba até o alto da Torre" | Teste de autoria abaixo |

## Resultados

- **Gerador:** `generate_placeholder_sfx.py tower` escreve só os três arquivos novos. Os da praça e da Cafeteria não mudaram.
- **Teste de autoria** (`Ui05Smoke`, fora do repositório), numa cópia temporária da V2:
  - a Cafeteria recusa sem a cena e sem a `Memory_music`, liga o mesmo cabeamento da UI05 (agora conferindo também as frases de pronta e de recuperada) e é idempotente;
  - a Torre recusa sem a cena ("The Torre comes from S5-ED-01"). Com uma `final` temporária, o `PlazaMusic` ouve a `final`, sem faixa base, com o tema, o vento e a cidade; o HUD tem 3 memórias, a da Música mantém as suas frases e a da Torre fica sem frase de pronta (decisão 6).
- **PlayMode de UI e áudio** (UI03 a UI06, música, áudio, SFX e fluxo de investigação): 48/48, com os 4 testes novos.
- **EditMode e rodada completa de PlayMode:** não refeitas. A UI06 não muda código de runtime nem cenas versionadas, só o script de autoria, o gerador e os áudios novos.

**Áudio:** em 2026-11-06 o Marcos ouviu os três áudios provisórios e aprovou: "Soou bem".

## Pendente

- **Ligar na Torre:** rodar `Ui04Setup.ConfigureTower` quando existirem a cena da Torre (Eduardo, S5-ED-01; se o nome não for `Tower`, trocar a constante) e a memória final com o ID `final` (Iasmin, S5-IA-01; se o ID for outro, trocar `FinalId`).
- **Tela de encerramento:** o `MUS_final` entra junto com a S5-MA-01. Para isso, basta um `PlazaMusic` sem memória e com o tema como faixa base.
- **Theo:** vídeo da memória final (`Assets/Video/VID_memory_final.webm`, opcional), frase de pronta da Torre e o sino "diferente" (decisão 7).
