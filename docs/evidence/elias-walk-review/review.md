# Elias — revisão da amostra direta (histórico)

Fonte confirmada na development e codex/sprint-02, personagemElias. Os sprites existem noGitLFS e a animação antiga combina recortes de grade incorretos com espelhamento de corpo. Amostras e crops de análise ficam fora deAssets; cenário não foi editado nesta rodada.

CHAR001/MiniMax1geração eCHAR002/esqueleto3gerações rejeitadas: rastros e fragmentos noalpha. Usuário pediu simplificar para imagem inicial→ciclo inteiro. CHAR003/animate_image gerou4fases+entrada192×256 por3gerações; semesqueleto,lastframeforçado ou rescale. Fonte mantém os mesmos pixels, removendo apenas padding lateral vazio.

Resultado técnico daCHAR003: contorno visualmente mais limpo, passos dos dois lados presentes, sem flipX. O desenho/cabelo/rosto varia um pouco entre a entrada original e o conjunto gerado; é decisão artística do usuário aceitar essa fidelidade antes de consumir outras9gerações nas3direções restantes. A prévia conserva todos os4quadros gerados1–4; oecho daentrada(index0) fica fora doloop, guardado como referência. GIF normal125ms/frame; lento250ms/frame.

Prévia:CHAR003/walk-loop.gif; comparaçãoantes/depois:CHAR003/before-after.gif. Não alegar integração ou animação quatrodireções pronta. Nenhum arquivo de personagem entrou noUnity ainda. Saldo desta consulta:30gerações:17objetos+13personagem;7personagem usadas contando rejeitadas.

## Conjunto completo — atualização de 2026-10-27

Amostra frontal CHAR-003 aprovada pelo usuário: «Esta boa». A pequena variação de cabelo/rosto em relação à referência foi apresentada antes do aceite. A expansão pelo mesmo método produziu CHAR-004/Left, CHAR-005/Right e CHAR-006/Up. As três passaram pela inspeção dos cinco quadros nativos de cada resposta: referência e quatro fases geradas. O conjunto aguarda aceite visual humano. Nenhuma integração Unity nesta fase.

Contornos limpos, corpo inteiro, direção mantida e contatos alternados visíveis. As laterais são gerações independentes, sem espelhamento do personagem. Permanecem pequenas variações de traço, cabelo e movimento entre vistas; fidelidade artística final depende do aceite do conjunto. A transição entre idle original e caminhada gerada também deverá ser verificada no Editor.

- `four-directions.gif`: frente/costas/esquerda/direita, quatro quadros por direção, 8 fps em média. GIF exige centésimos de segundo: tempos 120/130/120/130 ms, ciclo de 500 ms.
- `four-directions-slow.gif`: mesmo conteúdo a 250 ms por quadro, ciclo de 1 s.
- `CHAR-003` a `CHAR-006/contact-sheet.png`: quadros estáticos para inspeção. Index 0 é a imagem de entrada; loops usam TODOS os quadros gerados 1–4, na ordem recebida.
- `preview-validation.json`: quantidade de quadros, dimensões, duração real e índices usados. Montagem literal em fundo neutro, sem rescale, redesenho ou eliminação de fases.
- `generation-ledger.json`: prompts, custos, jobs, recusas por limite e avaliações.

As quatro referências de entrada são crops literais de 192×256 derivados das referências com padding. A remoção lateral de 32 pixels foi condicionada à transparência integral das regiões removidas. Os sprites originais e suas metas foram preservados.

Total personagem: 16/20, incluindo rejeitadas; 4 disponíveis. Objetos: 3/20, 17 disponíveis. MCP get_balance confirmou 21 restantes, 19 usadas no total e US$0,00 de créditos pagos. Zero jobs pendentes. Evidência: `balance-after-four-directions.json`. Recusas anteriores por limite de concorrência não geraram jobs nem cobrança.

Próximo passo: aceite do conjunto e da proposta em `docs/superpowers/specs/2026-10-27-elias-walk-design.md`; depois plano e implementação somente na PlazaTerrainV2Prototype. Prévias não equivalem a teste no Unity. Nenhum mapa antigo deve ser aberto para regressão desta tarefa.
