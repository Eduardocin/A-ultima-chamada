# ADR-005 — Complementos FE-03, FE-04 e FE-05

Data: 2026-10-21. Status: aceita pelo usuário após revisão da proposta.

## Contexto

A lista da equipe exige paredes com Tilemap/Composite, limites da câmera e ponto de interação direcional. A Foundation usa paredes individuais, acompanhamento livre e ponto fixo. A spec original excluía limites de mapa.

## Escolha aprovada

Aplicar a [spec complementar](../specs/sprint-01-fe-03-04-05.md) em branch `codex/fe-03-04-05`, baseada em development. Converter as paredes da Foundation em Tilemap com CompositeCollider2D, acrescentar limites retangulares opcionais em CameraFollow e orientar o InteractionPoint pela intenção de movimento permitida, preservando a direção ao parar e o bloqueio por diálogo.

## Alternativas e consequências

Manter colliders individuais não atende FE-03. Introduzir Cinemachine adicionaria uma dependência desnecessária; manter o script existente atende FE-04. Orientação por velocidade física impediria virar contra paredes; intenção de entrada atende FE-05. Consulta circular deslocada preserva a seleção existente, sem criar cone de visão.

Foundation permanece com seu nome e atores; PracaTeste não será convertida em Tilemap. Os limites são opcionais nas outras cenas. Alterações locais preexistentes serão preservadas. Código/assets só serão declarados verificados após testes executados e registrados.
