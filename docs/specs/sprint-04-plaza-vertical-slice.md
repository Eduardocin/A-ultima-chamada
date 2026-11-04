# S04 — Vertical slice da Praça

## Conciliação aprovada do PR 8 — 2026-11-03

Na resolução dos conflitos, o usuário escolheu manter a interface atual do PR 8: HUD de checklist nas duas Praças, carta + bilhete + fotografia como três pistas, saída norte na V2 e sul na PracaTeste. Esta decisão prevalece sobre a substituição pelo cartão e as menções a duas pistas abaixo, para essas cenas. Componentes do cartão permanecem disponíveis para uso opt-in. Ver [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md). Não houve teste pós-integração pelo agente.

Status: autorizada pelo usuário em 2026-10-16 ("FAÇA" após a proposta de escopo); decisões em [ADR-004](../decisions/ADR-004-sprint-04-plaza-slice.md).
Fonte: [visão do produto](../product/vision.md), sprint 4 — "Core loop completo em uma área". Depende de [S02](sprint-02-memories-clues.md) e [S03](sprint-03-investigation.md).

## Intenção e sucesso

Na cena `PracaTeste`, o jogador cumpre o ciclo completo sem ajuda externa: encontra a Carta rasgada, investiga o banco e a fotografia, reconstrói a memória com o Caio, vê a praça se transformar e passa pelo portão sul que leva à Cafeteria.

## Requisitos e critérios de aceite

### S04-FRAG — Fragmento inicial

- A “Carta rasgada” é o fragmento coletável perto do ponto de partida, implementado com `MemoryPickup`. Nas cenas da Praça, coletá-la descobre Amizade e registra a pista `fragment`; banco e fotografia registram `note` e `photo`. As três pistas são exigidas para reconstruir Amizade. Ajuste aprovado em 2026-11-01 conforme os documentos corretos da Sprint 2; ver o adendo da ADR-006.

Aceite: três pistas (`fragment`, `note`, `photo`) atualizam o HUD para 3/3; a carta desaparece ao ser coletada, descobre Amizade e conta uma vez como `fragment`, sem recuperar a memória. A reconstrução ocorre apenas na conversa pronta com Caio.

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

- Um portão bloqueia a saída sul. Trancado: colisor ativo e examinar mostra uma fala de pista ("trancado"). Ao recuperar a memória: sprite aberto, colisor desativado, deixa de ser interativo. Na V2, o portão permanece no norte, conforme decisão do usuário; a borda sul permanece fechada e a fala de Caio adapta apenas a direção da saída.

Aceite: PlayMode — jogador não passa antes, passa depois; examinar abre o diálogo trancado.

### S04-LOOP — Ciclo completo

- Teste de ponta a ponta: fragmento → banco → fotografia → Caio → transformação → portão aberto, com o objetivo atualizando em cada etapa.

## Ajuste de conteúdo aprovado — 2026-11-01

O diálogo de Caio, os textos de banco e fotografia, a carta como pista `fragment` seguem `Última Chamada Tasks da Sprint 2.docx`. A V2 adapta a direção da saída para norte por decisão do usuário; `PracaTeste` conserva sua saída sul. Os cinco estados de Caio continuam dependentes da descoberta da memória e da contagem das três pistas. A Dona Marta permanece na Cafeteria; não é uma NPC final da Praça.

## Fora desta sprint

Cena e conteúdo da Cafeteria (sprint 5), áudio e substituição final de arte (sprint 7), persistência, nova memória.
