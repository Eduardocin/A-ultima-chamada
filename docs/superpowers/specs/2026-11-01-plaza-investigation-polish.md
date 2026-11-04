# Praça — clareza das pistas, aceno e borboletas

Escopo aprovado pelo usuário em 2026-11-01. Correção explícita: quem acena parado é **Caio**; a caminhada de Elias não faz parte desta alteração.

- POL-01: distribuir a investigação entre entrada, banco inferior, fonte e Caio. Carta perto da entrada; o banco `InvestigationBench` da parte inferior recebe o bilhete; fotografia junto à fonte. O banco perto de Caio volta a ser cenário.
- POL-02: aura discreta e pulsante nas três pistas ainda não descobertas; bilhete visível no banco investigável para distingui-lo dos outros. O destaque termina quando a respectiva pista é registrada.
- POL-03: Caio permanece no lugar, acena com o braço e descansa entre os acenos. Mesma identidade, altura e colisor. Manter a movimentação de Elias.

Aceite adicional de POL-03 após o feedback: os pés devem manter a mesma posição visual em todos os quadros. A folha gerada desloca o desenho entre células; compensar pelos pivôs individuais, preservando a posição do quadro de descanso e os IDs dos sprites.
- POL-04: borboletas só aparecem no After. Em jogo, a autoridade é `InvestigationState.IsRecovered(Amizade)`; no Editor, seguir a prévia Before/After.
- POL-05: aumentar de 12 para 32 borboletas em oito grupos. Todas as partes, inclusive asas duplicadas existentes, devem obedecer à visibilidade e ao movimento.

Regras preservadas: três pistas `fragment`, `note`, `photo` → Caio → Amizade; portão norte na posição escolhida pelo usuário. Não alterar telhados, pacotes, câmera ou física do jogador.

Diagnóstico: Garden3 possui sete renderers extras ausentes da lista serializada. Em execução Before esses sete continuavam ativos. Os outros grupos desligavam corretamente.

Validação acordada: inspeção de referências/capturas e observação breve dos componentes alterados em Play Mode; sem percurso pelo jogo, Test Runner ou regressão ampla. Registrar limitações e evidência no plano.
