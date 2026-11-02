# S2-FE-01 — MemoryPickup: execução e evidências

Data: 2026-10-27. Editor: Unity 6000.5.9f1. Branch: `codex/s2-fe-01-memory-pickup`; base `b0d32e7`. Resultados obtidos na árvore local antes da publicação. Commit e abertura de PR autorizados pelo usuário após o aceite manual; merge não autorizado. Direção e plano aprovados pelo usuário nesta conversa. [Spec](../superpowers/specs/2026-10-27-s2-fe-01-memory-pickup-design.md), [plano](../superpowers/plans/2026-10-27-s2-fe-01-memory-pickup.md), [ADR-006](../decisions/ADR-006-memory-pickup-discovery.md), [resultados estruturados](sprint-02-fe-01-evidence.json).

## Entrega

- A/B: MemoryPickup implementa IInteractable; DiscoverMemory/IsDiscovered/MemoryDiscovered separam descoberta, pistas e recuperação em InvestigationState, sem modificar ScriptableObjects em runtime.
- C: coleta abre o texto, oculta o sprite e impede repetição. Diálogo ocupado, conteúdo inválido e referências ausentes não consomem o fragmento.
- D: fila mostra “Fragmento encontrado: Amizade”; HUD e objetivo distinguem descoberta de recuperação. Caio não oferece reconstrução antecipada.
- E: carta migrada no prefab e PracaTeste pelo Editor, preservando GUIDs e referências externas; banco/fotografia permanecem as duas pistas. Fonte e portão continuam reagindo só à recuperação.
- F: testes isolados de Gameplay e integração real cobrem coleta, feedback, pistas antes do fragmento, recuperação por Caio, passagem pelo portão e reinício por recarga.

## Verificação executada

Comandos via Editor conectado (`unity command run_tests`; PlayMode com `--async_tests` e resultados por `test_status`). Testes inicialmente falharam pelos comportamentos ausentes; detalhes integrais no JSON.

| Etapa | Resultado |
| --- | --- |
| Baseline de InvestigationState | 6/6 EditMode |
| RED descoberta/pré-requisito | 6/8; faltava API e havia reconstrução sem fragmento |
| RED pickup | 0/9; componente ausente |
| GREEN estado + coleta | 9/9 EditMode e 9/9 PlayMode |
| RED apresentação/NPC | 9/11 EditMode; NPC ficava Ready e faltava mensagem |
| RED feedback visível | 0/1 PlayMode |
| GREEN apresentação | 56/56 EditMode e 10/10 pickup PlayMode |
| RED migração | 0/1; cena ainda tinha três ClueInteractable |
| Integração antes de restaurar LFS | 3/4; teste antigo da fonte falhava por sprite nulo |
| Regressão final | **56/56 EditMode e 136/136 PlayMode**, sem falhas ou skips |
| Migração repetida | Executada duas vezes com sucesso; não duplica componente |
| Inspeção runtime | Zero scripts ausentes, cinco referências do pickup válidas, sprite carregado |
| Coleta runtime | Descoberta false → true; recuperação false; pistas 0; interação true → false |
| Console após inspeção | Zero erros e warnings; compilação sem falha |

Capturas da Game View real em 760×576: [antes](evidence/s2-fe-01/before.png) e [depois](evidence/s2-fe-01/after.png). Inspeção visual confirmou prompt “E — Coletar fragmento”, carta visível antes, sprite oculto depois, diálogo e notificação de fragmento, HUD “Pistas 0/2” e memória descoberta. A verificação foi assistida por script; não equivale a aceite com teclado humano.

O ambiente tinha 18 arquivos de arte como ponteiros LFS. Todos correspondiam a objetos locais com hash verificado. Git LFS foi disponibilizado em `~/.local/bin`, com filtros locais do repositório e sem alterar hooks; checkout restaurou os assets do cache sem alterar seu conteúdo versionado. Após importação, a falha histórica de sprite nulo não se reproduziu na suíte completa. Nenhuma correção de arte foi incluída.

## Revisão e limites

Revisor independente, somente leitura, não encontrou problemas bloqueantes. Melhoria P3 adiada: criar os dois pickups antes da coleta e contar eventos/notificações diretamente no teste de duplicação. A implementação rejeita a segunda coleta; deduplicação dos eventos do estado tem teste separado. A revisão estática não substitui os testes executados acima.

Decisão de execução: usar a branch de feature no checkout existente, preservando ambiente Unity e cena local, em vez de abrir outro worktree; isso não oferece isolamento contra trabalho simultâneo no mesmo diretório. Não foram alterados contratos das outras tasks. O contrato mínimo com Sistemas está na ADR-006 e precisa entrar na revisão de integração da equipe.

Alterações locais externas em `.vscode/settings.json`, `Packages/*` e `ProjectSettings/*`, além de LocalWorkspace, foram preservadas e não fazem parte da entrega. O Editor pode serializar campos novos/defaults de CameraFollow e indicadores m_WasSpriteAssigned e hash padrão de estilo TMP ao salvar PracaTeste; a migração não muda os sprites ou a câmera deliberadamente.

Pendentes: avaliação final de layout nas resoluções do produto, build standalone, revisão do PR e integração pela equipe. O aceite manual do fluxo foi informado pelo usuário conforme registro abaixo. Layout provisório pode sobrepor elementos superiores em viewports pequenos; não foi redesenhado nesta task. Nenhum backlog foi marcado como aceito.

## PDF

Não é necessário corrigir o conceito do PDF: ele já diferencia DISCOVERED de RECOVERED e prevê MemoryPickup. Opcionalmente acrescentar um adendo técnico com APIs da ADR-006, dono dos arquivos, duas pistas na Praça e os critérios A–F. O PDF original não foi editado; os cinco estados completos e os gerenciadores restantes ficam fora desta task.

Checagem textual de C#/Markdown sem erros de whitespace. Dois campos `value:` vazios gerados pelo serializador Unity mantêm espaços finais; não foi editado YAML manualmente. O Editor adicionou UniversalAdditionalCameraData ao salvar; esse acréscimo foi removido pelo Editor para preservar a configuração original, e a regressão PlayMode foi repetida após a limpeza.

## Aceite manual do usuário — 2026-10-27

Após receber o roteiro de coleta da carta, investigação de banco/fotografia, recuperação com Caio e teste de pistas antes do fragmento, o usuário informou: “testei manualmente. tudo certo.” O aceite manual da S2-FE-01 está registrado com base nesse relato; não constitui uma nova execução observada pelo agente. Resolução e dispositivo de entrada não foram informados.

A task tem implementação, testes automatizados, inspeção assistida e aceite manual registrados. Após esse aceite, o usuário solicitou explicitamente commit e abertura de PR. Publicação autorizada; revisão e integração pela equipe continuam pendentes. Não há autorização de merge.
