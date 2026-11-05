# ADR-007 — Água animada local da fonte

Data: 2026-10-27. Status: aceita pela aprovação explícita da spec e de sua execução nesta sessão.

## Contexto

O usuário pediu água visivelmente caindo, respingos maiores e posterior integração à praça. O spike em Unity demonstrou quatro filetes, brilho mascarado e partículas. O projeto ainda não possui transformação de mundo por memória em gameplay.

## Decisão

Integrar a apresentação à fonte de `PlazaTerrainV2Prototype`, condicionada ao sprite After existente, com referências serializadas locais. Gotas 0,07–0,13 e anéis 1,6. Assets próprios sem dependência experimental, sem substituir a arte/material-base/física. A cena entregue permanece salva em Before. Agrupar a renderização com a fonte para respeitar profundidade do personagem.

GIF é evidência de execução, não asset de animação importado. Foram considerados GIF/sprites externos e manter só o brilho; escolheu-se o efeito Unity já experimentado, sem arte nova ou dependência adicional.

## Consequências e verificação

O efeito não decide progressão nem memória. Seu gatilho local acompanha a apresentação do sprite; um sistema de transformação futuro poderá controlar essa apresentação. Alterações nas proporções do sprite exigem rever a máscara e os pontos dos filetes. Os requisitos WATER-01..07 e suas evidências estão em `docs/specs/aurora-fountain-water.md` e `docs/aurora-fountain-water-evidence.md`. A decisão aprovada não significa aceite visual final: a finalização registrada nas evidências continua pendente.
