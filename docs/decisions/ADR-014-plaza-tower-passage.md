# ADR-014 — Passagem da Praça para a Torre

Data: 2026-11-25
Status: aceita pelo usuário em 2026-11-25
Requisito: S06-ENTRY

## Contexto

O PR #22 contém a Torre, mas o jogador não consegue alcançá-la a partir das cenas anteriores. A porta existente entre Praça e Cafeteria já cumpre o retorno nos dois sentidos e não deve assumir o destino da Torre.

## Escolha

Criar um segundo portão no sul da Praça, distante do acesso à Cafeteria, fechado antes da recuperação de Música e aberto depois. A travessia usa o prefab `Door` e `SceneTravelSession`, com chegada interna no sul da Torre. Mover o spawn inicial da Praça para o espaço entre Caio e a fonte, sem deslocar o marcador de retorno da Cafeteria.

## Alternativas consideradas

- Usar a porta da Cafeteria como saída para a Torre: contraria a ida e volta Praça ↔ Cafeteria aprovada em ADR-012.
- Colocar a nova saída junto ao portão norte: deixaria as duas passagens próximas; o usuário escolheu o sul da Praça.

## Consequências

Abrir apenas a largura do novo portão na borda sul, preservar o restante do perímetro e verificar que o spawn central não ativa gatilhos nem sobrepõe colisores. A soleira da Torre continua condicionada à memória final conforme S06-EXIT. O retorno da Torre à Praça não faz parte desta decisão.
