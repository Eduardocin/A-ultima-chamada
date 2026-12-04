# Playtest do jogo completo — roteiro (S3-MA-06 e S5-MA-05)

Duas pessoas de fora do grupo, uma de cada vez. Estende o [roteiro da Sprint 3](s3-playtest-roteiro.md) à Cafeteria, à Torre e ao final. Perguntas do GDD: **"Eu sei o que preciso fazer?"** e **"Eu quero descobrir o que aconteceu?"**. A S5-MA-05 acrescenta: **o jogador entende os controles?**

## Antes de começar

- Use o zip mais recente de `Builds/`, com `81d934a` no nome. **Os outros não servem:** os sem sufixo, de 26/11, não têm a Torre, e os `bb6ea6a` não têm as correções do PR 26 (o de macOS também tem a assinatura inválida, BUG-025).
- Antes da primeira pessoa, jogue você mesmo do menu ao fim.
- Confirme que o som está ligado, de preferência com fone.
- Diga só: *"É um jogo de exploração. Jogue até achar que acabou. Pense em voz alta, se puder."* **Não explique os controles.** Se a pessoa ficar travada neles por 1 minuto, explique e anote.
- Uma pessoa do grupo observa. Ajude só depois de 3 minutos de trava, e anote onde.
- Anote o minuto em que cada área termina.

## O que observar

| Área | Caminho esperado (não conte ao jogador) | Observe |
| --- | --- | --- |
| Menu | Jogar, vídeo de introdução | Acha o volume em Opções? Pula o vídeo? |
| Praça | Carta, bilhete no banco e fotografia; falar com Caio; portão norte | Percebe a praça mudar? Vê que o portão abriu? |
| Cafeteria | Foto, disco na vitrola e partitura; falar com Dona Marta | Percebe que começa sem música e que ela volta? |
| Volta à praça | Sair da Cafeteria e ir ao portão sul, da Torre | Sabe para onde ir? (ponto mais provável de se perder) |
| Torre | Pergunta ensaiada, ampulheta e retratos; falar com Helena | Entende a revelação? Volta à entrada para sair? |
| Final | Texto, créditos, voltar ao início | Percebe que acabou? Pula os créditos? |

**Controles (S5-MA-05):** quanto demora para andar e para usar o E? Descobre sozinho o Esc e o M (quadro de memórias)?

**Colisões:** anote em separado. O PR #25 muda os colisores e pode resolver algumas.

## Perguntas depois de jogar

Nesta ordem, sem sugerir respostas:

1. Em uma frase, o que você fez no jogo?
2. **Você sabia o que precisava fazer?** Onde ficou perdido?
3. **Você quis descobrir o que aconteceu?** O que você acha que aconteceu em Aurora, e por quê?
4. Quem são Caio, Dona Marta e Helena para o Elias?
5. Como se faz para andar, interagir, pausar e ver as memórias?
6. O que achou da música e dos sons? Algo alto ou baixo demais?
7. Um momento de que gostou e um chato ou confuso.
8. De 1 a 5, quanto você recomendaria o jogo?

## Anotações

| Item | Jogador 1 | Jogador 2 |
| --- | --- | --- |
| Plataforma e arquivo do build | | |
| Tempo: Praça / Cafeteria / Torre / total | | |
| Terminou sem ajuda? Onde precisou? | | |
| Achou sozinho: andar / E / Esc / M | | |
| Achou o caminho até a Torre? | | |
| Entendeu a revelação da Helena? | | |
| "Sei o que preciso fazer?" | | |
| "Quero descobrir o que aconteceu?" | | |
| Sons altos ou baixos demais | | |
| Colisões estranhas (onde) | | |
| Outros bugs | | |
| Nota de 1 a 5 | | |

## Depois

Registre em `docs/sprints/s5-playtest-resultados.md`. O que impede terminar o jogo vira bug P1 em [bugs.md](../qa/bugs.md).
