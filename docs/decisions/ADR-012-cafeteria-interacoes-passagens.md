# ADR-012 — Interações e passagens da Cafeteria

Data: 2026-11-16
Status: aceita, revisada após teste visual em 2026-11-16
Requisitos: S4-FE-01, S4-FE-02, S4-FE-03, S4-FE-04.

## Contexto

A Cafeteria já contém vitrola, fotografia e partitura com interações, mas globo e baú são cenário. A ida da Praça para a Cafeteria existe; o retorno, o spawn por origem e o transporte de estado entre cenas não existem. A `EntranceDoor` atual é um `MemoryGate` da Música. Não há prefab `Door` no checkout.

## Escolha

Implementar as quatro tasks conforme a [spec aprovada](../specs/sprint-04-fe-cafeteria-interactions.md): globo e baú examináveis sem pista; texto da vitrola condicionado à fotografia; transporte das pistas e memórias da sessão entre Praça e Cafeteria; passagem separada de retorno; e prefab `Door` reutilizado nas duas direções. Preservar a `EntranceDoor` ligada à Música.

## Revisão aprovada após teste visual

O usuário mostrou que o gatilho de retorno junto à estante transportava o jogador longe de qualquer porta. Escolheu a `EntranceDoor` visível para o retorno à Praça. O trigger do prefab `Door` passa a ficar na base desse visual, e o `MemoryGate` e o bloqueador da Música saem dessa porta para permitir a passagem sem a memória. Essa revisão substitui a escolha anterior de preservar o bloqueio nessa porta. O caminho para a Torre continua fora desta entrega.

## Alternativas consideradas

- Esperar a S4-IA-02 para transportar estado: deixaria a ida/volta com perda de Amizade até a integração da equipe.
- Reaproveitar `EntranceDoor` como retorno: mudaria o papel do bloqueio da Música e o caminho planejado para a Torre.
- Manter passagens independentes sem prefab: não atenderia à S4-FE-04.

## Consequências

O transporte em runtime passa a cobrir parte da responsabilidade prevista para S4-IA-02. A implementação deve ser conciliada com o trabalho da equipe para que não existam duas fontes de progresso. Não há persistência em disco; um novo jogo começa sem o progresso anterior. As cenas e o prefab exigem edição pelo Editor e verificação em Play Mode.
