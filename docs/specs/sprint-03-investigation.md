# S03 — Investigação

Status: autorizada pelo usuário em 2026-10-16; ver [ADR-003](../decisions/ADR-003-sprint-02-03-investigation.md).
Fonte: [visão do produto](../product/vision.md), sprint 3 — "Reconstruir memória e associar ao NPC".
Depende de: [S02](sprint-02-memories-clues.md).

## Intenção e sucesso

Reunidas as pistas necessárias, o jogador reconstrói uma memória conversando com o NPC associado; o estado registra a memória recuperada e o diálogo do NPC muda.

## Requisitos e critérios de aceite

### S03-REQ — Memória e requisitos

- `MemoryData` (id, título, pistas exigidas, id do NPC associado) é conteúdo imutável em runtime.
- A reconstrução só é possível após descobrir o fragmento da memória e todas as pistas exigidas (S2-FE-01 / ADR-006, aprovado em 2026-10-27).
- Memória sem pistas exigidas é considerada pronta somente após sua descoberta (caso limite explícito).

Aceite: testes EditMode de pronto/não pronto e caso sem requisitos.

### S03-REC — Reconstrução

- `TryReconstruct` recupera a memória uma única vez, só para o NPC associado; repetir, NPC errado ou pistas faltando retornam falso sem alterar o estado.
- Evento de memória recuperada e atualização do HUD ("Memória: não descoberta / descoberta / pronta para reconstruir / recuperada").

Aceite: testes EditMode de sucesso, repetição, NPC errado, pistas faltando e evento.

### S03-NPC — NPC investigador

- Antes da descoberta da memória, o NPC usa o estágio sem pistas, mesmo que as pistas já tenham sido examinadas. Após a descoberta, conversar escolhe o diálogo por estágio: sem pistas, parcial, pronto, recuperada.
- No estágio pronto o prompt vira "Mostrar pistas"; o diálogo da memória abre e a memória é recuperada somente se o diálogo abrir.
- Depois de recuperada, o NPC usa o diálogo final.

Aceite: testes EditMode da seleção de estágio; PlayMode do fluxo completo.

### S03-INTG — Integração na PracaTeste

- Banco e Fotografia (pistas), Caio (NPC associado), HUD; fluxo completo jogável sem erros no Console.

Aceite: teste PlayMode de ponta a ponta e verificação visual; roteiro humano pendente.

## Fora desta sprint

Transformação visual da praça e desbloqueio da Cafeteria (sprint 4), segunda memória, persistência.
