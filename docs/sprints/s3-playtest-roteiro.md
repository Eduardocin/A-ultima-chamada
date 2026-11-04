# Playtest da Sprint 3 — roteiro (S3-MA-06)

Data prevista: sexta, 06/11/2026. Duas pessoas de fora do grupo, uma de cada vez. Spec: [UI03-PLAYTEST](../specs/ui-03-s3.md).

O objetivo é responder às duas perguntas do GDD sobre o Vertical Slice da Praça:
1. **"Eu sei o que preciso fazer?"**
2. **"Eu quero descobrir o que aconteceu?"**

## Antes de começar

- Use o build mais recente da `development` (macOS ou Windows), não o Editor.
- Use fones ou caixa de som com volume confortável, porque a música e os sons fazem parte do teste.
- Diga só isto: *"É um jogo de exploração. Use WASD ou as setas para andar, E para interagir e ESC para pausar. Jogue até achar que acabou. Pense em voz alta, se puder."*
- Não explique a história, os objetivos nem o que é a carta, a memória ou o portão.
- Uma pessoa do grupo observa e anota. A outra fica em silêncio. Só ajude se a pessoa ficar travada por mais de 3 minutos, e anote que ajudou.
- Cronometre do início até o portão abrir.

## O que observar durante o jogo

Anote o momento (minuto) de cada item:

- **Primeiros 30 segundos:** a pessoa entende como andar e interagir? Lê o objetivo na tela?
- **Pistas e memória:** acha a carta? Acha as duas pistas? Entende o cartão de memória quando ele se expande?
- **Caio:** volta para falar com ele depois de juntar as pistas, sem ajuda?
- **Cartão de memória:** lê os trechos ("Uma praça e um sino…")? Comenta a frase completa quando ela aparece?
- **Recuperação:** percebe a praça mudando (a fonte voltando a correr, os postes acesos, o sino e a música)?
- **Portão:** percebe que ele abriu? Vai até ele?
- **Onde trava:** lugares em que anda em círculos, falas que pula sem ler, objetos em que tenta interagir e não consegue.
- **Pausa:** usa o ESC? A pausa abre e fecha sem atrapalhar o diálogo?
- **Som:** comenta a música, os passos ou os sons de pista? Percebe que a praça começa só com vento e que a música entra quando a memória volta?
- **Bugs:** qualquer travamento, personagem preso, texto cortado ou som estranho.

## Perguntas depois de jogar

Faça as perguntas nesta ordem, sem sugerir respostas:

1. Em uma frase, o que você fez no jogo?
2. **Você sabia o que precisava fazer?** Em algum momento ficou perdido? Onde?
3. **Você quer descobrir o que aconteceu?** O que você acha que aconteceu na praça? E com o rapaz do banco e o amigo que sempre chegava atrasado?
4. Teve algum momento de que você gostou mais? E algum chato ou confuso?
5. O que achou da música e dos sons? Percebeu quando a música começou?
6. De 1 a 5, quanto você jogaria a próxima parte?

## Anotações

| Item | Jogador 1 | Jogador 2 |
| --- | --- | --- |
| Plataforma (macOS/Windows) | | |
| Tempo até o portão abrir | | |
| Precisou de ajuda? Onde? | | |
| Achou a carta sozinho? | | |
| Achou as duas pistas sozinho? | | |
| Voltou ao Caio sem ajuda? | | |
| Usou a pausa? | | |
| Percebeu a música entrar? | | |
| Percebeu a fonte e o sino? | | |
| Leu a frase do cartão? | | |
| "Sei o que preciso fazer?" (resposta) | | |
| "Quero descobrir o que aconteceu?" (resposta) | | |
| Nota de 1 a 5 | | |
| Bugs vistos | | |
| Frase marcante | | |

## Depois do playtest

- Registre os resultados em `docs/sprints/s3-playtest-resultados.md`, com as duas tabelas e uma lista de problemas por prioridade.
- Abra uma tarefa para cada problema que impede terminar o jogo (softlock, objetivo invisível) antes da integração da semana seguinte.
