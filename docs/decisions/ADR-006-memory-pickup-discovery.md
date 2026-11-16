# ADR-006 — Descoberta de memória por MemoryPickup

Data: 2026-10-27. Status: aceita. O usuário autorizou a abordagem recomendada (“faça o recomendado”) e aprovou o plano (“plano aprovado”). Fonte técnica: PDF `Última Chamada (1).pdf`, seções 8–12 e 28.

## Contexto

O PDF distingue fragmento encontrado (DISCOVERED) de recuperação (RECOVERED). A implementação anterior tratava a Carta rasgada como terceira pista. S2-FE-01 exige componente próprio para coleta. O trabalho entre eixos preserva IInteractable e mantém estado fora dos dados de conteúdo.

## Escolha

- `UltimaChamada.Interaction.MemoryPickup` coleta o fragmento por interação, exibe texto e feedback provisórios, oculta o sprite e impede coleta repetida.
- Estender o componente de cena `InvestigationState` com `bool DiscoverMemory(MemoryData)`, `bool IsDiscovered(MemoryData)` e `event Action<MemoryData> MemoryDiscovered`. Retorno falso para conteúdo inválido ou repetido; uma descoberta publica MemoryDiscovered e Changed uma vez, sem MemoryRecovered.
- Reconstrução requer descoberta e todas as pistas, inclusive para memória sem pistas ou pistas obtidas antes do fragmento. NPC e HUD respeitam esse pré-requisito.
- Carta descobre Amizade, sem contar como pista. Banco e fotografia permanecem as duas pistas. MemoryRecovered continua sendo o gatilho de transformação e portão.
- Preservar IDs e GUIDs. O nome técnico do prefab permanece ClueLetter para evitar movimentação desnecessária. Clue_fragment.asset permanece como conteúdo legado sem uso neste fluxo.

## Alternativas

Renomear ClueInteractable inteiro afetaria pistas comuns. Manter carta apenas como pista não cumpriria a distinção do documento. Criar MemoryManager paralelo duplicaria estado e ampliaria esta task; a extensão mínima do estado existente foi aprovada.

## Consequências

Substitui a escolha da terceira pista na ADR-004 e acrescenta pré-requisito aos critérios S03-REQ/REC. A equipe deve revisar esse contrato com o eixo Sistemas antes da integração por Marcos; não há push ou merge implícitos. Os cinco estados completos do PDF e os demais gerenciadores permanecem fora desta task. PDF não precisa de correção conceitual; um adendo técnico pode registrar APIs, propriedade dos arquivos e aceite após revisão da equipe.

Requisitos: S2-FE-01-A a F; S02-CLUE/HUD, S03-REQ/REC/NPC, S04-FRAG/OBJ/FEED/LOOP. Evidências novas em `docs/sprints/sprint-02-fe-01-progress.md`; relatórios históricos não são reescritos.

## Ajuste aprovado para a Praça — 2026-11-01

O usuário escolheu seguir os documentos corretos da Sprint 2: Carta rasgada (`fragment`), Bilhete no banco (`note`) e Fotografia da fonte (`photo`) são as três pistas exigidas para Amizade. Nas cenas da Praça, `MemoryPickup` mantém a descoberta da memória e, quando configurado com `ClueData`/`ClueManager`, também registra `fragment`. Assim, os componentes e as cenas antigas sem essa configuração preservam o contrato original. Na V2, a saída e a fala adaptada de Caio apontam ao portão norte, preservando a decisão do usuário; `PracaTeste` conserva sua saída sul. O desbloqueio permanece ligado a `MemoryRecovered`.
