# ADR-004 — Sprint 4: vertical slice da Praça

Data: 2026-10-16. Status: aceita pelo pedido do usuário ("FAÇA"); detalhes escolhidos pelo agente, sujeitos a revisão.

## Escolhas

- O "fragmento" é a Carta rasgada, a terceira pista exigida pela memória Amizade (usa o sprite de carta da folha de itens).
- Transformação genérica por troca de sprite (`StateSpriteSwap`) reagindo a `MemoryRecovered`, em vez de sistema de estados visuais; é suficiente para antes/depois simples, como pede a visão.
- Desbloqueio por `MemoryGate` (portão físico com colisor), sem carregar a Cafeteria: a passagem aberta é o resultado verificável desta sprint.
- Objetivo como linha do HUD calculada por função pura do progresso, sem sistema de missões.
- Notificações como componente de UI simples, fila com expiração por tempo não escalado.

## Alternativas rejeitadas

Sistema de missões/objetivos com dados; animações de transformação; troca de cena ao cruzar o portão (depende da Cafeteria, sprint 5).

## Consequências

A arte "antes/depois" é recorte provisório da folha de referência (sprint 7). Requisitos afetados: S04-*; S03 passa a exigir três pistas no conteúdo da cena de teste.
