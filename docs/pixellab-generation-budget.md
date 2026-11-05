# PixelLab — orçamento de gerações

Data: 2026-10-27. Decisão explícita do usuário nesta conversa.

## Limites autorizados

| Destino | Limite | Uso registrado nesta fase | Saldo planejado |
|---|---:|---:|---:|
| Objetos da fase de vegetação/iluminação da vila | Até 20 | 3 | 17 |
| Personagem e suas animações | Até 20 | 16 | 4 |

O total inicial de 40 gerações foi confirmado pelo MCP `get_balance`. Consulta após mobiliário: **37 restantes, 3 usadas, créditos pagos US$0,00**. As 20 do personagem continuam reservadas; restam até 17 para objetos. O bônus diário informado pelo serviço não foi contado como nova cota autorizada.

**Saldo atual após quatro direções do Elias:** 21 restantes, 19 usadas (3 objetos + 16 personagem), créditos pagos US$0,00. São 17 ainda disponíveis para objetos e 4 para personagem; nenhum job pendente. Consulta MCP registrada em `docs/evidence/elias-walk-review/balance-after-four-directions.json`. Os registros abaixo preservam o histórico de cada rodada.

## Política de uso aprovada

- O agente pode testar geração de objetos no PixelLab quando julgar os assets atuais inadequados. Registrar a peça e o problema: recorte/contorno, perspectiva, par Before/After ou ausência de família útil para a composição.
- Até 20 é um teto, não uma meta. Reutilizar peças boas e avaliar uma amostra representativa antes de encomendar variações ou lotes.
- Conferir a unidade debitada pelo serviço antes da chamada. Não presumir que uma chamada, um job, uma direção ou uma animação custam uma única geração. Pares Before/After, variações e tentativas cobradas saem da cota correspondente.
- Reservar o custo das operações em andamento para impedir excedente por jobs paralelos. Na dúvida sobre cobrança de falha/repetição, manter a reserva até confirmar o débito; não reenviar automaticamente.
- Quando não houver custo determinável ou saldo suficiente para preservar a reserva, esclarecer antes de gerar. Não usar as 20 do personagem para corrigir objetos e não consumir créditos pagos sem nova autorização.
- Guardar prompt, parâmetros, referências, job/asset ID, resultado e débito por tentativa, incluindo rejeitadas. Aceitação visual e integração são decisões separadas da geração.
- Usar as ferramentas MCP do PixelLab quando disponíveis. Configuração/autenticação verificadas não significam que o catálogo esteja carregado em toda sessão; conferir disponibilidade antes de qualquer job, sem improvisar uma rota alternativa de geração.

## Registro de operações

OBJ-001 concluída: floreira After restaurada pelo PixelLab a partir do recipiente Before aceito. Ferramenta edit_image_pixen, custo1 confirmado; job cba51820-7a0a-42e5-b2f6-da7bcba21aee. Metadados em docs/evidence/village-dressing/pixellab-objects-ledger.json. Saldo inicial40 verificado por get_balance; referência de custo da própria ferramenta.

| ID | Data | Objeto/fase | Motivo | Job/asset ID | Reserva | Débito confirmado | Resultado |
|---|---|---|---|---|---:|---:|---|

| OBJ-001 | 2026-10-27 | Floreira After / objetos | Recorte After continha vizinhos/fundo; recipiente Before limpo | cba51820-7a0a-42e5-b2f6-da7bcba21aee | 0 | 1 | concluído; integrado e revisado em contexto |

Saldo final verificável: `docs/evidence/village-dressing/pixellab-balance-after.json`. A composição da fonte foi aprovada pelo usuário em 2026-10-27.


Continuação — mobiliário (2026-10-27): OBJ-002 banco After submetido, uma geração reservada, job `6c49fb3f-9705-4d5f-b796-3e30ec9b8180`. Amostra fora de Assets; integração depende da revisão da proposta. Ledger complementar: `docs/evidence/village-furniture/generation-ledger.json`. Reserva efetiva: 1 usada + 1 em andamento; 18 ainda livres para objetos, 20 para personagem.

OBJ-002 banco: geração concluída, débito1, amostra `BenchAfter-trial.png` revisada pelo agente; fora de Assets. OBJ-003 mureta: submetida, reserva1. Uso conservador acumulado: 3/20 objetos (inclui floreira e job pendente); 17 ainda livres para objetos e 20 reservadas ao personagem. IDs/prompts em `docs/evidence/village-furniture/generation-ledger.json`.

OBJ-002 e OBJ-003 concluídas, custo1 cada confirmado. Saldo MCP37, uso3 total incluindo floreira, zero pendente. Banco e mureta novos são apenas amostras para aceite; cena/Assets não modificados nesta continuação. Prévia comparativa: `docs/evidence/village-furniture/furniture-comparison.png`.

OBJ-002/003 aprovadas pelo usuário («Sim aceito») e integradas em11 bancos/34 muretas da V2. Nenhuma geração adicional. Cena salva Before; evidências em `docs/aurora-village-furniture-evidence.md`.


## Personagem — Elias (fase iniciada)

Usuário escolheu corrigir as poses da caminhada mantendo o desenho do Elias. Primeira amostra autorizada: CHAR-001/Down, `animate_image_pixminimax`,256×256,8frames, enhance_prompt=false, custo1 confirmado no schemaMCP atualizado e na resposta. Job `fe87ddff-f465-42f3-a7ff-d0669aaa0a9a`. **Uma geração reservada de20 para personagem**, nenhuma outra em andamento;17deobjetos preservadas. Cota disponível conservadora:19personagem+17objetos, saldo37 antes do job. Ledger `docs/evidence/elias-walk-review/generation-ledger.json`. Não submeter lote antes de revisar esta direção.

CHAR-001 concluída e rejeitada:1geração debitada, rastros/fragmentos noalpha e deriva de forma. CHAR-002 amostraDown com `animate_with_skeleton_v3`,8poses manuais/256px, custo3 confirmado; jobbf127dc8-2a1e-4a2e-938a-26fff2415574, reserva3. Uso conservador de personagem4/20(1debitada+3emjob),16livres;17deobjetos preservadas. Nenhuma chamadaREST/estimativa automática cobrada; articulações fornecidas manualmente aoMCP.

CHAR-002 concluída e rejeitada:3gerações debitadas, fragmentos de matte/contorno. Usuário pediu simplificar para imagem inicial→animação completa; esqueleto manual abandonado. CHAR-003/Down usa `animate_image`,4framesgerados+entrada,192×256 por crop de padding transparente, sem reamostragem. Reserva inicial4 reduzida para3 após custo exato confirmado na submissão; jobb0325d11-39a3-4a80-9141-6604f2e73440. Uso conservador7/20personagem(4debitadas+3reservadas),13livres;17deobjetos preservadas. Avaliar essa direção antes de ampliar.

CHAR-003 concluída:3gerações debitadas, ciclo direto com contorno mais limpo e passos alternados. Préviausa os4framesgerados1–4; index0é a entrada original, preservada como referência/idle. Aparência varia levemente da imagem inicial, aguardando avaliação do usuário antes de expandir. ConsultaMCPfinal:30restantes/10usadas no total(3objetos+7personagem), créditosUS$0.00. Disponível17objetos+13personagem. Nenhum jobpendente,nenhuma importaçãoUnity nesta fase.

AmostraDown aprovada pelo usuário («Esta boa»). CHAR004/Left em processamento, custo3/reserva3. CHAR005/Right eCHAR006/Up recusadas porlimite gratuito1/1job;isError:true,semjobID,balance30inalterado,zero débito/reserva liberada. Submeter emsequência somente após completar ojobativo, com retomada explícita dessas recusas conhecidas; não repetir submissão incerta. Uso conservador10/20personagem nesta altura(7debitadas+3reservadas).
