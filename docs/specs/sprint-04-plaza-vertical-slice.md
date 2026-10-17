# S04 — Vertical slice da Praça

Status: autorizada pelo usuário em 2026-10-16 ("FAÇA" após a proposta de escopo); decisões em [ADR-004](../decisions/ADR-004-sprint-04-plaza-slice.md).
Fonte: [visão do produto](../product/vision.md), sprint 4 — "Core loop completo em uma área". Depende de [S02](sprint-02-memories-clues.md) e [S03](sprint-03-investigation.md).

## Intenção e sucesso

Na cena `PracaTeste`, o jogador cumpre o ciclo completo sem ajuda externa: encontra o fragmento inicial, investiga o banco e a fotografia, reconstrói a memória com o Caio, vê a praça se transformar e passa pelo portão que leva à Cafeteria.

## Requisitos e critérios de aceite

### S04-FRAG — Fragmento inicial

- Uma "Carta rasgada" é a terceira pista, coletável, perto do ponto de partida. A memória Amizade passa a exigir as três pistas (ajuste de conteúdo de S03).

Aceite: PlayMode — três pistas necessárias; a carta desaparece ao ser coletada.

### S04-OBJ — Próximo passo claro

- O HUD mostra uma linha "Objetivo:" derivada só do progresso (função pura): sem pistas, parcial com contagem, pronto (mostrar ao Caio), recuperada (atravessar o portão).
- Alterado por [UI01-OBJ](ui-01-memory-card.md#ui01-obj--objetivo-sem-contagem) em 2026-10-17: sem contagem no estágio parcial e sem citar o Caio no estágio pronto.

Aceite: EditMode da função; PlayMode do texto em cada estágio.

### S04-FEED — Feedback

- Uma notificação temporária aparece ao descobrir pista ("Pista descoberta: <título>") e ao recuperar a memória ("Memória recuperada: <título>"); mensagens enfileiram e expiram por tempo não escalado.

Aceite: EditMode da formatação e da fila/expiração; PlayMode: aparece após descobrir.

### S04-TRANS — Transformação da praça

- Fonte e dois postes trocam do sprite "antes" para o "depois" (fonte restaurada, postes acesos) quando a memória é recuperada; se já recuperada ao ativar, nasce no estado "depois". Antes disso permanecem no estado "antes".

Aceite: PlayMode antes/depois; captura de tela.

### S04-GATE — Desbloqueio

- Um portão bloqueia a saída sul. Trancado: colisor ativo e examinar mostra uma fala de pista ("trancado"). Ao recuperar a memória: sprite aberto, colisor desativado, deixa de ser interativo.

Aceite: PlayMode — jogador não passa antes, passa depois; examinar abre o diálogo trancado.

### S04-LOOP — Ciclo completo

- Teste de ponta a ponta: fragmento → banco → fotografia → Caio → transformação → portão aberto, com o objetivo atualizando em cada etapa.

## Fora desta sprint

Cena e conteúdo da Cafeteria (sprint 5), áudio e substituição final de arte (sprint 7), persistência, nova memória.
