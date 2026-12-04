# UI12 — Ajustes depois do PR 25

Status: **aprovada pelo Marcos em 2026-12-01** ("Aprovo, implementa"), com as cinco propostas da seção de decisões.

> **Correção de 2026-12-01, durante a implementação:** o fato sobre o HUD estava errado. A Torre desliga a linha de objetivo do HUD (`showObjectiveLine: 0`), então "Objetivo: saia da Torre." não aparece na tela. O que o jogador vê é o banner de objetivo (`ObjectiveBannerView`, autoria do Eduardo, sem script): "A memória final foi restaurada.". A parte visível do UI12-END e a decisão 1 voltaram para o Marcos, que decidiu em 2026-12-01: o banner passa a "Examine o sino." ("Examine o sino").
Fonte: reteste da `development` depois do merge do PR 25 (2026-12-01, 21h03). Pedido do Marcos: "Sim, escreve a spec", para corrigirmos o que não depende de decisão do Eduardo e da Fernanda. Base: [UI06](ui-06-musicas-torre-final.md), [UI07](ui-07-ending.md), spec `sprint-06-tower.md` (S06-ENDING-ALTAR) e `plaza-gate-after.md`.

## Intenção e sucesso

O PR 25 mudou o final: agora se chega ao Ending pelo sino da Torre, e a porta sul leva de volta à praça. O resto do jogo precisa acompanhar, e os portões restaurados precisam continuar sólidos nas colunas. Sucesso: o jogador é guiado até o sino, os testes descrevem o jogo atual e só sobram as falhas que dependem de decisão dos donos.

## Fatos verificados (`development` em `6e1d9ad`, 2026-12-01)

- **Testes:** EditMode 193/193. PlayMode sem janela 334/351, com 2 pulados de propósito e 15 falhas: as 10 conhecidas, que só passam com janela, e 5 novas.
- **Final pelo sino (S06-ENDING-ALTAR):** "Examinar sino" abre uma fala; depois da memória final, a fala seguinte oferece "Concluir a história", que leva ao Ending. A porta sul da Torre leva à praça.
  - `TowerEndingTests.LeavingTheTowerAfterTheMemoryReachesTheEnding`, nosso, espera chegar ao Ending pela porta e falha.
- **HUD:** depois da memória final, os dados do HUD da Torre dizem "Objetivo: saia da Torre.", mas essa linha não aparece (ver a correção acima). O banner mostra "A memória final foi restaurada.".
- **Script de autoria:** `Ui04Setup` ainda tem `ExitTarget = Ending` na Torre. Rodá-lo de novo recriaria a saída para o Ending e desfaria o design novo.
- **Portões restaurados:** com Amizade recuperada, o `MemoryGate` usa o sprite aberto After e desativa `OpenPosts` inteiro, com os `BoxCollider2D` de `LeftPost` e `RightPost`. Antes do PR 25, cada coluna bloqueava 0,45 unidade. A `plaza-gate-after.md` diz que nenhum collider foi alterado. Nenhum teste cobre isso.
- **Texto da spec:** a tabela da `plaza-gate-after.md` diz "Amizade e memória da Torre", mas o portão inferior abre com a memória da Música.
- **Pista da mesa da Torre:** a mesa e as "Fotos emolduradas" foram para o fundo da sala. `TowerVisualRevisionSceneTests.MovedClues_RemainReachableAndExistingFlowCompletes` exige 0,75 de distância e falha. Pela regra real do `PlayerInteraction` (ponto 0,5 à frente, raio 1,25), o Elias seleciona a pista em (6; 2,4) olhando para cima e interage. Verificado com um teste temporário, já removido.
- **Ficam com os donos:** lojas com colisão de 2,2 de altura (`PlazaBuildingsTests.OnlyBaseCollides` e, com janela, `TerrainV2LiveWalks`); 62 árvores pareadas (`RestorationChangesFountainAndEveryTree`); o Elias voltar a olhar para baixo ao ser reativado (`EliasWalkTests.DiagonalTie…`).

## Requisitos e critérios de aceite

### UI12-END — Final pelo sino no nosso eixo

- Depois da memória final, o banner de objetivo da Torre mostra "Examine o sino.", e os dados do HUD dizem "Objetivo: examine o sino." (a linha não aparece, mas fica coerente).
- `Ui04Setup` deixa de ligar a porta da Torre ao Ending e passa a escrever o objetivo novo. Rodar o script não recria a saída para o Ending.
- O tema final continua do sino até o Ending. A porta para a praça mantém o som de porta.
- A mudança na cena vem do script. Ela só pode tocar a linha do objetivo.

Aceite:
- **PlayMode, na Torre real:** depois da memória final, o banner mostra o objetivo novo. Examinar e concluir pelo sino leva ao Ending, com `MUS_final` tocando. Sair pela porta toca `SFX_door` e leva à praça.
- **EditMode:** os dados do `Ui04Setup` não têm saída da Torre para o Ending.
- **Git:** o diff da `Tower.unity` se limita aos dois textos de objetivo.

### UI12-GATE — Colunas sólidas nos portões restaurados

- Quando o portão abre com o sprite After, `OpenPosts` continua ativo, com os colliders. Só os `SpriteRenderer` dentro dele são desligados, porque a arte After já desenha as colunas.
- Sem mudança na cena e nos outros estados: fechado, aberto Before e o bloqueio central.

Aceite: **PlayMode, na V2 real:** com Amizade recuperada, as colunas do portão norte bloqueiam (colliders ativos) e não aparecem duas vezes (renderers desligados). Com as duas memórias, o mesmo vale para o portão inferior. Fechado, o bloqueio central segue ativo. O teste novo falha com o código atual.

### UI12-DOC — Texto da spec do portão

- Em `plaza-gate-after.md`, "Amizade e memória da Torre" passa a "Amizade e Música".

### UI12-REACH — Teste da pista com o alcance do jogo

- O teste da Torre passa a usar o alcance real do `PlayerInteraction` (distância à frente e raio lidos do componente). O resto do teste não muda: caminho físico, seleção da pista e conclusão da memória.
- *Precisão da implementação:* a última verificação do teste esperava o `MemoryGate` da porta aberto, mas a S06-RETURN-REV tirou esse portão. Ela passa a conferir o que a spec nova promete: nenhum portão na Torre e o sino disponível depois da memória.

Aceite: o teste passa na cena atual e falha se a pista ficar fora do alcance real (verificado afastando a pista num teste temporário).

### Resultado esperado

- EditMode passa. PlayMode sem janela fica só com as 10 conhecidas e as 3 que dependem dos donos. A rodada com janela fica para o final, como combinado.

## Fora do escopo

- Lojas, árvores e direção do Elias, até os donos responderem.
- Som no sino ao concluir (hoje não há som de porta nesse momento) e qualquer mudança de arte ou de colisão além das colunas.
- Ajuste dos menus ao fundo novo, que fica para outra tarefa.

## Decisões para o Marcos

1. **Texto do objetivo.** Proposta: "Objetivo: examine o sino.". Alternativa: "Objetivo: volte ao sino da Torre.".
2. **Correção das colunas.** Proposta: no `MemoryGate`, que vale para os dois portões e não mexe na cena. Alternativa: tirar os colliders de dentro de `OpenPosts` na cena, por script.
3. **Teste do Eduardo.** Proposta: ajustar o alcance, avisando no PR. Alternativa: deixar como está e pedir a ele.
4. **Donos.** Proposta: mandar as três perguntas com prazo amanhã (02/12), 12h. Sem resposta, o grupo decide na hora.
5. **Branch.** Proposta: `feature/ui-s7-pos-pr25`, a partir da `development` em `6e1d9ad`.

## Riscos

- **Mudar código da Fernanda:** o `MemoryGate` foi alterado no PR 25. A correção mantém o que ela fez e só preserva os colliders, e o PR avisa.
- **Rodar o script na Torre:** a cena mudou muito no PR 25. Por isso o aceite limita o diff ao objetivo.
- **Texto narrativo:** o objetivo novo é curto e segue o padrão dos outros, mas o Theo pode querer outro.
