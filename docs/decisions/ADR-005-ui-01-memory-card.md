# ADR-005 — UI01: cartão de memória no lugar do HUD de checklist

Data: 2026-10-17. Status: aceita com a aprovação da [spec UI01](../specs/ui-01-memory-card.md) pelo Marcos em 2026-10-17.

## Contexto

O HUD da investigação (S02-HUD) mostra "Pistas x/y", "[ ] ???" e o estado "bloqueada/pronta". O GDD pede que a interface transmita reconstrução de memória, não checklist, e a tarefa S2-MA-01 proíbe o "2/3". O protótipo foi revisado em um mockup com quatro estágios e por um revisor de UX, que apontou excesso de área ocupada, redundância de canais e o risco de o jogador se perder sem contagem.

## Escolhas

- Cartão compacto sempre visível, que se expande por alguns segundos a cada pista nova. É mais simples que abrir por contexto ou por tempo parado e não exige tecla nova.
- A frase vem de um fragmento por pista (`ClueData.memoryFragment`) e de uma frase final (`MemoryData.reconstructedText`). O roteirista escreve os textos e o código apenas os compõe.
- O progresso aparece por pedaços no ícone, sem dígitos.
- O estágio vem de `InvestigationNpc.SelectStage`, a mesma regra do NPC e do objetivo.
- A notificação de S04-FEED fica como está; o cartão não a substitui.
- O objetivo perde a contagem, e o estágio "pronto" deixa de citar o Caio.
- A fala final do NPC fica só na caixa de diálogo; o cartão doura e se recolhe.

## Alternativas consideradas

- Cartão grande fixo, com frase, lista e dica: ocupa área demais e transborda no estágio final.
- Cartão contextual com abertura por inatividade e versão completa no ESC: adiado; depende do menu de pausa.
- Remover a notificação de pista: rejeitado agora, porque altera um requisito aprovado (S04-FEED) sem ganho essencial.
- Um enum de estágio próprio da UI: rejeitado, porque duplicaria a regra existente.

## Consequências

- S02-HUD é substituído por UI01 e S04-OBJ perde a contagem.
- `InvestigationHudView` sai do projeto.
- `ClueData`/`MemoryData` (eixo Sistemas) ganham dois campos opcionais.
- Os testes que conferiam "Pistas x/y" são reescritos.

Requisitos afetados: S02-HUD, S04-OBJ, UI01-*.

## Atualização 2026-11-02

Com a ADR-006, a memória passa a ser descoberta pela carta antes das pistas. O cartão fica oculto até a descoberta, abre com um `openingFragment` próprio da `MemoryData` e mostra um pedaço por pista exigida. Detalhes no adendo da [spec UI01](../specs/ui-01-memory-card.md).
