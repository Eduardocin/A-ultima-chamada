# UI08 — Opção de volume e música da tela de início

Status: aprovada pelo Marcos em 2026-11-16 ("Aprovo todas"), com as seis propostas da seção de decisões.
Fonte: tarefas S6-MA-04 ("Mixagem de volumes e opção de volume no menu") e S6-MA-02 ("Músicas por área (Praça, Cafeteria, Torre, menu e final)"), da página da Sprint 6 no Notion. Elas são adiantadas porque não dependem de nenhum outro eixo. A mixagem fina fica para quando os sons definitivos chegarem. Base: [UI03](ui-03-s3.md) (`AudioManager`, pausa), [UI04](ui-04-fluxo-v2.md) (tela de início) e [UI07](ui-07-ending.md).

## Intenção e sucesso

Quem joga precisa conseguir baixar a música ou os sons, e a tela de início é hoje a única parte do jogo sem música. Sucesso: na tela de início e na pausa há controles de volume que valem para o jogo inteiro, ficam guardados entre partidas e funcionam só com o teclado; e a tela de início tem música.

## Fatos verificados (`development` em `59401f2`, 2026-11-16)

- **`AudioManager`:** tem três canais com volume próprio, música (0,7), ambiente (0,25, que a praça sobe para 0,35) e efeitos (1). Também tem o `MusicDuck`, que a pausa, o vídeo e o fade usam para abaixar a música. Não existe nenhum ajuste do jogador.
- **Pausa:** tem só Continuar e Sair. **Tela de início:** tem só Jogar e Sair.
- **A tela de início não tem `AudioManager` nem música.** Todas as outras áreas têm música: a praça, a Cafeteria, a Torre (pronta para ligar) e o final.
- **Faixa sem uso:** o `MUS_plaza_base.wav`, a base da praça sem os sinos, existe no projeto desde a UI03 e não toca em nenhuma cena.
- **Nada é salvo em disco hoje.** A regra do projeto é não persistir estado de partida alterando assets. A S4-IA-02 manteve a sessão só em memória.

## Requisitos e critérios de aceite

### UI08-VOLUME — Volume da música e dos sons

- **Dois controles**, "Música" e "Sons", de 0 a 100% (decisão 2):
  - "Música" multiplica o canal de música;
  - "Sons" multiplica o ambiente e os efeitos.
  - Os volumes de cada cena, como o 0,35 do vento, continuam valendo, e o controle do jogador multiplica por cima.
- **Onde ficam:** na pausa, abaixo de Continuar e Sair, e na tela de início, num painel "Opções" (decisão 3).
- **Teclado:** setas para cima e para baixo escolhem a linha, e setas para os lados mudam o valor em passos de 10%. O mouse também funciona.
- **Guardado entre partidas** em `PlayerPrefs`. É uma preferência do jogador, não estado de partida (decisão 4).
- A mudança vale na hora, em todas as cenas, sem reiniciar.

Aceite:
- **EditMode:** a conta do volume final, de cena × jogador × abaixamento, e a leitura e gravação da preferência, com valores fora da faixa ajustados a 0–1.
- **PlayMode:** mexer no controle na pausa muda o volume tocando; o valor continua depois de trocar de cena.
- **Playtest:** o Marcos ajusta os dois controles com o teclado.

### UI08-MENU — Música da tela de início

- A tela de início ganha um `AudioManager` e toca o `MUS_plaza_base` desde a abertura, com fade de 2 s (decisão 5).
- Ao clicar em Jogar, a música abaixa até sumir durante o vídeo de introdução, que já usa o `MusicDuck`, e some no fade para a praça.

Aceite: **PlayMode:** a `Title` abre com o `MUS_plaza_base` tocando e, ao clicar em Jogar, a música abaixa.

## Decisões para o Marcos

1. **Escopo.** O controle de volume (S6-MA-04, sem a mixagem fina) e a música do menu (parte da S6-MA-02). A mixagem final fica para quando os sons definitivos chegarem. Proposta: aprovar assim.
2. **Quais controles.** Proposta: dois, "Música" e "Sons" (o ambiente e os efeitos juntos). Alternativa: três, com "Música", "Ambiente" e "Efeitos".
3. **Onde ficam.** Proposta: na pausa, direto no painel, e na tela de início, num botão "Opções". Alternativa: só na pausa.
4. **Guardar a preferência.** Proposta: sim, em `PlayerPrefs`. É uma preferência, não um save de partida.
5. **Música do menu.** Proposta: o `MUS_plaza_base`, a base da praça sem os sinos, que já existe e não é usada. Ela anuncia a praça "antes" da memória, e os sinos só aparecem quando a Amizade volta. Alternativa: uma faixa nova, só para o menu.
6. **Branch.** Proposta: a mesma `feature/ui-s6-adiantamento` do ajuste das portas, com um PR único para os dois.
