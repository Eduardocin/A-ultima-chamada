# S04 — Vertical slice da Praça

Status: autorizada pelo usuário em 2026-10-16 ("FAÇA" após a proposta de escopo); decisões em [ADR-004](../decisions/ADR-004-sprint-04-plaza-slice.md).
Fonte: [visão do produto](../product/vision.md), sprint 4 — "Core loop completo em uma área". Depende de [S02](sprint-02-memories-clues.md) e [S03](sprint-03-investigation.md).

## Intenção e sucesso

Na cena `PracaTeste`, o jogador cumpre o ciclo completo sem ajuda externa: encontra o fragmento inicial, investiga o banco e a fotografia, reconstrói a memória com o Caio, vê a praça se transformar e passa pelo portão que leva à Cafeteria.

## Requisitos e critérios de aceite

### S04-FRAG — Fragmento inicial

- A “Carta rasgada” é o fragmento coletável perto do ponto de partida, implementado com `MemoryPickup`. Coletá-la descobre Amizade; banco e fotografia são as duas pistas exigidas. Este ajuste aprovado em 2026-10-27 (S2-FE-01 / ADR-006) substitui a carta como terceira pista.

Aceite: PlayMode — descoberta da memória e duas pistas necessárias; a carta desaparece ao ser coletada, não aumenta a contagem de pistas e não recupera a memória. Obter as pistas antes da carta não libera reconstrução.

### S04-OBJ — Próximo passo claro

- O HUD mostra uma linha "Objetivo:" derivada só do progresso (função pura): antes de descobrir o fragmento, investigar após descoberta, pronto, recuperada (atravessar o portão).
- Alterado por [UI01-OBJ](ui-01-memory-card.md#ui01-obj--objetivo-sem-contagem) em 2026-10-17 e pelo adendo de 2026-11-02: sem contagem no estágio parcial e sem citar o Caio no estágio pronto.

Aceite: EditMode da função; PlayMode do texto em cada estágio.

### S04-FEED — Feedback

- Uma notificação temporária “Fragmento encontrado: <título>” aparece ao descobrir a memória; também aparece ao descobrir pista ("Pista descoberta: <título>") e ao recuperar a memória ("Memória recuperada: <título>"); mensagens enfileiram e expiram por tempo não escalado.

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
